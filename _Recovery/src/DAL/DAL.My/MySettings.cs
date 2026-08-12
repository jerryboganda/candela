using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.My;
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[CompilerGenerated]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	public static MySettings Default => defaultInstance;

	[DebuggerNonUserCode]
	[DefaultSettingValue("http://localhost:8524/TcpService/IMSHttp")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	public string DAL_TcpService_TcpService => Conversions.ToString(this["DAL_TcpService_TcpService"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://umar:5010/Service.asmx")]
	public string DAL_localhost_Service => Conversions.ToString(this["DAL_localhost_Service"]);

	[DebuggerNonUserCode]
	public MySettings()
	{
	}
}
