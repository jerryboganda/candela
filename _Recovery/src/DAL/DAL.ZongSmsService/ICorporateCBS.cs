using System.CodeDom.Compiler;
using System.ServiceModel;
using System.Threading.Tasks;

namespace DAL.ZongSmsService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[ServiceContract(ConfigurationName = "ZongSmsService.ICorporateCBS")]
public interface ICorporateCBS
{
	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetReports", ReplyAction = "http://tempuri.org/ICorporateCBS/GetReportsResponse")]
	reportResponse[] GetReports(reportRequest objReport);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetReports", ReplyAction = "http://tempuri.org/ICorporateCBS/GetReportsResponse")]
	Task<reportResponse[]> GetReportsAsync(reportRequest objReport);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetCampaigns", ReplyAction = "http://tempuri.org/ICorporateCBS/GetCampaignsResponse")]
	CampaignsResponse[] GetCampaigns(CampaignsResquest objCampaigns);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetCampaigns", ReplyAction = "http://tempuri.org/ICorporateCBS/GetCampaignsResponse")]
	Task<CampaignsResponse[]> GetCampaignsAsync(CampaignsResquest objCampaigns);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/QuickSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/QuickSMSResponse")]
	string QuickSMS(QuickSMSResquest obj_QuickSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/QuickSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/QuickSMSResponse")]
	Task<string> QuickSMSAsync(QuickSMSResquest obj_QuickSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetAccountSummary", ReplyAction = "http://tempuri.org/ICorporateCBS/GetAccountSummaryResponse")]
	CounterResponse[] GetAccountSummary(CounterRequest obj_GetAccountSummary);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetAccountSummary", ReplyAction = "http://tempuri.org/ICorporateCBS/GetAccountSummaryResponse")]
	Task<CounterResponse[]> GetAccountSummaryAsync(CounterRequest obj_GetAccountSummary);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/BulkSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/BulkSMSResponse")]
	string BulkSMS(BulkSMSResquest obj_BulkSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/BulkSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/BulkSMSResponse")]
	Task<string> BulkSMSAsync(BulkSMSResquest obj_BulkSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/DynamicSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/DynamicSMSResponse")]
	string DynamicSMS(DynamicSMSRequest obj_DynamicSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/DynamicSMS", ReplyAction = "http://tempuri.org/ICorporateCBS/DynamicSMSResponse")]
	Task<string> DynamicSMSAsync(DynamicSMSRequest obj_DynamicSMS);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetInbox", ReplyAction = "http://tempuri.org/ICorporateCBS/GetInboxResponse")]
	InboxResponse[] GetInbox(InboxRequest objInbox);

	[OperationContract(Action = "http://tempuri.org/ICorporateCBS/GetInbox", ReplyAction = "http://tempuri.org/ICorporateCBS/GetInboxResponse")]
	Task<InboxResponse[]> GetInboxAsync(InboxRequest objInbox);
}
