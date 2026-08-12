using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.My;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	public static MySettings Default => defaultInstance;

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DefaultSettingValue("Data Source=ReleaseServer\\SQLExpress;Initial Catalog=CandelaGeneral;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[DebuggerNonUserCode]
	public string release_10000ConnectionString => Conversions.ToString(this["release_10000ConnectionString"]);

	[SpecialSetting(SpecialSetting.ConnectionString)]
	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=ReleaseServer\\SQLExpress;Initial Catalog=CandelaGeneral;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[DebuggerNonUserCode]
	public string LoyaltyClubConnectionString => Conversions.ToString(this["LoyaltyClubConnectionString"]);

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DefaultSettingValue("Data Source=waqas-vm;Initial Catalog=Latest_Release;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[DebuggerNonUserCode]
	public string Latest_ReleaseConnectionString => Conversions.ToString(this["Latest_ReleaseConnectionString"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("http://api.oneloadpk.com/OneLoadPartners/OneLoadService")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Candela_OLoad_oneload_partnterService => Conversions.ToString(this["Candela_OLoad_oneload_partnterService"]);

	[SpecialSetting(SpecialSetting.ConnectionString)]
	[UserScopedSetting]
	[DefaultSettingValue("Data Source=FARIHA\\SQLEXPRESS;Initial Catalog=junxion;User ID=sa")]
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

	[DefaultSettingValue("Data Source=192.168.200.82;Initial Catalog=Release_12030;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string Release_12030ConnectionString => Conversions.ToString(this["Release_12030ConnectionString"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("Data Source=192.168.200.82;Initial Catalog=Release_12030;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[ApplicationScopedSetting]
	public string release_12090ConnectionString => Conversions.ToString(this["release_12090ConnectionString"]);

	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://localhost:1819/Service.asmx")]
	public string Candela_localhost_Service => Conversions.ToString(this["Candela_localhost_Service"]);

	[DefaultSettingValue("http://lumentcl.brillaretechnologies.com:999/Testing_Service.svc")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	public string Candela_Online_Activation_Testing_Service => Conversions.ToString(this["Candela_Online_Activation_Testing_Service"]);
}
