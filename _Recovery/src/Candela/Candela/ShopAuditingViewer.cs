using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class ShopAuditingViewer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("CR")]
	private CrystalReportViewer _CR;

	private ArrayList objArrlistParamter;

	private Hashtable objHashTableParamter;

	private Hashtable objReportViewOption;

	private int intLoopIndex;

	private string strCriteriaList;

	public DataTable rsShopAndProducts;

	public DataTable rsStockIn_Production;

	public DataTable rsStockIn;

	public DataTable rsStockIn_StrReceived;

	public DataTable rsStockIn_SaleReturns;

	public DataTable rsStockIn_WastagePlus;

	public DataTable rsStockIn_AdjustmentPlus;

	public DataTable rsStockOut_StrDispatched;

	public DataTable rsStockOut_Sales;

	public DataTable rsStockOut_WastageMinus;

	public DataTable rsStockOut_AdjustmentMinus;

	public DataTable rsStockOut;

	public DataTable rsStockBal;

	internal virtual CrystalReportViewer CR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CR = value;
		}
	}

	public ShopAuditingViewer()
	{
		base.Load += rptViewer_Load;
		__ENCAddToList(this);
		rsShopAndProducts = new DataTable();
		rsStockIn_Production = new DataTable();
		rsStockIn = new DataTable();
		rsStockIn_StrReceived = new DataTable();
		rsStockIn_SaleReturns = new DataTable();
		rsStockIn_WastagePlus = new DataTable();
		rsStockIn_AdjustmentPlus = new DataTable();
		rsStockOut_StrDispatched = new DataTable();
		rsStockOut_Sales = new DataTable();
		rsStockOut_WastageMinus = new DataTable();
		rsStockOut_AdjustmentMinus = new DataTable();
		rsStockOut = new DataTable();
		rsStockBal = new DataTable();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.CR = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
		this.SuspendLayout();
		this.CR.ActiveViewIndex = -1;
		this.CR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.CR.DisplayGroupTree = false;
		this.CR.Dock = System.Windows.Forms.DockStyle.Fill;
		CrystalDecisions.Windows.Forms.CrystalReportViewer cR = this.CR;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		cR.Location = location;
		this.CR.Name = "CR";
		this.CR.SelectionFormula = "";
		CrystalDecisions.Windows.Forms.CrystalReportViewer cR2 = this.CR;
		System.Drawing.Size size = new System.Drawing.Size(1028, 744);
		cR2.Size = size;
		this.CR.TabIndex = 0;
		this.CR.ViewTimeSelectionFormula = "";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.CR);
		this.Name = "ShopAuditingViewer";
		this.Text = "Report Viewer";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.ResumeLayout(false);
	}

	private void funShowReport(ref string rptPath, string strRecordSelection = "")
	{
		ReportDocument reportDocument = new ReportDocument();
		string text = ConfigurationManager.AppSettings["StrUserName"];
		string text2 = ConfigurationManager.AppSettings["StrPassword"];
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"];
		string text4 = ConfigurationManager.AppSettings["StrDBName"];
		string text5 = ConfigurationManager.AppSettings["ReportPath"];
		if (!text.Contains("sa"))
		{
			text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
		}
		if (!text2.Contains("lumensoft"))
		{
			text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
		}
		text5 = ModUtlVariables.gstrReportPath;
		ConnectionInfo connectionInfo = new ConnectionInfo();
		ReportDocument reportDocument2 = new ReportDocument();
		reportDocument.Load(text5 + rptPath, text3);
		reportDocument.DataSourceConnections[0].SetConnection(text3, text4, Conversions.ToString(Value: false), text2);
		reportDocument.DataSourceConnections[0].SetLogon(text, text2);
		ConnectionInfo connectionInfo2 = connectionInfo;
		connectionInfo2.UserID = text;
		connectionInfo2.Password = text2;
		connectionInfo2.ServerName = text3;
		connectionInfo2.DatabaseName = text4;
		connectionInfo2 = null;
		Database database = reportDocument.Database;
		Tables tables = database.Tables;
		TableLogOnInfo logOnInfo = default(TableLogOnInfo);
		foreach (Table item in tables)
		{
			logOnInfo = item.LogOnInfo;
			logOnInfo.ConnectionInfo = connectionInfo;
			item.ApplyLogOnInfo(logOnInfo);
		}
		ParameterValues parameterValues = new ParameterValues();
		ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
		foreach (object key in objHashTableParamter.Keys)
		{
			string text6 = Conversions.ToString(key);
			if ((Operators.CompareString(text6, "ReportPath", TextCompare: false) != 0) & (Operators.CompareString(text6, "ExportRights", TextCompare: false) != 0) & (Operators.CompareString(text6, "PrintRights", TextCompare: false) != 0) & (Operators.CompareString(text6, "DataTable", TextCompare: false) != 0))
			{
				parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text6]);
				ParameterFieldDefinitions parameterFields = reportDocument.DataDefinition.ParameterFields;
				ParameterFieldDefinition parameterFieldDefinition = parameterFields[text6];
				parameterValues.Add(parameterDiscreteValue);
				parameterFieldDefinition.ApplyCurrentValues(parameterValues);
			}
		}
		checked
		{
			int num = reportDocument.ReportDefinition.Sections.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = reportDocument.ReportDefinition.Sections[num2].ReportObjects.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					Section section = reportDocument.ReportDefinition.Sections[num2];
					if (section.ReportObjects[num6].Kind == ReportObjectKind.SubreportObject)
					{
						SubreportObject subreportObject = (SubreportObject)section.ReportObjects[num6];
						reportDocument2 = subreportObject.OpenSubreport(subreportObject.SubreportName);
						int num8 = reportDocument2.Database.Tables.Count - 1;
						int num9 = 0;
						while (true)
						{
							int num10 = num9;
							num4 = num8;
							if (num10 > num4)
							{
								break;
							}
							reportDocument2.Database.Tables[num9].ApplyLogOnInfo(logOnInfo);
							reportDocument2.Database.Tables[num9].ApplyLogOnInfo(logOnInfo);
							num9++;
						}
					}
					section = null;
					num6++;
				}
				num2++;
			}
			if (Strings.Len(strRecordSelection.Trim()) > 0)
			{
				reportDocument.RecordSelectionFormula = strRecordSelection;
			}
			if (objReportViewOption != null)
			{
				if (objReportViewOption["Left Margin"] != null)
				{
					CR.Left = Conversions.ToInteger(Operators.MultiplyObject(Operators.MultiplyObject(objReportViewOption["Left Margin"], 2.5), 567));
				}
				if (objReportViewOption["Right Margin"] != null)
				{
				}
				if (objReportViewOption["Top Margin"] != null)
				{
					CR.Top = Conversions.ToInteger(Operators.MultiplyObject(Operators.MultiplyObject(objReportViewOption["Top Margin"], 2.5), 567));
				}
			}
			if (objHashTableParamter["ShowHeader"] != null)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address");
				reportDocument.SetParameterValue("ShowAddress", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2)), "ReportHeader.rpt");
				reportDocument.SetParameterValue("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "ReportHeader.rpt");
				reportDocument.SetParameterValue("strCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "ReportHeader.rpt");
			}
			if (objReportViewOption != null)
			{
				if (objReportViewOption["Print Option"] != null)
				{
					CR.PrintReport();
				}
				else
				{
					CR.ReportSource = reportDocument;
				}
			}
			else
			{
				CR.ReportSource = reportDocument;
			}
			CR.ShowExportButton = Conversions.ToBoolean(objHashTableParamter["ExportRights"]);
			CR.ShowPrintButton = Conversions.ToBoolean(objHashTableParamter["PrintRights"]);
		}
	}

	private void rptViewer_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		strCriteriaList = Conversions.ToString(global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria]);
		objHashTableParamter = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList];
		objReportViewOption = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption];
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption);
		if (strCriteriaList != null)
		{
			string rptPath = Conversions.ToString(objHashTableParamter["ReportPath"]);
			funShowReport(ref rptPath, strCriteriaList);
		}
		else
		{
			string rptPath = Conversions.ToString(objHashTableParamter["ReportPath"]);
			funShowReport(ref rptPath);
		}
	}

	public ParameterFields AddCompanyInfoParam()
	{
		string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
		string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address");
		ParameterFields parameterFields = new ParameterFields();
		ParameterField parameterField = new ParameterField();
		ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
		parameterField.ParameterFieldName = "ShowHeader";
		parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0, true, systemConfigurationValue));
		parameterField.CurrentValues.Add(parameterDiscreteValue);
		parameterFields.Add(parameterField);
		parameterField.ParameterFieldName = "ShowAddress";
		parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2));
		parameterField.CurrentValues.Add(parameterDiscreteValue);
		parameterFields.Add(parameterField);
		parameterField.ParameterFieldName = "strCompanyName";
		parameterDiscreteValue.Value = global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name");
		parameterField.CurrentValues.Add(parameterDiscreteValue);
		parameterFields.Add(parameterField);
		parameterField.ParameterFieldName = "strCompanyAddress";
		parameterDiscreteValue.Value = global::Utility.Utility.GetSystemConfigurationValue("Company_Address");
		parameterField.CurrentValues.Add(parameterDiscreteValue);
		parameterFields.Add(parameterField);
		return parameterFields;
	}

	private void SetDBLogonForSubreports(ConnectionInfo myConnectionInfo, ReportDocument myReportDocument, string db)
	{
		Sections sections = myReportDocument.ReportDefinition.Sections;
		foreach (Section item in sections)
		{
			ReportObjects reportObjects = item.ReportObjects;
			foreach (ReportObject item2 in reportObjects)
			{
				if (item2.Kind == ReportObjectKind.SubreportObject)
				{
					SubreportObject subreportObject = (SubreportObject)item2;
					ReportDocument myReportDocument2 = subreportObject.OpenSubreport(subreportObject.SubreportName);
					SetDBLogonForReport(myConnectionInfo, myReportDocument2, db);
				}
			}
		}
	}

	private void SetDBLogonForReport(ConnectionInfo myConnectionInfo, ReportDocument myReportDocument, string db)
	{
		Tables tables = myReportDocument.Database.Tables;
		foreach (Table item in tables)
		{
			TableLogOnInfo logOnInfo = item.LogOnInfo;
			logOnInfo.ConnectionInfo = myConnectionInfo;
			item.ApplyLogOnInfo(logOnInfo);
			item.Location = db + ".dbo." + item.Location.Substring(checked(item.Location.LastIndexOf(".") + 1));
		}
	}
}
