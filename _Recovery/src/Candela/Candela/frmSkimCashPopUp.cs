using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSkimCashPopUp : Form
{
	private enum EnumCashRecevieSkim
	{
		Received,
		Skimmed
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtCashAvailable")]
	private TextBox _txtCashAvailable;

	[AccessedThroughProperty("grbSkimmedAmount")]
	private GroupBox _grbSkimmedAmount;

	[AccessedThroughProperty("chkprintskimrpt")]
	private CheckBox _chkprintskimrpt;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	private string mode;

	private POSCashManagment mobjModel;

	private int intPKID;

	private int intShopClosingID;

	private bool IsClosed;

	private DateTime OpeningDate;

	private DateTime ClosingDate;

	private double cashReceived;

	private double cashopening;

	private double cashSales;

	private double cashSkimmed;

	private Process OSK;

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual TextBox txtCashAvailable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashAvailable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashAvailable = value;
		}
	}

	internal virtual GroupBox grbSkimmedAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grbSkimmedAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grbSkimmedAmount = value;
		}
	}

	internal virtual CheckBox chkprintskimrpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkprintskimrpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkprintskimrpt_CheckedChanged;
			if (_chkprintskimrpt != null)
			{
				_chkprintskimrpt.CheckedChanged -= value2;
			}
			_chkprintskimrpt = value;
			if (_chkprintskimrpt != null)
			{
				_chkprintskimrpt.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual TextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmount = value;
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	public frmSkimCashPopUp()
	{
		base.Load += frmSkimCashPopUp_Load;
		base.KeyDown += frmSkimCashPopUp_KeyDown;
		__ENCAddToList(this);
		mode = "";
		intPKID = 0;
		intShopClosingID = 0;
		IsClosed = false;
		cashReceived = 0.0;
		cashopening = 0.0;
		cashSales = 0.0;
		cashSkimmed = 0.0;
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtCashAvailable = new System.Windows.Forms.TextBox();
		this.grbSkimmedAmount = new System.Windows.Forms.GroupBox();
		this.chkprintskimrpt = new System.Windows.Forms.CheckBox();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.GroupBox2.SuspendLayout();
		this.grbSkimmedAmount.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox2.Controls.Add(this.txtCashAvailable);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(12, 59);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(293, 68);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Cash Available";
		this.txtCashAvailable.Enabled = false;
		this.txtCashAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCashAvailable;
		location = new System.Drawing.Point(22, 19);
		textBox.Location = location;
		this.txtCashAvailable.Name = "txtCashAvailable";
		this.txtCashAvailable.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtCashAvailable;
		size = new System.Drawing.Size(251, 33);
		textBox2.Size = size;
		this.txtCashAvailable.TabIndex = 0;
		this.txtCashAvailable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grbSkimmedAmount.Controls.Add(this.chkprintskimrpt);
		this.grbSkimmedAmount.Controls.Add(this.btnClose);
		this.grbSkimmedAmount.Controls.Add(this.btnOK);
		this.grbSkimmedAmount.Controls.Add(this.txtAmount);
		System.Windows.Forms.GroupBox groupBox3 = this.grbSkimmedAmount;
		location = new System.Drawing.Point(12, 134);
		groupBox3.Location = location;
		this.grbSkimmedAmount.Name = "grbSkimmedAmount";
		System.Windows.Forms.GroupBox groupBox4 = this.grbSkimmedAmount;
		size = new System.Drawing.Size(293, 125);
		groupBox4.Size = size;
		this.grbSkimmedAmount.TabIndex = 4;
		this.grbSkimmedAmount.TabStop = false;
		this.grbSkimmedAmount.Text = "Cash Skimmed";
		this.chkprintskimrpt.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkprintskimrpt.FlatAppearance.BorderSize = 0;
		this.chkprintskimrpt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.CheckBox checkBox = this.chkprintskimrpt;
		location = new System.Drawing.Point(147, 72);
		checkBox.Location = location;
		this.chkprintskimrpt.Name = "chkprintskimrpt";
		System.Windows.Forms.CheckBox checkBox2 = this.chkprintskimrpt;
		size = new System.Drawing.Size(40, 35);
		checkBox2.Size = size;
		this.chkprintskimrpt.TabIndex = 8;
		this.chkprintskimrpt.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnClose;
		location = new System.Drawing.Point(85, 63);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		size = new System.Drawing.Size(51, 50);
		button2.Size = size;
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "Cancel";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnOK;
		location = new System.Drawing.Point(22, 63);
		button3.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button4 = this.btnOK;
		size = new System.Drawing.Size(51, 50);
		button4.Size = size;
		this.btnOK.TabIndex = 1;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtAmount;
		location = new System.Drawing.Point(22, 19);
		textBox3.Location = location;
		this.txtAmount.MaxLength = 12;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox4 = this.txtAmount;
		size = new System.Drawing.Size(251, 33);
		textBox4.Size = size;
		this.txtAmount.TabIndex = 0;
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExitHelp;
		location = new System.Drawing.Point(265, 12);
		button5.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button6 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button6.Size = size;
		this.btnExitHelp.TabIndex = 28;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnOSK;
		location = new System.Drawing.Point(149, 12);
		button7.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button8 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button8.Size = size;
		this.btnOSK.TabIndex = 27;
		this.btnOSK.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(311, 271);
		this.ClientSize = size;
		this.Controls.Add(this.btnExitHelp);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.grbSkimmedAmount);
		this.Controls.Add(this.GroupBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSkimCashPopUp";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Skim Cash";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grbSkimmedAmount.ResumeLayout(false);
		this.grbSkimmedAmount.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmSkimCashPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtAmount.Text = string.Empty;
			txtAmount.Focus();
			SetPosInfo();
			double num = cashopening + cashReceived + cashSales - cashSkimmed;
			txtCashAvailable.Text = Conversions.ToString(NewLateBinding.LateGet(num, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
			if (ModUtlGlobalFunctions.GetFormSecurityControls("frmPOSCashFlow")["chkSystemCash"] == null)
			{
				txtCashAvailable.PasswordChar = '*';
			}
			txtCashAvailable.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAmount.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard_popups.jpg");
			chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSkimCashPopUp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				isPosOpened();
				FillModel("Skimming");
				new POSCashManagmentDAL().ReceiveSkimCash(mobjModel);
				if (chkprintskimrpt.Checked)
				{
					FunAddSkimReportParameters();
				}
				Close();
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

	public bool IsValidate()
	{
		bool result;
		try
		{
			double num = Convert.ToDouble(txtAmount.Text.Trim());
			if (num < 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
				txtAmount.Focus();
				txtAmount.SelectAll();
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
			txtAmount.Focus();
			txtAmount.SelectAll();
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new POSCashManagment();
			POSCashManagment pOSCashManagment = mobjModel;
			pOSCashManagment.CashCounted = 0.0;
			pOSCashManagment.CashSubmitted = 0.0;
			pOSCashManagment.ClosingCash = 0.0;
			pOSCashManagment.IsClosed = false;
			pOSCashManagment.Notes = "";
			string s = Conversions.ToString(cashopening);
			POSCashManagment pOSCashManagment2 = pOSCashManagment;
			double result = pOSCashManagment2.Opening;
			double.TryParse(s, out result);
			pOSCashManagment2.Opening = result;
			pOSCashManagment.PosCashManagementID = 0;
			pOSCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			pOSCashManagment.POSDate = CBOCollectionDAL.GetServerDateTime();
			pOSCashManagment.ShopClosingID = 0;
			pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Skimming", TextCompare: false) == 0)
			{
				pOSCashManagment.Detail = new POSCashManagmentDetail();
				string s2 = txtAmount.Text.Trim();
				POSCashManagmentDetail detail = pOSCashManagment.Detail;
				result = detail.Amount;
				double.TryParse(s2, out result);
				detail.Amount = result;
				pOSCashManagment.Detail.DetailDate = pOSCashManagment.POSDate;
				pOSCashManagment.Detail.Notes = string.Empty;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.ShopClosingID = 0;
				pOSCashManagment.Detail.ShopId = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.Type = POSCashManagmentDetailType.POSCashTypes.Skimmed;
				pOSCashManagment.Detail.ActivityLog = new ActivityLog();
				pOSCashManagment.Detail.ActivityLog.ScreenTitle = Text;
				pOSCashManagment.Detail.ActivityLog.ShopID = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Received", TextCompare: false) == 0)
			{
				pOSCashManagment.Detail = new POSCashManagmentDetail();
				string s3 = Conversions.ToString(0);
				POSCashManagmentDetail detail = pOSCashManagment.Detail;
				result = detail.Amount;
				double.TryParse(s3, out result);
				detail.Amount = result;
				pOSCashManagment.Detail.DetailDate = pOSCashManagment.POSDate;
				pOSCashManagment.Detail.Notes = string.Empty;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.ShopClosingID = 0;
				pOSCashManagment.Detail.ShopId = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.Type = POSCashManagmentDetailType.POSCashTypes.Received;
				pOSCashManagment.Detail.ActivityLog = new ActivityLog();
				pOSCashManagment.Detail.ActivityLog.ScreenTitle = Text;
				pOSCashManagment.Detail.ActivityLog.ShopID = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			pOSCashManagment.UserID = ModUtlVariables.gObjUserInfo.UserID;
			pOSCashManagment.ActivityLog = new ActivityLog();
			pOSCashManagment.ActivityLog.ScreenTitle = Text;
			pOSCashManagment.ActivityLog.ShopID = pOSCashManagment.ShopID;
			pOSCashManagment.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			pOSCashManagment = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FunAddSkimReportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Shop Activiites\\rptSkimCash3Inch.rpt");
			hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@POSCashID", intPKID);
			hashtable.Add("@ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("User", ModUtlVariables.gObjUserInfo.UserName);
			hashtable.Add("SkimCash", txtAmount.Text);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			hashtable.Add("PrintRights", "True");
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetPosInfo()
	{
		try
		{
			cashopening = Conversions.ToDouble(NewLateBinding.LateGet(new POSCashManagmentDAL().GetPOSOpeningCash(ModUtlVariables.gObjUserInfo.POSCode, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
			DataTable pOSReceivedCash = new POSCashManagmentDAL().GetPOSReceivedCash(ModUtlVariables.gObjUserInfo.POSCode, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (pOSReceivedCash == null)
			{
				cashReceived = 0.0;
				intPKID = 0;
				intShopClosingID = 0;
				OpeningDate = CBOCollectionDAL.GetServerDateTime();
				ClosingDate = OpeningDate;
				IsClosed = false;
			}
			else if (pOSReceivedCash.Rows.Count == 0)
			{
				cashReceived = 0.0;
				intPKID = 0;
				intShopClosingID = 0;
				OpeningDate = CBOCollectionDAL.GetServerDateTime();
				ClosingDate = OpeningDate;
				IsClosed = false;
			}
			else
			{
				double.TryParse(pOSReceivedCash.Rows[0][0].ToString(), out cashReceived);
				cashReceived = Conversions.ToDouble(NewLateBinding.LateGet(cashReceived, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
				intPKID = Conversions.ToInteger(pOSReceivedCash.Rows[0][1]);
				intShopClosingID = Conversions.ToInteger(pOSReceivedCash.Rows[0][2]);
				OpeningDate = Conversions.ToDate(pOSReceivedCash.Rows[0][3]);
				ClosingDate = Conversions.ToDate(pOSReceivedCash.Rows[0][4]);
				IsClosed = Conversions.ToBoolean(pOSReceivedCash.Rows[0][5]);
			}
			POSCashManagment pOSCashManagment = new POSCashManagment();
			pOSCashManagment.PosCashManagementID = intPKID;
			pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			pOSCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			if (IsClosed)
			{
				pOSCashManagment.POSDate = ClosingDate;
			}
			else
			{
				pOSCashManagment.POSDate = CBOCollectionDAL.GetServerDateTime();
			}
			pOSCashManagment.OpeningTime = OpeningDate;
			DataTable dataTable = new POSCashManagmentDAL().GenerateXReport(pOSCashManagment);
			if (dataTable.Rows.Count == 0)
			{
				cashSales = 0.0;
			}
			else if (dataTable == null)
			{
				cashSales = 0.0;
			}
			else
			{
				double.TryParse(Conversions.ToString(dataTable.Compute("sum([Cash Received])", "")), out cashSales);
			}
			cashSkimmed = Conversions.ToDouble(NewLateBinding.LateGet(new POSCashManagmentDAL().GetPOSSkimmedCash(ModUtlVariables.gObjUserInfo.POSCode, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void isPosOpened()
	{
		try
		{
			if (!new POSCashManagmentDAL().IsPOSOpened(ModUtlVariables.gObjUserInfo.POSCode, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				FillModel("Received");
				new POSCashManagmentDAL().ReceiveSkimCash(mobjModel);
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

	private void btnExitHelp_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			txtAmount.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkprintskimrpt_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkprintskimrpt.Checked)
			{
				chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
