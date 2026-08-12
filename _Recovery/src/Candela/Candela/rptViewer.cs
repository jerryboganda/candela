using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptViewer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("CR")]
	private CrystalReportViewer _CR;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtEmailTo")]
	private TextBox _txtEmailTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSendMail")]
	private Button _btnSendMail;

	[AccessedThroughProperty("txtMessageBody")]
	private TextBox _txtMessageBody;

	[AccessedThroughProperty("lblEmail")]
	private LinkLabel _lblEmail;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnLoadEmailAddresses")]
	private Button _btnLoadEmailAddresses;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("lnkExportCSV")]
	private LinkLabel _lnkExportCSV;

	private ArrayList objArrlistParamter;

	private Hashtable objHashTableParamter;

	private Hashtable objReportViewOption;

	private int intLoopIndex;

	private string strCriteriaList;

	private string StrEMails;

	private string strFilename;

	private string strExportPath;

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
			CrystalDecisions.Windows.Forms.RefreshEventHandler value2 = CR_ReportRefresh;
			if (_CR != null)
			{
				_CR.ReportRefresh -= value2;
			}
			_CR = value;
			if (_CR != null)
			{
				_CR.ReportRefresh += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual TextBox txtSubject
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubject = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual TextBox txtEmailTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtEmailTo_KeyPress;
			if (_txtEmailTo != null)
			{
				_txtEmailTo.KeyPress -= value2;
			}
			_txtEmailTo = value;
			if (_txtEmailTo != null)
			{
				_txtEmailTo.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Button btnSendMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendMail_Click;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click -= value2;
			}
			_btnSendMail = value;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click += value2;
			}
		}
	}

	internal virtual TextBox txtMessageBody
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessageBody;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMessageBody = value;
		}
	}

	internal virtual LinkLabel lblEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_lblEmail != null)
			{
				_lblEmail.LinkClicked -= value2;
			}
			_lblEmail = value;
			if (_lblEmail != null)
			{
				_lblEmail.LinkClicked += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadEmailAddresses
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadEmailAddresses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadEmailAddresses_Click;
			if (_btnLoadEmailAddresses != null)
			{
				_btnLoadEmailAddresses.Click -= value2;
			}
			_btnLoadEmailAddresses = value;
			if (_btnLoadEmailAddresses != null)
			{
				_btnLoadEmailAddresses.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual LinkLabel lnkExportCSV
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkExportCSV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkExportCSV_LinkClicked;
			if (_lnkExportCSV != null)
			{
				_lnkExportCSV.LinkClicked -= value2;
			}
			_lnkExportCSV = value;
			if (_lnkExportCSV != null)
			{
				_lnkExportCSV.LinkClicked += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public rptViewer()
	{
		base.Load += rptViewer_Load;
		__ENCAddToList(this);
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnLoadEmailAddresses = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSendMail = new System.Windows.Forms.Button();
		this.txtMessageBody = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtEmailTo = new System.Windows.Forms.TextBox();
		this.lblEmail = new System.Windows.Forms.LinkLabel();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.lnkExportCSV = new System.Windows.Forms.LinkLabel();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.CR.ActiveViewIndex = -1;
		this.CR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.CR.Cursor = System.Windows.Forms.Cursors.Default;
		this.CR.Dock = System.Windows.Forms.DockStyle.Fill;
		CrystalDecisions.Windows.Forms.CrystalReportViewer cR = this.CR;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		cR.Location = location;
		this.CR.Name = "CR";
		CrystalDecisions.Windows.Forms.CrystalReportViewer cR2 = this.CR;
		System.Drawing.Size size = new System.Drawing.Size(1028, 744);
		cR2.Size = size;
		this.CR.TabIndex = 0;
		this.CR.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnLoadEmailAddresses);
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnSendMail);
		this.GroupBox1.Controls.Add(this.txtMessageBody);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtSubject);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtEmailTo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(703, 53);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(313, 272);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "E-Mail Options";
		this.GroupBox1.Visible = false;
		System.Windows.Forms.Button button = this.btnLoadEmailAddresses;
		location = new System.Drawing.Point(173, 11);
		button.Location = location;
		this.btnLoadEmailAddresses.Name = "btnLoadEmailAddresses";
		System.Windows.Forms.Button button2 = this.btnLoadEmailAddresses;
		size = new System.Drawing.Size(134, 23);
		button2.Size = size;
		this.btnLoadEmailAddresses.TabIndex = 8;
		this.btnLoadEmailAddresses.Text = "Load Email Addresses";
		this.btnLoadEmailAddresses.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(232, 242);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.Button1.TabIndex = 7;
		this.Button1.Text = "&Cancel";
		this.Button1.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 125);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Message:";
		System.Windows.Forms.Button button5 = this.btnSendMail;
		location = new System.Drawing.Point(151, 242);
		button5.Location = location;
		this.btnSendMail.Name = "btnSendMail";
		System.Windows.Forms.Button button6 = this.btnSendMail;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnSendMail.TabIndex = 6;
		this.btnSendMail.Text = "&Send Mail";
		this.btnSendMail.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMessageBody;
		location = new System.Drawing.Point(67, 122);
		textBox.Location = location;
		this.txtMessageBody.Multiline = true;
		this.txtMessageBody.Name = "txtMessageBody";
		System.Windows.Forms.TextBox textBox2 = this.txtMessageBody;
		size = new System.Drawing.Size(240, 114);
		textBox2.Size = size;
		this.txtMessageBody.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 99);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Subject:";
		System.Windows.Forms.TextBox textBox3 = this.txtSubject;
		location = new System.Drawing.Point(67, 96);
		textBox3.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox4 = this.txtSubject;
		size = new System.Drawing.Size(240, 20);
		textBox4.Size = size;
		this.txtSubject.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 41);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label6.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "E-Mail To:";
		System.Windows.Forms.TextBox textBox5 = this.txtEmailTo;
		location = new System.Drawing.Point(67, 38);
		textBox5.Location = location;
		this.txtEmailTo.Multiline = true;
		this.txtEmailTo.Name = "txtEmailTo";
		System.Windows.Forms.TextBox textBox6 = this.txtEmailTo;
		size = new System.Drawing.Size(240, 52);
		textBox6.Size = size;
		this.txtEmailTo.TabIndex = 1;
		this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblEmail.AutoSize = true;
		this.lblEmail.Enabled = false;
		System.Windows.Forms.LinkLabel linkLabel = this.lblEmail;
		location = new System.Drawing.Point(950, 37);
		linkLabel.Location = location;
		this.lblEmail.Name = "lblEmail";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblEmail;
		size = new System.Drawing.Size(66, 13);
		linkLabel2.Size = size;
		this.lblEmail.TabIndex = 3;
		this.lblEmail.TabStop = true;
		this.lblEmail.Text = "E-Mail report";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.lnkExportCSV.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lnkExportCSV.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnkExportCSV;
		location = new System.Drawing.Point(784, 9);
		linkLabel3.Location = location;
		this.lnkExportCSV.Name = "lnkExportCSV";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnkExportCSV;
		size = new System.Drawing.Size(77, 13);
		linkLabel4.Size = size;
		this.lnkExportCSV.TabIndex = 4;
		this.lnkExportCSV.TabStop = true;
		this.lnkExportCSV.Text = "Export To CSV";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.lnkExportCSV);
		this.Controls.Add(this.lblEmail);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.CR);
		this.Name = "rptViewer";
		this.Text = "rptViewer";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void funShowReport(ref string rptPath, string strRecordSelection = "")
	{
		ReportDocument reportDocument = new ReportDocument();
		string cON_STR = SQLHelper.CON_STR;
		string text = ConfigurationManager.AppSettings["StrDBServerName"];
		string text2 = ConfigurationManager.AppSettings["StrDBName"];
		string text3 = ConfigurationManager.AppSettings["ReportPath"];
		string text4 = default(string);
		string text5 = default(string);
		if (cON_STR.Contains("Password"))
		{
			text4 = ConfigurationManager.AppSettings["StrUserName"];
			text5 = ConfigurationManager.AppSettings["StrPassword"];
			if (!text4.Contains("sa"))
			{
				text4 = global::Utility.Utility.SymmetricEncryption.Decrypt(text4, "f");
			}
			if (!text5.Contains("lumensoft"))
			{
				text5 = global::Utility.Utility.SymmetricEncryption.Decrypt(text5, "f");
			}
		}
		text3 = ModUtlVariables.gstrReportPath;
		ConnectionInfo connectionInfo = new ConnectionInfo();
		ReportDocument reportDocument2 = new ReportDocument();
		reportDocument.Load(text3 + rptPath);
		reportDocument.DataSourceConnections[0].SetConnection(text, text2, useIntegratedSecurity: true);
		if (cON_STR.Contains("Password"))
		{
			reportDocument.DataSourceConnections[0].SetLogon(text4, text5);
		}
		if (objHashTableParamter["DataTable"] != null)
		{
			reportDocument.SetDataSource(global::Utility.Utility.gReportDataTable);
		}
		ConnectionInfo connectionInfo2 = connectionInfo;
		if (cON_STR.Contains("Password"))
		{
			connectionInfo2.UserID = text4;
			connectionInfo2.Password = text5;
		}
		connectionInfo2.ServerName = text;
		connectionInfo2.DatabaseName = text2;
		connectionInfo2 = null;
		if (!cON_STR.Contains("Password"))
		{
			connectionInfo.IntegratedSecurity = true;
		}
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
				try
				{
					parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text6]);
					ParameterFieldDefinitions parameterFields = reportDocument.DataDefinition.ParameterFields;
					ParameterFieldDefinition parameterFieldDefinition = parameterFields[text6];
					parameterValues.Add(parameterDiscreteValue);
					parameterFieldDefinition.ApplyCurrentValues(parameterValues);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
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
			PageMargins pageMargins = reportDocument.PrintOptions.PageMargins;
			if (objReportViewOption != null)
			{
				if (objReportViewOption["Left Margin"] != null)
				{
					pageMargins.leftMargin = Conversions.ToInteger(Operators.MultiplyObject(Operators.MultiplyObject(objReportViewOption["Left Margin"], 2.5), 567));
				}
				if (objReportViewOption["Right Margin"] != null)
				{
				}
				if (objReportViewOption["Top Margin"] != null)
				{
					pageMargins.topMargin = Conversions.ToInteger(Operators.MultiplyObject(Operators.MultiplyObject(objReportViewOption["Top Margin"], 2.5), 567));
				}
				reportDocument.PrintOptions.ApplyPageMargins(pageMargins);
			}
			if (objHashTableParamter["ShowHeader"] != null)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address");
				reportDocument.SetParameterValue("ShowAddress", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2)), "ReportHeader.rpt");
				if ((Operators.CompareString(rptPath, "\\Shop Activiites\\crptPosDayEndClosingReport.rpt", TextCompare: false) == 0) | (Operators.CompareString(rptPath, "\\Shop Activiites\\rptPOSCashManagement.rpt", TextCompare: false) == 0))
				{
					reportDocument.SetParameterValue("strCompanyName", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintShopNameonReports").ToUpper(), "FALSE", TextCompare: false) == 0, global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), "ReportHeader.rpt");
					reportDocument.SetParameterValue("strCompanyAddress", RuntimeHelpers.GetObjectValue(objHashTableParamter["StrCompanyAddress"]), "ReportHeader.rpt");
				}
				else
				{
					reportDocument.SetParameterValue("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "ReportHeader.rpt");
					reportDocument.SetParameterValue("strCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "ReportHeader.rpt");
				}
			}
			foreach (ParameterField parameterField in reportDocument.ParameterFields)
			{
				if (Operators.CompareString(parameterField.Name.ToString(), "ProductImage", TextCompare: false) == 0)
				{
					reportDocument.SetParameterValue("ProductImage", Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images\\Products\\"));
				}
			}
			if (objReportViewOption != null)
			{
				if (objReportViewOption["Print Option"] != null)
				{
					int nCopies = ((!(Conversion.Val(RuntimeHelpers.GetObjectValue(objReportViewOption["Print Option"])) > 0.0)) ? 1 : ((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(objReportViewOption["Print Option"])))));
					reportDocument.PrintToPrinter(nCopies, collated: false, 0, 0);
					Close();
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
			if (objReportViewOption != null && objReportViewOption["Sort Option"] != null)
			{
				DatabaseFieldDefinition field = (DatabaseFieldDefinition)NewLateBinding.LateGet(reportDocument.Database.Tables[0].Fields, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(objReportViewOption["Sort Option"]) }, null, null, null);
				try
				{
					reportDocument.DataDefinition.SortFields[0].Field = field;
					reportDocument.DataDefinition.SortFields[0].SortDirection = SortDirection.AscendingOrder;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
			}
			CR.ShowExportButton = Conversions.ToBoolean(objHashTableParamter["ExportRights"]);
			CR.ShowPrintButton = Conversions.ToBoolean(objHashTableParamter["PrintRights"]);
			lblEmail.Enabled = true;
			reportDocument = null;
		}
	}

	public void ExportToCSV()
	{
		ReportDocument reportDocument = new ReportDocument();
		reportDocument = (ReportDocument)CR.ReportSource;
		ExportOptions exportOptions = new ExportOptions();
		DiskFileDestinationOptions diskFileDestinationOptions = new DiskFileDestinationOptions();
		CharacterSeparatedValuesFormatOptions characterSeparatedValuesFormatOptions = ExportOptions.CreateCharacterSeparatedValuesFormatOptions();
		ParameterValues parameterValues = new ParameterValues();
		ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
		DateTime dateTime = DateTime.Now;
		int shopId = default(int);
		foreach (object key in objHashTableParamter.Keys)
		{
			string text = Conversions.ToString(key);
			if ((Operators.CompareString(text, "@ShopIds", TextCompare: false) == 0) | (Operators.CompareString(text, "@ShopIdsFrom", TextCompare: false) == 0))
			{
				try
				{
					parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text]);
					shopId = Conversions.ToInteger(parameterDiscreteValue.Value);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			else if (Operators.CompareString(text, "@FromDate", TextCompare: false) == 0)
			{
				parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text]);
				dateTime = Conversions.ToDate(parameterDiscreteValue.Value);
			}
		}
		string shopName = GetShopName(shopId);
		string text2 = shopName + "_1_" + Strings.Format(dateTime, "yyyy") + Strings.Format(dateTime, "MM") + Strings.Format(dateTime, "dd");
		diskFileDestinationOptions.DiskFileName = strExportPath + text2 + ".txt";
		characterSeparatedValuesFormatOptions.SeparatorText = string.Empty;
		characterSeparatedValuesFormatOptions.Delimiter = ";";
		characterSeparatedValuesFormatOptions.ReportSectionsOption = CsvExportSectionsOption.DoNotExport;
		characterSeparatedValuesFormatOptions.GroupSectionsOption = CsvExportSectionsOption.ExportIsolated;
		characterSeparatedValuesFormatOptions.ExportMode = CsvExportMode.Standard;
		exportOptions.ExportFormatType = ExportFormatType.CharacterSeparatedValues;
		exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
		exportOptions.ExportDestinationOptions = diskFileDestinationOptions;
		exportOptions.ExportFormatOptions = characterSeparatedValuesFormatOptions;
		reportDocument.Export(exportOptions);
		if (Operators.CompareString(strExportPath, "", TextCompare: false) == 0)
		{
			ModifyTheFile(ModUtlVariables.gstrReportPath + "\\..\\" + strExportPath + text2 + ".txt");
		}
		else
		{
			ModifyTheFile(strExportPath + text2 + ".txt");
		}
	}

	private string GetShopName(int ShopId)
	{
		string result = default(string);
		try
		{
			string strSql = "Select Shop_Code from tblDefshops where shop_id = " + Conversions.ToString(ShopId);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				result = dataRow[0].ToString();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void rptViewer_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WL").ToLower(), "1", TextCompare: false) == 0)
				{
					ShowIcon = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			bool result = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if ((Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				lblEmail.Visible = false;
			}
			strExportPath = global::Utility.Utility.GetSystemConfigurationValue("ReportExportPathforEmail");
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		strCriteriaList = Conversions.ToString(global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria]);
		objHashTableParamter = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList];
		objReportViewOption = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption];
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption);
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria);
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
		if (ModUtlVariables.gblnIsTrainingMode)
		{
			lblEmail.Visible = false;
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

	public void ExportToPDF()
	{
		ReportDocument reportDocument = new ReportDocument();
		reportDocument = (ReportDocument)CR.ReportSource;
		DiskFileDestinationOptions diskFileDestinationOptions = new DiskFileDestinationOptions();
		PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
		if (Text.Contains("/"))
		{
			Text = Text.Replace("/", "&");
		}
		object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ReportExportPathforEmail");
		if (Operators.ConditionalCompareObjectEqual(systemConfigurationValue, "", TextCompare: false))
		{
			strFilename = "c:\\" + Text + ".pdf";
		}
		else
		{
			strFilename = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.AddObject(Operators.AddObject("", systemConfigurationValue), ""), Text), ".pdf"));
		}
		diskFileDestinationOptions.DiskFileName = strFilename;
		ExportOptions exportOptions = reportDocument.ExportOptions;
		ExportOptions exportOptions2 = exportOptions;
		exportOptions2.ExportDestinationType = ExportDestinationType.DiskFile;
		exportOptions2.ExportFormatType = ExportFormatType.PortableDocFormat;
		exportOptions2.DestinationOptions = diskFileDestinationOptions;
		exportOptions2.FormatOptions = formatOptions;
		exportOptions2 = null;
		try
		{
			reportDocument.Export();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtEmailTo.Text = string.Empty;
			txtSubject.Text = string.Empty;
			txtMessageBody.Text = null;
			StrEMails = string.Empty;
			GroupBox1.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (StrEMails.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailAddValidation"));
				txtEmailTo.Focus();
				return false;
			}
			if (txtSubject.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSubjectValidatin"));
				txtSubject.Focus();
				return false;
			}
			if (txtMessageBody.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageDescValidation"));
				txtMessageBody.Focus();
				return false;
			}
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3") || Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MailServerPassword"), string.Empty, TextCompare: false) != 0)
			{
				return true;
			}
			ModUtlGlobalFunctions.ShowErrorMessage("Problem found in SMTP Server configuration, please check if you have configured server properly");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public void SendEmail()
	{
		try
		{
			Application.DoEvents();
			BuildEmail();
			Application.DoEvents();
			if (!IsValidate())
			{
				Application.DoEvents();
				return;
			}
			Application.DoEvents();
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceSendEmail"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				global::Utility.Utility.SendMail(global::Utility.Utility.MailSender, "", StrEMails, txtSubject.Text, txtMessageBody.Text, Conversions.ToString(Interaction.IIf(strFilename.Trim().Length > 0, strFilename.Trim(), "")), IS_HTMLFormat: false);
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailSentSucc"));
				ReSetControls();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	public void BuildEmail()
	{
		StrEMails = txtEmailTo.Text;
	}

	private void btnSendMail_Click(object sender, EventArgs e)
	{
		SendEmail();
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			ExportToPDF();
			Application.DoEvents();
			GroupBox1.Visible = true;
			Application.DoEvents();
			txtEmailTo.Focus();
			Application.DoEvents();
			txtSubject.Text = Text;
			Application.DoEvents();
			txtMessageBody.Text = Text + " as on " + Conversions.ToString(DateTime.Now);
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				btnLoadEmailAddresses.Visible = true;
			}
			else
			{
				btnLoadEmailAddresses.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	private void btnLoadEmailAddresses_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				ReadExcelFile();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if ((Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
			{
				return;
			}
			empty2 = OpenFileDialog1.FileName;
			empty = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"";
			oleDbConnection = new OleDbConnection(empty);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
			string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
			DataTable dataTable = new DataTable("EmailAddresses");
			oleDbDataAdapter.Fill(dataTable);
			string text2 = txtEmailTo.Text;
			if ((Operators.CompareString(text2, "", TextCompare: false) != 0) & text2.Contains("; "))
			{
				text2 += "; ";
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if (Operators.CompareString(row["Country Email"].ToString(), "", TextCompare: false) != 0)
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2, row["Country Email"]), "; "));
				}
			}
			txtEmailTo.Text = text2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSourceFileFormat"));
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	private void txtEmailTo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			decimal d = new decimal(Strings.Asc(e.KeyChar));
			if (decimal.Compare(d, 32m) == 0)
			{
				txtEmailTo.Text = txtEmailTo.Text.Trim() + ";";
				txtEmailTo.SelectionStart = txtEmailTo.Text.Length;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void CR_ReportRefresh(object source, ViewerEventArgs e)
	{
		try
		{
			e.Handled = true;
			NewLateBinding.LateCall(CR.ReportSource, null, "Refresh", new object[0], null, null, null, IgnoreReturn: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lnkExportCSV_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			ExportToCSV();
			ModUtlGlobalFunctions.ShowInformationMessage("Report has been exported successfully at " + strExportPath);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	public void ModifyTheFile(string sfile)
	{
		checked
		{
			try
			{
				List<string> list = new List<string>();
				using (StreamReader streamReader = new StreamReader(sfile))
				{
					while (!streamReader.EndOfStream)
					{
						list.Add(streamReader.ReadLine());
					}
				}
				int num = list.Count - 1;
				while (true)
				{
					int num2 = num;
					int num3 = 0;
					if (num2 < num3)
					{
						break;
					}
					string text = list[num];
					text = list[num].Trim(';');
					text = text.Replace(";;", ";");
					text = text.Replace(";,;", ";");
					text = text.Replace(";,", ";");
					text = text.Replace(",;", ";");
					text = text.Replace(",,", ";");
					text = text.Replace(",", ";");
					list[num] = text.Trim(';');
					num += -1;
				}
				using StreamWriter streamWriter = new StreamWriter(sfile);
				foreach (string item in list)
				{
					streamWriter.WriteLine(item);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}
	}
}
