using System;
using System.IO;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace Candela;

[StandardModule]
internal sealed class ModShopReleaseUpdate
{
	public static bool funShopVersionUpdate()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Updating Shop Release");
			Application.DoEvents();
			result = true;
			try
			{
				WritePathInRegistry();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (!funUpdateVersion6011())
			{
				result = false;
			}
			else if (!funUpdateVersion6012())
			{
				result = false;
			}
			else if (!funUpdateVersion6013())
			{
				result = false;
			}
			else if (!funUpdateVersion6014())
			{
				result = false;
			}
			else if (!funUpdateVersion6015())
			{
				result = false;
			}
			else if (!funUpdateVersion6016())
			{
				result = false;
			}
			else if (!funUpdateVersion6017())
			{
				result = false;
			}
			else if (!funUpdateVersion6018())
			{
				result = false;
			}
			else if (!funUpdateVersion6019())
			{
				result = false;
			}
			else if (!funUpdateVersion6020())
			{
				result = false;
			}
			else if (!funUpdateVersion6021())
			{
				result = false;
			}
			else if (!funUpdateVersion6022())
			{
				result = false;
			}
			else if (!funUpdateVersion6023())
			{
				result = false;
			}
			else if (!funUpdateVersion6024())
			{
				result = false;
			}
			else if (!funUpdateVersion6025())
			{
				result = false;
			}
			else if (!funUpdateVersion6026())
			{
				result = false;
			}
			else if (!funUpdateVersion6027())
			{
				result = false;
			}
			else if (!funUpdateVersion6028())
			{
				result = false;
			}
			else if (!funUpdateVersion6029())
			{
				result = false;
			}
			else if (!funUpdateVersion6030())
			{
				result = false;
			}
			else if (!funUpdateVersion6031())
			{
				result = false;
			}
			else if (!funUpdateVersion6032())
			{
				result = false;
			}
			else if (!funUpdateVersion6033())
			{
				result = false;
			}
			else if (!funUpdateVersion6034())
			{
				result = false;
			}
			else if (!funUpdateVersion6035())
			{
				result = false;
			}
			else if (!funUpdateVersion6036())
			{
				result = false;
			}
			else if (!funUpdateVersion6037())
			{
				result = false;
			}
			else if (!funUpdateVersion6038())
			{
				result = false;
			}
			else if (!funUpdateVersion6039())
			{
				result = false;
			}
			else if (!funUpdateVersion6040())
			{
				result = false;
			}
			else if (!funUpdateVersion6041())
			{
				result = false;
			}
			else if (!funUpdateVersion6042())
			{
				result = false;
			}
			else if (!funUpdateVersion6043())
			{
				result = false;
			}
			else if (!funUpdateVersion6044())
			{
				result = false;
			}
			else if (!funUpdateVersion6045())
			{
				result = false;
			}
			else if (!funUpdateVersion6046())
			{
				result = false;
			}
			else if (!funUpdateVersion6050())
			{
				result = false;
			}
			else if (!funUpdateVersion6051())
			{
				result = false;
			}
			else if (!funUpdateVersion6052())
			{
				result = false;
			}
			else if (!funUpdateVersion6060())
			{
				result = false;
			}
			else if (!funUpdateVersion6061())
			{
				result = false;
			}
			else if (!funUpdateVersion6062())
			{
				result = false;
			}
			else if (!funUpdateVersion6063())
			{
				result = false;
			}
			else if (!funUpdateVersion6070())
			{
				result = false;
			}
			else if (!funUpdateVersion6071())
			{
				result = false;
			}
			else if (!funUpdateVersion6072())
			{
				result = false;
			}
			else if (!funUpdateVersion6073())
			{
				result = false;
			}
			else if (!funUpdateVersion6074())
			{
				result = false;
			}
			else if (!funUpdateVersion6075())
			{
				result = false;
			}
			else if (!funUpdateVersion6076())
			{
				result = false;
			}
			else if (!funUpdateVersion6080())
			{
				result = false;
			}
			else if (!funUpdateVersion6081())
			{
				result = false;
			}
			else if (!funUpdateVersion6082())
			{
				result = false;
			}
			else if (!funUpdateVersion6083())
			{
				result = false;
			}
			else if (!funUpdateVersion6090())
			{
				result = false;
			}
			else if (!funUpdateVersion6091())
			{
				result = false;
			}
			else if (!funUpdateVersion6092())
			{
				result = false;
			}
			else if (!funUpdateVersion6093())
			{
				result = false;
			}
			else if (!funUpdateVersion6094())
			{
				result = false;
			}
			else if (!funUpdateVersion6095())
			{
				result = false;
			}
			else if (!funUpdateVersion6096())
			{
				result = false;
			}
			else if (!funUpdateVersion6097())
			{
				result = false;
			}
			else if (!funUpdateVersion6098())
			{
				result = false;
			}
			else if (!funUpdateVersion6099())
			{
				result = false;
			}
			else if (!funUpdateVersion6100())
			{
				result = false;
			}
			else if (!funUpdateVersion6101())
			{
				result = false;
			}
			else if (!funUpdateVersion6102())
			{
				result = false;
			}
			else if (!funUpdateVersion6103())
			{
				result = false;
			}
			else if (!funUpdateVersion6104())
			{
				result = false;
			}
			else if (!funUpdateVersion6105())
			{
				result = false;
			}
			else if (!funUpdateVersion6106())
			{
				result = false;
			}
			else if (!funUpdateVersion6107())
			{
				result = false;
			}
			else if (!funUpdateVersion6108())
			{
				result = false;
			}
			else if (!funUpdateVersion6109())
			{
				result = false;
			}
			else if (!funUpdateVersion6110())
			{
				result = false;
			}
			else if (!funUpdateVersion6111())
			{
				result = false;
			}
			else if (!funUpdateVersion6112())
			{
				result = false;
			}
			else if (!funUpdateVersion6113())
			{
				result = false;
			}
			else if (!funUpdateVersion6114())
			{
				result = false;
			}
			else if (!funUpdateVersion6115())
			{
				result = false;
			}
			else if (!funUpdateVersion6117())
			{
				result = false;
			}
			else if (!funUpdateVersion6118())
			{
				result = false;
			}
			else if (!funUpdateVersion6119())
			{
				result = false;
			}
			else if (!funUpdateVersion6120())
			{
				result = false;
			}
			else if (!funUpdateVersion6121())
			{
				result = false;
			}
			else if (!funUpdateVersion6122())
			{
				result = false;
			}
			else if (!funUpdateVersion6123())
			{
				result = false;
			}
			else if (!funUpdateVersion7000())
			{
				result = false;
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSuccessfullyCompleted"));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private static bool funCopyReport(string strFolderName, string strFileName, bool blnisNew = false)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			if (!Directory.Exists(text + "Reports\\" + strFolderName))
			{
				Directory.CreateDirectory(text + "Reports\\" + strFolderName);
			}
			string text2 = text + "Release\\" + strFolderName + strFileName;
			string text3 = text + "Reports\\" + strFolderName + strFileName;
			string text4 = text + "OldReports\\" + strFolderName + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					FileInfo fileInfo = MyProject.Computer.FileSystem.GetFileInfo(text3);
					fileInfo.IsReadOnly = false;
					if (!Directory.Exists(text + "OldReports\\" + strFolderName))
					{
						Directory.CreateDirectory(text + "OldReports\\" + strFolderName);
					}
					try
					{
						FileInfo fileInfo2 = MyProject.Computer.FileSystem.GetFileInfo(text4);
						fileInfo2.IsReadOnly = false;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					File.Copy(text3, text4, overwrite: true);
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool CopyReport(string strFolderName, string strFileName, bool blnisNew = false)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			if (!Directory.Exists(text + "Reports\\" + strFolderName))
			{
				Directory.CreateDirectory(text + "Reports\\" + strFolderName);
			}
			string text2 = text + "Release\\Reports\\" + strFolderName + strFileName;
			string text3 = text + "Reports\\" + strFolderName + strFileName;
			string text4 = text + "OldReports\\" + strFolderName + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					FileInfo fileInfo = MyProject.Computer.FileSystem.GetFileInfo(text3);
					fileInfo.IsReadOnly = false;
					if (!Directory.Exists(text + "OldReports\\" + strFolderName))
					{
						Directory.CreateDirectory(text + "OldReports\\" + strFolderName);
					}
					try
					{
						FileInfo fileInfo2 = MyProject.Computer.FileSystem.GetFileInfo(text4);
						fileInfo2.IsReadOnly = false;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					File.Copy(text3, text4, overwrite: true);
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update shop release version to 7000
	///  </summary>
	/// <returns></returns>
	/// <remarks>Added by R@!: 16-Jan-2011</remarks>
	private static bool funUpdateVersion7000()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 7000.0;
			bool flag = true;
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_4_Ali_2927_SPAgingRecievable.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_5_Ali_2927_SPAgingRecievable.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_6_Ali_2958_spRptPO.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_7_Ali_2958_spRptPO.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_17_Ars_3014_delete_PurchaseReturn.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_17_Arsl_3014_PurchaseReturn.sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_39_RSd_2940_1_Drop_[sp_PoIntransit].sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_40_RSd_2940_3_Create_[sp_PoIntransit].sql");
			collection.Add("Release\\Scripts\\Ver " + Conversions.ToString(num) + "\\7000_46_AAs_2962_DroptblTempReturnMatrix.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				CopyReport("\\Accounts Reports\\", "rptDateWiseCCBanksReport.rpt", blnisNew: true);
				CopyReport("\\Customer Reports\\", "rptCustomerOderNew.rpt", blnisNew: true);
				CopyReport("\\Inventory Reports\\", "crptStDiscount.rpt", blnisNew: true);
				CopyReport("\\Inventory Reports\\", "crptStrSS.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "crptPurchaseOrder.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "crptPurchaseOrderBal.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "crptPurchaseOrderNew.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "crptPurchaseReturn.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "crptPurchaseWithPreviousCost.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "rptPoManufacturer.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "rptPOReport.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "rptPoReportNew.rpt", blnisNew: true);
				CopyReport("\\Purchase\\", "rptReturnMatrix.rpt", blnisNew: true);
				CopyReport("\\Sales Reports\\", "rptDateWiseSalesReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6123()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6123.0;
			bool flag = true;
			collection.Add("Release\\6123_3_Ali_2987_DefaultValueSCript.sql");
			collection.Add("Release\\6123_4-Ali_2956_Drop_SPClosingBlance.sql");
			collection.Add("Release\\6123_5_Ali_2956_Create_SPClosingBlance.sql");
			collection.Add("Release\\6123_7_frq_Drop_spPackingSalesShop.sql");
			collection.Add("Release\\6123_8_frq_spPackingSalesShop.sql");
			collection.Add("Release\\6123_14-Ali_2977_Drop_SPPurchaseOrder.sql");
			collection.Add("Release\\6123_15-Ali_2977_Create_SPPurchaseOrder.sql");
			collection.Add("Release\\6123_16_AK_CreateTable_3029_tblPOTransferHistory.sql");
			collection.Add("Release\\6123_17_Ftma_Drop_vwCustomerOredrAndAlterationPrintInfo.sql");
			collection.Add("Release\\6123_18_Ftma_CreateView_customerOrderandAlteration.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptNewPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseWithPreviousCost.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptGRNDateWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoiceLandscape.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices\\", "rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices\\", "rptInvoice5InchWithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update shop release version to 6122
	///  </summary>
	/// <returns></returns>
	/// <remarks>Added by R@!: 15-Dec-2011</remarks>
	private static bool funUpdateVersion6122()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6122.0;
			bool flag = true;
			collection.Add("Release\\6122_3_Khd_1_Drop_SP_StockForPhysicalAudit.sql");
			collection.Add("Release\\6122_4_Khd_2_Create_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6122_6_AA_2885_tblOfflinePosInfo.sql");
			collection.Add("Release\\6122_7_RSd_1_2934_Drop_[spPurchase_GRNWithPrevCost].sql");
			collection.Add("Release\\6122_8_RSd_2_2934_Create_[spPurchase_GRNWithPrevCost].sql");
			collection.Add("Release\\6122_9_AA_2879_tblSalesTransferHistory.sql");
			collection.Add("Release\\6122_10_AA_2875_tblConfigurationTransferHistory.sql");
			collection.Add("Release\\6122_13_RSh_2702_1_Drop_Sp_Stock.sql");
			collection.Add("Release\\6122_14_RSh_2702_2_Create_Sp_Stock.sql");
			collection.Add("Release\\6122_15_RSh_2884_1_Drop_Sp_SalesInvoiceNew.sql");
			collection.Add("Release\\6122_16_RSh_2884_2_Create_Sp_SalesInvoiceNew.sql");
			collection.Add("Release\\6122_17_Khd_1_Drop_SP_Stock_For_GRN.sql");
			collection.Add("Release\\6122_18_Khd_2_Create_SP_Stock_For_GRN.sql");
			collection.Add("Release\\6122_20_RSh_2768_2_tblSalesStatus.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "rptPurchaseInvoiceLandscape.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseWithPreviousCost.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoice.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6121()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6121.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update shop release version to 6120
	///  </summary>
	/// <returns></returns>
	/// <remarks>Added by R@!: 21-Oct-2011</remarks>
	private static bool funUpdateVersion6120()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6120.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "RptPOManufacturer.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6119()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6119.0;
			bool flag = true;
			collection.Add("Release\\6119_KH_1_2752_SP_GetStock_GRN.sql");
			collection.Add("Release\\6119_KH_2_2752_SP_GetStock_GRN.sql");
			collection.Add("Release\\6119_RAS_2757_Drop_[spSalesInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2757_Drop_[spBillInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2749_Drop_[spPurchaseOrderPharamacy].sql");
			collection.Add("Release\\6119_RAS_2757_[spBillInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2757_[spSalesInvoiceNew].sql");
			collection.Add("Release\\6119_RSA_2749_spPurchaseOrderPharamacy.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "RptPOManufacturer.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update shop release version to 6118
	///  </summary>
	/// <returns></returns>
	/// <remarks>Added by R@!: 26-Sep-2011</remarks>
	private static bool funUpdateVersion6118()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6118.0;
			bool flag = true;
			collection.Add("Release\\6118_QA_AddColumn_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptNewPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchase.rpt", blnisNew: true);
				funCopyReport("Movement Reports\\", "rptControlDrug.rpt", blnisNew: true);
				funCopyReport("Inventory Reports\\", "crptStr3inch.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6117()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6117.0;
			bool flag = true;
			collection.Add("Release\\6117_FA_AlterView_customerOrderandAlteration.sql");
			collection.Add("Release\\6117_KH_1_SP_GetItemOPBal.sql");
			collection.Add("Release\\6117_KH_2_SP_GetItemOPBal_MultipleShops.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "crptStr3inch.rpt", blnisNew: true);
				funCopyReport("Movement Reports", "crptStr3inch.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6011()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6011.0;
			bool flag = true;
			collection.Add("Release\\6011_1_spPurchase.sql");
			collection.Add("Release\\6011_5_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6012()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6012.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6013()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6013.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6014()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6014.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6015()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6015.0;
			bool flag = true;
			collection.Add("Release\\6015_5_sp_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6016()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6016.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6017()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6017.0;
			bool flag = true;
			collection.Add("Release\\6017_4_Drop_spPurchaseReturn.sql");
			collection.Add("Release\\6017_4_Create_spPurchaseReturn.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseReturn.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6018()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6018.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6019()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6019.0;
			bool flag = true;
			collection.Add("Release\\6019_2a_Drop_SPCustomerSaleSummary.sql");
			collection.Add("Release\\6019_2b_Create_SPCustomerSaleSummary.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\RptCustomerOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6020()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6020.0;
			bool flag = true;
			collection.Add("Release\\6020_3_SP_Stock_ForallShop.sql");
			collection.Add("Release\\6020_6_spRevenueOtherIncome.sql");
			collection.Add("Release\\6020_7_spRevenueOtherIncome1.sql");
			collection.Add("Release\\6020_11a_vwtemp.sql");
			collection.Add("Release\\6020_11b_vwtemp.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseOrderBal.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnreport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptGRNDateWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnsummaryReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrCrossTab.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6021()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6021.0;
			bool flag = true;
			collection.Add("Release\\6021_1_spPurchase.sql");
			collection.Add("Release\\6021_5_alter_tbReceivableandPayable.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptBusinessWorth.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSalesReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6022()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6022.0;
			bool flag = true;
			collection.Add("Release\\6022_5_SPStockForAllShops.sql");
			collection.Add("Release\\6022_8_sp_dailyReconciliation.sql");
			collection.Add("Release\\6022_9_sp_stock_Modified.sql");
			collection.Add("Release\\6022_10_Alter_SPCostExpenses.sql");
			collection.Add("Release\\6022_11_spRevenueOtherIncome.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrCrossTab.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderBal.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6023()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6023.0;
			bool flag = true;
			collection.Add("Release\\6023_2_SP_StockMultiShop.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptAgeingPayable.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptAgeingReceivable.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6024()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6024.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptGRNDateWiseReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6025()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6025.0;
			bool flag = true;
			collection.Add("Release\\6025_2_Create_Table_tblAlertsMaster.sql");
			collection.Add("Release\\6025_3_Create_Table_tblAlertsDetail.sql");
			collection.Add("Release\\6025_4_Create_Table_tblAlertMessages.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6026()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6026.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberDiscountCoupons.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberLetters.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipCards.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipMailingLabel.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptDateWiseSalesReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6027()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6027.0;
			bool flag = true;
			collection.Add("Release\\6027_1_AlterView_vwGrnDateWiseReport.sql");
			collection.Add("Release\\6027_8_V_StrReport_a.sql");
			collection.Add("Release\\6027_8_V_StrReport_b.sql");
			collection.Add("Release\\6027_9_vwExpense_a.sql");
			collection.Add("Release\\6027_9_vwExpense_b.sql");
			collection.Add("Release\\6027_10_vwPosCash_a.sql");
			collection.Add("Release\\6027_10_vwPosCash_b.sql");
			collection.Add("Release\\6027_11_vwPosCashFlowMaster_a.sql");
			collection.Add("Release\\6027_11_vwPosCashFlowMaster_b.sql");
			collection.Add("Release\\6027_12_vwShiftInv_a.sql");
			collection.Add("Release\\6027_12_vwShiftInv_b.sql");
			collection.Add("Release\\6027_13_tbltmpPosReport.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6028()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6028.0;
			bool flag = true;
			collection.Add("Release\\6028_5_SP_Stock_MultipleShops.sql");
			collection.Add("Release\\6028_10_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6029()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6029.0;
			bool flag = true;
			collection.Add("Release\\6029_5_spProductSizes.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptCongnitiveLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabelHush.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels3.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels4.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels6.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels7.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels8.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels9.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels10.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels11.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels15.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels16.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels17.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabels2.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabelsWithCompany.rpt", blnisNew: true);
				funCopyReport("Product Reports", "\\crptProduct.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptSt.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6030()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6030.0;
			bool flag = true;
			collection.Add("Release\\6030_1_SpStockMultishop.sql");
			collection.Add("Release\\6030_2_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6031()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6031.0;
			bool flag = true;
			collection.Add("Release\\6031_2_spSalesInvoice.sql");
			collection.Add("Release\\6031_7_tempTable.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseReturn.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptCongnitiveLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6032()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6032.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6033()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6033.0;
			bool flag = true;
			collection.Add("Release\\6033_11_sp_stock.sql");
			collection.Add("Release\\6033_12a_sp_Stock_for_GRN.sql");
			collection.Add("Release\\6033_12b_sp_Stock_for_GRN.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices ", "\\rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6034()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6034.0;
			bool flag = true;
			collection.Add("Release\\6034_25_CrateTableTblSalesNPTill.sql");
			collection.Add("Release\\6034_26_CrateTableTblSalesLineItemsNPTill.sql");
			collection.Add("Release\\6034_29a_spBillInvoiceNew.sql");
			collection.Add("Release\\6034_29b_spBillInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices\\Custom Invoice", "\\rptCustomInvoiceGroupA4(ATALFA).rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptSaleInvoice.rdlc", blnisNew: true);
				funCopyReport("Audit Reports", "\\rptShopAuditing.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6035()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6035.0;
			bool flag = true;
			collection.Add("Release\\6035_2_sp_stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Audit Reports", "\\rptProductAudit.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6036()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6036.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports", "\\rptInvoice5Inch_Urdu.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6037()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6037.0;
			bool flag = true;
			collection.Add("Release\\6037_13_Sp_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6038()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6038.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6039()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6039.0;
			bool flag = true;
			collection.Add("Release\\6039_3_spPurchaseReturn.sql");
			collection.Add("Release\\6039_4_spPurchase.sql");
			collection.Add("Release\\6039_5_Sp_Stock_MultiShop.sql");
			collection.Add("Release\\6039_6a_SP_GRN_Cost.sql");
			collection.Add("Release\\6039_6b_SP_GRN_Cost.sql");
			collection.Add("Release\\6039_10a_spPurchase_GRN.sql");
			collection.Add("Release\\6039_10b_spPurchase_GRN.sql");
			collection.Add("Release\\6039_11_Sp_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6040()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6040.0;
			bool flag = true;
			collection.Add("Release\\6040_1_Sp_Stock.sql");
			collection.Add("Release\\6040_2a_SP_Stock_For_GRN1.sql");
			collection.Add("Release\\6040_2b_SP_Stock_For_GRN1.sql");
			collection.Add("Release\\6040_3a_SP_Stock_for_PhysicalAudit.sql");
			collection.Add("Release\\6040_3b_SP_Stock_for_PhysicalAudit.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6041()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6041.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptReturnMatrix.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6042()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6042.0;
			bool flag = true;
			collection.Add("Release\\6042_4a_TblTempPO_ArticlePF_Modified.sql");
			collection.Add("Release\\6042_4b_TblTempPO_ArticlePF_Modified.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6043()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6043.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6044()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6044.0;
			bool flag = true;
			collection.Add("Release\\6044_1_sqlTempSelection.sql");
			collection.Add("Release\\6044_7_AlterSP_Membershipletter_New.sql");
			collection.Add("Release\\6044_8_spMembershipMailinglbl.sql");
			collection.Add("Release\\6044_15_TmpLablesProductNameColumnLength250.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptSt.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6045()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6045.0;
			bool flag = true;
			collection.Add("Release\\6045_7_SpSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels5.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6046()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6046.0;
			bool flag = true;
			collection.Add("Release\\6046_1_AlterFun_GetSaleOtherIncome.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6050()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6050.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6051()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6051.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6052()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6052.0;
			bool flag = true;
			collection.Add("Release\\6052_1_a_Drop_fnGetSalesOtherIncome.sql");
			collection.Add("Release\\6052_1_b_Create_fnGetSalesOtherIncome.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6060()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6060.0;
			bool flag = true;
			collection.Add("Release\\6060_1_a_vewDeliveryChallan.sql");
			collection.Add("Release\\6060_1_b_vewDeliveryChallan.sql");
			collection.Add("Release\\6060_2_a_vewInvoiceDetails.sql");
			collection.Add("Release\\6060_2_b_vewInvoiceDetails.sql");
			collection.Add("Release\\6060_36_H06_Drop_Query.sql");
			collection.Add("Release\\6060_37_H06_CustomerReceipts_StoredProcedure.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Accounts Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerReceivableReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptChallanDelievery.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptInvoiceDetail.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6061()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6061.0;
			bool flag = true;
			collection.Add("Release\\6061_3_Alter_spMemberInfoShopWise.sql");
			collection.Add("Release\\6061_4_Alter_SPMemberShipCards.sql");
			collection.Add("Release\\6061_5_SP_Stock_MutliShop.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipCards.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6062()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6062.0;
			bool flag = true;
			collection.Add("Release\\6062_1_CR1209.sql");
			collection.Add("Release\\6062_2_CR 1209 Sale&ReturnCopies.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6063()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6063.0;
			bool flag = true;
			collection.Add("Release\\6063_5_Drop_spMembershipLetters.sql");
			collection.Add("Release\\6063_6_spMembershipLetters.sql");
			collection.Add("Release\\6063_12_spMembershipMailingLabel.sql");
			collection.Add("Release\\6063_13_spMembershipMailingLabel.sql");
			collection.Add("Release\\6063_14_Stock_MutliShop.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSalesReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberDiscountCoupons.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberLetters.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rpt60_sheet.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipMailingLabel.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6071()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6071.0;
			bool flag = true;
			collection.Add("Release\\6070_17_Drop_sp_CustomerCashReceipt.sql");
			collection.Add("Release\\6070_18_sp_CustomerCashReceipt.sql");
			collection.Add("Release\\6070_27_CR 1232_a_ SpPurchase_GRN.sql");
			collection.Add("Release\\6070_27_CR 1232_b_ SpPurchase_GRN.sql");
			collection.Add("Release\\6070_56_GRN_Post_Table.sql");
			collection.Add("Release\\6070_57_tblDefTouchGroupProduct.sql");
			collection.Add("Release\\6070_58_tblDefTouchGroups.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDateWiseBankDepositReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDateWiseCCBanksReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\CustomerCashReceipt.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerReceipt.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStWithSKU.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptDateWiseSupplierPayment.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnItemWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnSummary.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptSupplierPayment.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptShopSaleReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Stock Reports", "\\rptCurrentInventoryReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6070()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6070.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6072()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6071.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6073()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6073.0;
			bool flag = true;
			collection.Add("Release\\6073_2_DropSPMemberInfoShopWise.sql");
			collection.Add("Release\\6073_3_spMemberInfoShopWise.sql");
			collection.Add("Release\\6073_5_Rai@CR#1294-SP_Stock.sql");
			collection.Add("Release\\6073_6_DropTrigger_LocFYear.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberInfoShopWise.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6074()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6074.0;
			bool flag = true;
			collection.Add("Release\\6074_28_CR#1434_1_AlterTempSelection.sql");
			collection.Add("Release\\6074_29_CR#1434_2_dropSPMembershipCards.sql");
			collection.Add("Release\\6074_30_CR#1434_3_CreateSPMembershipCards.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6075()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6075.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6076()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6076.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6080()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6080.0;
			bool flag = true;
			collection.Add("Release\\6080_2_1_Drop_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6080_3_2_Create_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6080_4_8_MultipleLineItemDisc_Drop_Function_Script.sql");
			collection.Add("Release\\6080_5_9_Function_MultipleLineitemDiscount.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6081()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6081.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6082()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6082.0;
			bool flag = true;
			collection.Add("Release\\6082_9_AlterspMemberInfoShopWise.sql");
			collection.Add("Release\\6082_14_CR#1224_spMembershipCards.sql");
			collection.Add("Release\\6082_20_trgInsertingSMS_1.sql");
			collection.Add("Release\\6082_21_trgInsertingSMS_2.sql");
			collection.Add("Release\\6082_24_vw_tmpDuplicates_Drop.sql");
			collection.Add("Release\\6082_25_vw_tmpDuplicates.sql");
			collection.Add("Release\\6082_28_spCustomerSaleSummary1.sql");
			collection.Add("Release\\6082_29_spCustomerSaleSummary2.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6083()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6083.0;
			bool flag = true;
			collection.Add("Release\\6083_1_CR#1547_Dropspstockforgmroi.sql");
			collection.Add("Release\\6083_2_CR#1547_Createspstockforgmroi.sql");
			collection.Add("Release\\6083_3_CR#1547_AlterSP_Stock_for_GRN1.sql");
			collection.Add("Release\\6083_4_CR#1547_AlterSP_Stock_for_GRN.sql");
			collection.Add("Release\\6083_5_CR#1547_Alter_SPGet_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6083_6_CR#1547_Alter_SP_Stock_for_PhysicalAudit.sql");
			collection.Add("Release\\6083_10_tmpFutureDateTransactions_B05_TempTable_4a.sql");
			collection.Add("Release\\6083_11_tmpFutureDateTransactions_B05_TempTable_4b.sql");
			collection.Add("Release\\6083_12_spFutureDateTransactions_b05_5a.sql");
			collection.Add("Release\\6083_13_spFutureDateTransactions_b05_5b.sql");
			collection.Add("Release\\6083_17_SP_Stock.sql");
			collection.Add("Release\\6083_22_CR#22_DropSPStockForGMROI_a.sql");
			collection.Add("Release\\6083_22_SpStockForGMROI.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Audit Reports", "\\FutureDateTransactionReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6090()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection collection = new Collection();
			double num = 6090.0;
			bool flag = true;
			collection.Add("Release\\6090_3_Qa_SP_Get_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6090_4_SP_Get_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6090_5_H_Create_tblAdvanceOrder.sql");
			collection.Add("Release\\6090_5b_H_Create_tblAdvanceOrderDetail.sql");
			collection.Add("Release\\6090_6_H_AdvanceOrder_Drop_spAdvanceOrder.sql");
			collection.Add("Release\\6090_7_H_AdvanceOrder_spAdvanceOrder.sql");
			collection.Add("Release\\6090_8_H_Create_Table_tblDispatchOrder.sql");
			collection.Add("Release\\6090_9_H_Create_Table_tblDispatchOrderDetail.sql");
			collection.Add("Release\\6090_10_H_DispatchAdvanceOrder_Drop_spDispatchOrder.sql");
			collection.Add("Release\\6090_11_H_DispatchAdvanceOrder_spDispatchOrder.sql");
			collection.Add("Release\\6090_33_TQ_trgForSMS_1.sql");
			collection.Add("Release\\6090_34_TQ_trgForSMS_2.sql");
			collection.Add("Release\\6090_37_TQ_spSalesInvoiceNew_1.sql");
			collection.Add("Release\\6090_38_TQ_spSalesInvoiceNew_2.sql");
			collection.Add("Release\\6090_55_Qm_NonRep_tblSalesLineItemsNPTill_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_61_W_SpSalesInvoiceNew_Drop.sql");
			collection.Add("Release\\6090_62_W_SPSalesInvoiceNew-Create.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptAdvanceOrder.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptDispatchOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6091()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog_shop";
			Collection scriptCollection = new Collection();
			double num = 6091.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6092()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6092.0;
			bool flag = true;
			collection.Add("Release\\6092_2_AJ_HD_tblSalesLineItemsHolding_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6092_3_AJ_Qm_NonRep_tblSalesLineItemsNPTill_AddCol_produtct_batch_no.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyImages("Images", "\\grid_Setting_Saved.jpg", blnisNew: true);
				funCopyReport("Images", "\\save_grid_Setting.jpg", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6093()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6093.0;
			bool flag = true;
			collection.Add("Release\\6092_2_AJ_HD_tblSalesLineItemsHolding_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6092_3_AJ_Qm_NonRep_tblSalesLineItemsNPTill_AddCol_produtct_batch_no.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6094()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6094.0;
			bool flag = true;
			collection.Add("Release\\6093_26_W_1697_ReorderforNonReplicated.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6095()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6095.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6096()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6096.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptAdvanceOrder.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptDispatchOrder.rpt", blnisNew: true);
				funCopydLL("LSUserControl\\6096\\LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6097()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6097.0;
			bool flag = true;
			collection.Add("Release\\6097_1_H_1680_Create_tblShopStockAudit.sql");
			collection.Add("Release\\6097_2_H_1680_Create_tblWarehouseTransfer.sql");
			collection.Add("Release\\6097_3_H_1680_Create_tblShopStockAuditDetail.sql");
			collection.Add("Release\\6097_4_H_1680_Create_tblWarehouseTransferDetail.sql");
			collection.Add("Release\\6097_5_H_1680_Drop_spShopStockAudit.sql");
			collection.Add("Release\\6097_6_H_1680_Drop_spWarehouseTransfer.sql");
			collection.Add("Release\\6097_7_H_1680_Create_spShopStockAudit.sql");
			collection.Add("Release\\6097_8_H_1680_Create_spWarehouseTransfer.sql");
			collection.Add("Release\\6097_24_H_1797_Drop_tblTempPurchase.sql");
			collection.Add("Release\\6097_25_Q_1902_Drop_SpBillInvoiceNew_Script.sql");
			collection.Add("Release\\6097_26_Q_1902_spBillInvoiceNew.sql");
			collection.Add("Release\\6097_27_Q_1902_Drop_spSalesInvoiceNew_Script.sql");
			collection.Add("Release\\6097_28_Q_1902_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShopStockAudit.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptWarehouseTransfer.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6098()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6098.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6099()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6099.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6115()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6115.0;
			bool flag = true;
			collection.Add("Release\\6115_5_Q_SP_Get_Item_MultipleShops.sql");
			collection.Add("Release\\6115_6_Q_SP_Get_Item_MultipleShops.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptNewPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6114()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6114.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LSUserControl\\6114\\LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6113()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6113.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6112()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6112.0;
			collection.Add("Release\\6112_8_Q_2368_1_Drop_Procedure_Script.sql");
			collection.Add("Release\\6112_9_Q_2368_2_Create_Sp_PoIntransit_Script.sql");
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6111()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6111.0;
			collection.Add("Release\\6111_1_2450_1_T_DropProc_spPuchaseOrder.sql");
			collection.Add("Release\\6111_2_2450_2_T_CreateProc_spPuchaseOrder.sql");
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6110()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6110.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("Janus.Windows.GridEX.v3.dll");
				funCopydLL("Janus.Windows.Common.v3.dll");
				funCopydLL("Janus.Data.v3.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6109()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6109.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6108()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6108.0;
			bool flag = true;
			collection.Add("Release\\6108_1_R_NonRep_tblSalesLineItems_AddCol_TagedPrice.sql");
			collection.Add("Release\\6108_3_Q_spsalesinvoicenew_Drop_Script.sql");
			collection.Add("Release\\6108_4_Q_spSalesInvoiceNew_Create_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6107()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6107.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStDiscount.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport3inch.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6106()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6106.0;
			bool flag = true;
			collection.Add("Release\\6106_1_H_2050_1_Create_tblBarcodePrinterTemplate.sql");
			collection.Add("Release\\6106_2_H_2050_2_Create_tblBarcodePrinterTemplateDetail.sql");
			collection.Add("Release\\6106_6_Q_1996_DiscountCoulmnAdd_Script.sql");
			collection.Add("Release\\6106_7_H_2274_1_Drop_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6106_8_H_2274_2_Create_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6106_12_Q_New_ColumnAddin_tblsaleholding.sql");
			collection.Add("Release\\6106_16_Q_2248_ColumnAdd_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerOderNew.rpt", blnisNew: true);
				funCopyBarcodedLL("TSCLib.dll");
				funCopyBarcodedLL("TSCLib.lib");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6105()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6105.0;
			bool flag = true;
			collection.Add("Release\\6105_10_Q_spsalesinvoicenew_Dropprocedure.sql");
			collection.Add("Release\\6105_11_Q_spSalesInvoiceNew_Update_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6104()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6104.0;
			bool flag = true;
			collection.Add("Release\\6104_9_Q_spsalesinvoicenew_Dropprocedure.sql");
			collection.Add("Release\\6104_10_Q_spSalesInvoiceNew_Update_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6103()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6103.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6102()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6102.0;
			bool flag = true;
			collection.Add("Release\\6102_4_RA_1789_1_tblScreenCustomization_TableScript.sql");
			collection.Add("Release\\6102_5_RA_1789_2_tblScreenCustomization_DataScript.sql");
			collection.Add("Release\\6102_6_RA__1789_3_ScreenCustomization_SecurityScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6101()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6101.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6100()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6100.0;
			if (true)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile_ForShopRelease(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports", "\\rptChallanDelievery.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptInvoiceDetail.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void WritePathInRegistry()
	{
		try
		{
			string empty = string.Empty;
			object obj = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Lumensoft\\", writable: true);
			if (obj == null)
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\", writable: true);
				RegistryKey registryKey2 = registryKey.CreateSubKey("Lumensoft\\");
				registryKey2.SetValue("Candela Path", Application.StartupPath.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private static bool funCopyImages(string strFolderName, string strFileName, bool blnisNew = false)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			if (!Directory.Exists(text + strFolderName))
			{
				Directory.CreateDirectory(text + strFolderName);
			}
			string text2 = text + "Release\\" + strFolderName + strFileName;
			string text3 = text + strFolderName + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					result = true;
				}
				else
				{
					File.Copy(text2, text3, overwrite: true);
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funCopyBarcodedLL(string strFileName)
	{
		bool result = default(bool);
		try
		{
			string text;
			if (Directory.Exists("c:\\lumensoft"))
			{
				text = "c:\\lumensoft";
			}
			else
			{
				Directory.CreateDirectory("c:\\lumensoft");
				text = "c:\\lumensoft";
			}
			string text2 = Application.StartupPath + "\\Release\\" + strFileName;
			string text3 = text + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funCopydLL(string strFileName)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			string text2 = text + "Release\\" + strFileName;
			string text3 = text + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
