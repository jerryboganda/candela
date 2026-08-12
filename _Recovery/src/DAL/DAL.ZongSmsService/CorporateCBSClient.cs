using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.ZongSmsService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class CorporateCBSClient : ClientBase<ICorporateCBS>, ICorporateCBS
{
	public CorporateCBSClient()
	{
	}

	public CorporateCBSClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public CorporateCBSClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CorporateCBSClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CorporateCBSClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public reportResponse[] GetReports(reportRequest objReport)
	{
		return base.Channel.GetReports(objReport);
	}

	reportResponse[] ICorporateCBS.GetReports(reportRequest objReport)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetReports
		return this.GetReports(objReport);
	}

	public Task<reportResponse[]> GetReportsAsync(reportRequest objReport)
	{
		return base.Channel.GetReportsAsync(objReport);
	}

	Task<reportResponse[]> ICorporateCBS.GetReportsAsync(reportRequest objReport)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetReportsAsync
		return this.GetReportsAsync(objReport);
	}

	public CampaignsResponse[] GetCampaigns(CampaignsResquest objCampaigns)
	{
		return base.Channel.GetCampaigns(objCampaigns);
	}

	CampaignsResponse[] ICorporateCBS.GetCampaigns(CampaignsResquest objCampaigns)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetCampaigns
		return this.GetCampaigns(objCampaigns);
	}

	public Task<CampaignsResponse[]> GetCampaignsAsync(CampaignsResquest objCampaigns)
	{
		return base.Channel.GetCampaignsAsync(objCampaigns);
	}

	Task<CampaignsResponse[]> ICorporateCBS.GetCampaignsAsync(CampaignsResquest objCampaigns)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetCampaignsAsync
		return this.GetCampaignsAsync(objCampaigns);
	}

	public string QuickSMS(QuickSMSResquest obj_QuickSMS)
	{
		return base.Channel.QuickSMS(obj_QuickSMS);
	}

	string ICorporateCBS.QuickSMS(QuickSMSResquest obj_QuickSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in QuickSMS
		return this.QuickSMS(obj_QuickSMS);
	}

	public Task<string> QuickSMSAsync(QuickSMSResquest obj_QuickSMS)
	{
		return base.Channel.QuickSMSAsync(obj_QuickSMS);
	}

	Task<string> ICorporateCBS.QuickSMSAsync(QuickSMSResquest obj_QuickSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in QuickSMSAsync
		return this.QuickSMSAsync(obj_QuickSMS);
	}

	public CounterResponse[] GetAccountSummary(CounterRequest obj_GetAccountSummary)
	{
		return base.Channel.GetAccountSummary(obj_GetAccountSummary);
	}

	CounterResponse[] ICorporateCBS.GetAccountSummary(CounterRequest obj_GetAccountSummary)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAccountSummary
		return this.GetAccountSummary(obj_GetAccountSummary);
	}

	public Task<CounterResponse[]> GetAccountSummaryAsync(CounterRequest obj_GetAccountSummary)
	{
		return base.Channel.GetAccountSummaryAsync(obj_GetAccountSummary);
	}

	Task<CounterResponse[]> ICorporateCBS.GetAccountSummaryAsync(CounterRequest obj_GetAccountSummary)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAccountSummaryAsync
		return this.GetAccountSummaryAsync(obj_GetAccountSummary);
	}

	public string BulkSMS(BulkSMSResquest obj_BulkSMS)
	{
		return base.Channel.BulkSMS(obj_BulkSMS);
	}

	string ICorporateCBS.BulkSMS(BulkSMSResquest obj_BulkSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BulkSMS
		return this.BulkSMS(obj_BulkSMS);
	}

	public Task<string> BulkSMSAsync(BulkSMSResquest obj_BulkSMS)
	{
		return base.Channel.BulkSMSAsync(obj_BulkSMS);
	}

	Task<string> ICorporateCBS.BulkSMSAsync(BulkSMSResquest obj_BulkSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BulkSMSAsync
		return this.BulkSMSAsync(obj_BulkSMS);
	}

	public string DynamicSMS(DynamicSMSRequest obj_DynamicSMS)
	{
		return base.Channel.DynamicSMS(obj_DynamicSMS);
	}

	string ICorporateCBS.DynamicSMS(DynamicSMSRequest obj_DynamicSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in DynamicSMS
		return this.DynamicSMS(obj_DynamicSMS);
	}

	public Task<string> DynamicSMSAsync(DynamicSMSRequest obj_DynamicSMS)
	{
		return base.Channel.DynamicSMSAsync(obj_DynamicSMS);
	}

	Task<string> ICorporateCBS.DynamicSMSAsync(DynamicSMSRequest obj_DynamicSMS)
	{
		//ILSpy generated this explicit interface implementation from .override directive in DynamicSMSAsync
		return this.DynamicSMSAsync(obj_DynamicSMS);
	}

	public InboxResponse[] GetInbox(InboxRequest objInbox)
	{
		return base.Channel.GetInbox(objInbox);
	}

	InboxResponse[] ICorporateCBS.GetInbox(InboxRequest objInbox)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetInbox
		return this.GetInbox(objInbox);
	}

	public Task<InboxResponse[]> GetInboxAsync(InboxRequest objInbox)
	{
		return base.Channel.GetInboxAsync(objInbox);
	}

	Task<InboxResponse[]> ICorporateCBS.GetInboxAsync(InboxRequest objInbox)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetInboxAsync
		return this.GetInboxAsync(objInbox);
	}
}
