using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerLoader : Form, IGeneral
{
	private enum EnumGrid
	{
		Customer_Name,
		Customer_Type,
		Gender,
		Credit_Limit,
		Opening_Balance,
		City,
		Area,
		Phone_Residence,
		Phone_Office,
		Cell_Phone,
		Email,
		Occupation,
		AlterNateCardNo,
		CustomerAddress,
		NICNo,
		Customer_Title,
		MobileNetwork,
		CustomerGroupType,
		DateOfBirth,
		Source,
		Comments
	}

	private enum EnumGridUpdate
	{
		Customer_Name,
		Customer_Type,
		Credit_Limit,
		Cell_Phone,
		AlterNateCardNo,
		CustomerAddress,
		NICNo,
		CustomerGroupType,
		ExpiryDate,
		CustomerNo,
		Gender,
		DateOfBirth,
		City,
		Area,
		PhoneResidence,
		PhoneOffice,
		Email,
		Occupation,
		MobileNetwork,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSaveCustomers")]
	private Button _btnSaveCustomers;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnClearGrid")]
	private Button _btnClearGrid;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblUserGuide")]
	private Label _lblUserGuide;

	[AccessedThroughProperty("btnLoadUpdate")]
	private Button _btnLoadUpdate;

	[AccessedThroughProperty("btnUpdateCustomer")]
	private Button _btnUpdateCustomer;

	[AccessedThroughProperty("btnHelpUpdate")]
	private Button _btnHelpUpdate;

	[AccessedThroughProperty("chkEnhancedFun")]
	private CheckBox _chkEnhancedFun;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private ActivityLog log;

	private bool isUniqueMobileNo;

	private global::Utility.Utility.EnumDataMode mode;

	private string MaxisTokenKey;

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnSaveCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveCustomers_Click;
			if (_btnSaveCustomers != null)
			{
				_btnSaveCustomers.Click -= value2;
			}
			_btnSaveCustomers = value;
			if (_btnSaveCustomers != null)
			{
				_btnSaveCustomers.Click += value2;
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

	internal virtual Button btnClearGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearGrid_Click;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click -= value2;
			}
			_btnClearGrid = value;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click += value2;
			}
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual Label lblUserGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserGuide = value;
		}
	}

	internal virtual Button btnLoadUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadUpdate_Click;
			if (_btnLoadUpdate != null)
			{
				_btnLoadUpdate.Click -= value2;
			}
			_btnLoadUpdate = value;
			if (_btnLoadUpdate != null)
			{
				_btnLoadUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdateCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdateCustomer != null)
			{
				_btnUpdateCustomer.Click -= value2;
			}
			_btnUpdateCustomer = value;
			if (_btnUpdateCustomer != null)
			{
				_btnUpdateCustomer.Click += value2;
			}
		}
	}

	internal virtual Button btnHelpUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpUpdate_Click;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click -= value2;
			}
			_btnHelpUpdate = value;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkEnhancedFun
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnhancedFun;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnhancedFun = value;
		}
	}

	public frmCustomerLoader()
	{
		base.FormClosing += frmCustomerLoader_FormClosing;
		base.KeyDown += frmCustomerLoader_KeyDown;
		base.Load += frmCustomerLoader_Load;
		__ENCAddToList(this);
		mobjModel = new Customer();
		log = new ActivityLog();
		isUniqueMobileNo = false;
		MaxisTokenKey = string.Empty;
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkEnhancedFun = new System.Windows.Forms.CheckBox();
		this.btnHelpUpdate = new System.Windows.Forms.Button();
		this.btnLoadUpdate = new System.Windows.Forms.Button();
		this.btnClearGrid = new System.Windows.Forms.Button();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnUpdateCustomer = new System.Windows.Forms.Button();
		this.lblUserGuide = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSaveCustomers = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(-1, 3);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(170, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Tag = "";
		this.lblTitle.Text = "Customer Loader";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.chkEnhancedFun);
		this.Panel1.Controls.Add(this.btnHelpUpdate);
		this.Panel1.Controls.Add(this.btnLoadUpdate);
		this.Panel1.Controls.Add(this.btnClearGrid);
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnLoadFile);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(3, 30);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1013, 39);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.chkEnhancedFun.Checked = true;
		this.chkEnhancedFun.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkEnhancedFun;
		location = new System.Drawing.Point(148, 10);
		checkBox.Location = location;
		this.chkEnhancedFun.Name = "chkEnhancedFun";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnhancedFun;
		size = new System.Drawing.Size(126, 18);
		checkBox2.Size = size;
		this.chkEnhancedFun.TabIndex = 5;
		this.chkEnhancedFun.Text = "Enhanced Loader ";
		this.chkEnhancedFun.UseVisualStyleBackColor = true;
		this.btnHelpUpdate.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelpUpdate;
		location = new System.Drawing.Point(632, 7);
		button.Location = location;
		this.btnHelpUpdate.Name = "btnHelpUpdate";
		System.Windows.Forms.Button button2 = this.btnHelpUpdate;
		size = new System.Drawing.Size(22, 23);
		button2.Size = size;
		this.btnHelpUpdate.TabIndex = 4;
		this.btnHelpUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnLoadUpdate;
		location = new System.Drawing.Point(485, 3);
		button3.Location = location;
		this.btnLoadUpdate.Name = "btnLoadUpdate";
		System.Windows.Forms.Button button4 = this.btnLoadUpdate;
		size = new System.Drawing.Size(144, 31);
		button4.Size = size;
		this.btnLoadUpdate.TabIndex = 3;
		this.btnLoadUpdate.Text = "Load File for Update";
		this.btnLoadUpdate.UseVisualStyleBackColor = true;
		this.btnClearGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnClearGrid;
		location = new System.Drawing.Point(911, 3);
		button5.Location = location;
		this.btnClearGrid.Name = "btnClearGrid";
		System.Windows.Forms.Button button6 = this.btnClearGrid;
		size = new System.Drawing.Size(97, 31);
		button6.Size = size;
		this.btnClearGrid.TabIndex = 2;
		this.btnClearGrid.Text = "Clear Grid";
		this.btnClearGrid.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button7 = this.btnHelp;
		location = new System.Drawing.Point(380, 7);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(22, 23);
		button8.Size = size;
		this.btnHelp.TabIndex = 1;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLoadFile;
		location = new System.Drawing.Point(297, 3);
		button9.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button10 = this.btnLoadFile;
		size = new System.Drawing.Size(82, 31);
		button10.Size = size;
		this.btnLoadFile.TabIndex = 0;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnUpdateCustomer);
		this.Panel3.Controls.Add(this.lblUserGuide);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveCustomers);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(3, 674);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(1013, 66);
		panel4.Size = size;
		this.Panel3.TabIndex = 3;
		this.btnUpdateCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnUpdateCustomer;
		location = new System.Drawing.Point(815, 31);
		button11.Location = location;
		this.btnUpdateCustomer.Name = "btnUpdateCustomer";
		System.Windows.Forms.Button button12 = this.btnUpdateCustomer;
		size = new System.Drawing.Size(140, 25);
		button12.Size = size;
		this.btnUpdateCustomer.TabIndex = 3;
		this.btnUpdateCustomer.Text = "Update Customers >>>";
		this.btnUpdateCustomer.UseVisualStyleBackColor = true;
		this.lblUserGuide.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblUserGuide;
		location = new System.Drawing.Point(3, 4);
		label3.Location = location;
		this.lblUserGuide.Name = "lblUserGuide";
		System.Windows.Forms.Label label4 = this.lblUserGuide;
		size = new System.Drawing.Size(0, 13);
		label4.Size = size;
		this.lblUserGuide.TabIndex = 2;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(956, 3);
		button13.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button14 = this.btnExit;
		size = new System.Drawing.Size(52, 45);
		button14.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSaveCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnSaveCustomers;
		location = new System.Drawing.Point(814, 3);
		button15.Location = location;
		this.btnSaveCustomers.Name = "btnSaveCustomers";
		System.Windows.Forms.Button button16 = this.btnSaveCustomers;
		size = new System.Drawing.Size(140, 25);
		button16.Size = size;
		this.btnSaveCustomers.TabIndex = 0;
		this.btnSaveCustomers.Text = "Save Customers >>>";
		this.btnSaveCustomers.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel5 = this.Panel2;
		location = new System.Drawing.Point(3, 73);
		panel5.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel6 = this.Panel2;
		size = new System.Drawing.Size(1013, 599);
		panel6.Size = size;
		this.Panel2.TabIndex = 2;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 34);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1005, 560);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 23;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1005, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.lblTitle);
		this.KeyPreview = true;
		this.Name = "frmCustomerLoader";
		this.Text = "Customer Loader";
		this.Panel1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdAllRecords.DataSource != null && ((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0 && grdAllRecords.RootTable.Columns.Count > 19) ? 1 : 0) & (grdAllRecords.RootTable.Columns.Contains("source") ? 1u : 0u)) != 0)
			{
				grdAllRecords.RootTable.Columns[19].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					btnSaveCustomers.Enabled = false;
					btnLoadFile.Enabled = false;
					btnUpdateCustomer.Enabled = true;
					btnLoadUpdate.Enabled = true;
				}
				else if (mobjControlList["Save"] == null)
				{
					btnSaveCustomers.Enabled = false;
					btnLoadFile.Enabled = false;
					btnUpdateCustomer.Enabled = true;
					btnLoadUpdate.Enabled = true;
				}
				else
				{
					btnSaveCustomers.Enabled = true;
					btnLoadFile.Enabled = true;
					btnUpdateCustomer.Enabled = false;
					btnLoadUpdate.Enabled = false;
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			if (mobjControlList["Print"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		checked
		{
			try
			{
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					return false;
				}
				try
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdAllRecords.DataSource;
					DataRow[] array = dataTable.Select("[Cell Phone] = '' ");
					if (array.Length != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkEnforceCustMob").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnforceCustMobile"));
						return false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if ((grdAllRecords.RootTable.Columns.Contains("Source") && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "FALSE", TextCompare: false) == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Excel file is not in desired format");
					return false;
				}
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					return false;
				}
				bool flag = true;
				foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
					{
						flag = false;
						break;
					}
				}
				int num = (flag ? 1 : 0);
				int num2 = grdAllRecords.RecordCount - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[0].Text.Trim(), "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
						return false;
					}
					if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(num3).Cells[2].Text.Trim())))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + "[  " + grdAllRecords.GetRow(num3).Cells[2].Text.Trim() + " ]");
						return false;
					}
					num3++;
				}
				return true;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
					{
						flag = false;
						break;
					}
				}
				int num = (flag ? 1 : 0);
				int num2 = grdAllRecords.RecordCount - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					isUniqueMobileNo = new CustomerTypeDAL().isUniqueMobileNo(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value));
					if (!isUniqueMobileNo && !stringBuilder.ToString().Contains(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value)))
					{
						stringBuilder.AppendLine(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value));
					}
					num3++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Following mobile numbers already exist against customers:\r\n\r\n" + stringBuilder.ToString());
					return false;
				}
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			bool flag2 = false;
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, grdAllRecords.RowCount, "Save Customers");
			bool result = default(bool);
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					Application.DoEvents();
					Application.DoEvents();
					frmCustomerInfo frmCustomerInfo2 = new frmCustomerInfo();
					string commandText = "Select cboid from cboTableCollection Where CboTableName Like 'tblDefMamberShipGroups' And Engl_US Like 'General Public'";
					int groupID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					bool flag3 = true;
					foreach (GridEXCell item2 in (IEnumerable)grdAllRecords.GetRow(0).Cells)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item2.Value.ToString(), "", TextCompare: false) != 0)
						{
							flag3 = false;
							break;
						}
					}
					int num6 = (flag3 ? 1 : 0);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						int num7 = grdAllRecords.RecordCount - 1;
						int num8 = num6;
						while (true)
						{
							int num9 = num8;
							int num5 = num7;
							if (num9 > num5)
							{
								break;
							}
							string right = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num8).Cells[9].Value));
							int num10 = num8 + 1;
							int num11 = grdAllRecords.RecordCount - 1;
							int num12 = num10;
							while (true)
							{
								int num13 = num12;
								num5 = num11;
								if (num13 > num5)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num12).Cells[9].Value, right, TextCompare: false) && !stringBuilder.ToString().Contains(Conversions.ToString(grdAllRecords.GetRow(num8).Cells[9].Value)))
								{
									stringBuilder.AppendLine(Conversions.ToString(grdAllRecords.GetRow(num8).Cells[9].Value));
								}
								num12++;
							}
							num8++;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), string.Empty, TextCompare: false) != 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Following mobile numbers exist multiple times against customers:\r\n\r\n" + stringBuilder.ToString());
							sqlTransaction.Rollback();
							result = false;
							return result;
						}
					}
					int num14 = grdAllRecords.RecordCount - 1;
					int num15 = num6;
					while (true)
					{
						int num16 = num15;
						int num5 = num14;
						if (num16 <= num5)
						{
							frmProgressBar_Dynamic2.PB.Value++;
							Application.DoEvents();
							Customer customer = mobjModel;
							commandText = "SELECT ISNULL(MAX(member_no),0) from tblMemberInfo where shop_id  = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
							int num17 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
							customer.MemberNo = num17 + 1;
							commandText = null;
							string text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[0].Value)).Trim();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Customer name missing at row  " + Conversions.ToString(num15 + 1));
								sqlTransaction.Rollback();
								result = false;
								return result;
							}
							if (text.Length > 249)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("Customer Name at row " + Conversions.ToString(num15 + 1) + " exceeds the text limit");
								result = false;
								return result;
							}
							customer.MemberName = funFilterReserveText(text.Replace("'", "''"));
							if (new CustomerTypeDAL().IsAutoActivateType(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[1].Value))))
							{
								customer.status = "Activate";
								customer.CardApproval = true;
							}
							else
							{
								customer.status = "Applied";
							}
							commandText = "Select [Member_type_id] From [tblDefMemberTypes] Where field_name Like 'Ordinary'";
							DataRow dataRow = ReturnDataRow(commandText, sqlTransaction);
							if (dataRow == null)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("member type 'Ordinary' is not defined in the system.\r\nKindly define a new member type named 'Ordinary'");
								sqlTransaction.Rollback();
								break;
							}
							customer.MemberTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[12].Value)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetRow(num15).Cells[12].Value, "", TextCompare: false))
							{
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select member_no from  tblMemberInfo where alternate_card_no ='", grdAllRecords.GetRow(num15).Cells[12].Value), "'"));
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow != null)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Alternate Card# [ ", grdAllRecords.GetRow(num15).Cells[12].Value), " ] is already defined against another customer")));
									sqlTransaction.Rollback();
									break;
								}
							}
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[1].Value)).Trim();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
							{
								commandText = "Select [Member_type_id] From [tblDefMemberTypes] Where field_name Like '" + funFilterReserveText(text) + "'";
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow != null)
								{
									customer.MemberTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
							}
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[17].Value));
							commandText = null;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
							{
								commandText = "Select cboid from cboTableCollection Where CboTableName Like 'tblDefMamberShipGroups' And Engl_US  Like '" + text.Replace("'", "''") + "' ";
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow == null)
								{
									commandText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'tblDefMamberShipGroups'";
									int num18 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
									commandText = "INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, EnteredBy, EnteredDate)  VALUES ( N'" + "tblDefMamberShipGroups".Replace("'", "''") + "', " + Conversions.ToString(num18) + ", N'" + text.Replace("'", "''") + "', " + Conversions.ToString(0) + " , " + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + ", GetDate()) ";
									string commandText2 = commandText;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
									log.TableName = "cboTableCollection";
									log.SQLType = "Insert";
									log.ShopID = -1;
									log.SQL = commandText;
									log.UserID = ModUtlVariables.gObjUserInfo.UserID;
									UtilityDAL.BuildSQLLog(log, sqlTransaction);
									customer.GroupID = num18;
								}
								else
								{
									customer.GroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
							}
							else
							{
								customer.GroupID = groupID;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[2].Value)), "Male", TextCompare: false) == 0)
							{
								customer.Gender = "Male";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[2].Value)), "Female", TextCompare: false) == 0)
							{
								customer.Gender = "Female";
							}
							else
							{
								customer.Gender = "Male";
							}
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[3].Value));
							bool flag4 = false;
							if (Versioned.IsNumeric(text))
							{
								customer.AllowCredit = true;
								customer.CreditLimit = Conversions.ToInteger(text);
								flag4 = true;
							}
							else
							{
								customer.AllowCredit = false;
								customer.CreditLimit = 0;
							}
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[4].Value));
							if (Versioned.IsNumeric(text))
							{
								customer.OpeningBalance = Conversions.ToDouble(text);
							}
							else
							{
								customer.OpeningBalance = 0.0;
							}
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()], "");
							string s = filterDataFromDataTable.Table.Rows[0]["Member Ship Card Expiry"].ToString();
							Customer customer2 = mobjModel;
							DateTime result2 = customer2.ExpiryDate;
							DateTime.TryParse(s, out result2);
							customer2.ExpiryDate = result2;
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[5].Value));
							commandText = null;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.CityArea.CityID = 0;
							}
							else
							{
								commandText = "Select City_id from tblDefCities Where Field_name Like'" + funFilterReserveText(text) + "'";
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow == null)
								{
									customer.CityArea.CityID = 0;
								}
								else
								{
									customer.CityArea.CityID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
							}
							text = null;
							commandText = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[6].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.CityArea.CityAreaID = 0;
							}
							else
							{
								commandText = "Select Top 1 City_area_id from tblDefCityAreas Where Field_name Like '" + funFilterReserveText(text) + "' and city_id = '" + Conversions.ToString(mobjModel.CityArea.CityID) + "'";
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow == null)
								{
									customer.CityArea.CityAreaID = 0;
								}
								else
								{
									customer.CityArea.CityAreaID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
							}
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[7].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.PhoneRes = string.Empty;
							}
							else
							{
								customer.PhoneRes = funFilterReserveText(text);
							}
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[8].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.PhoneOff = string.Empty;
							}
							else
							{
								customer.PhoneOff = funFilterReserveText(text);
							}
							text = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[9].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.PhoneMobile = string.Empty;
							}
							else
							{
								customer.PhoneMobile = funFilterReserveText(text);
							}
							customer.Email = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[10].Value));
							customer.Email = funFilterReserveText(customer.Email);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.Email, "", TextCompare: false) == 0)
							{
								customer.Email = null;
							}
							customer.MemberOccupation = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[11].Value));
							customer.MemberOccupation = funFilterReserveText(customer.MemberOccupation);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.MemberOccupation, "", TextCompare: false) == 0)
							{
								customer.MemberOccupation = null;
							}
							customer.FeeExemption = 0;
							customer.MemberRefNo = 0;
							customer.MemberSecurityCode = frmCustomerInfo2.funNewMemberSecurityCode();
							customer.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							customer.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
							customer.EnteredDate = CBOCollectionDAL.GetServerDateTime();
							customer.AlternateCardNo = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[12].Value));
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && grdAllRecords.RootTable.Columns.Count - 1 == 20) ? true : false)
							{
								customer.Comments = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[20].Value));
							}
							else
							{
								customer.Comments = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[19].Value));
							}
							if (customer.Comments.Length > 249)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("Comments at row " + Conversions.ToString(num15 + 1) + " exceeds the text limit");
								result = false;
								return result;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.AlternateCardNo, "", TextCompare: false) == 0)
							{
								customer.AlternateCardNo = null;
							}
							customer.CustAddress = funFilterReserveText(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[13].Value)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.CustAddress, "", TextCompare: false) == 0)
							{
								customer.CustAddress = null;
							}
							else if (customer.CustAddress.Length > 499)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("Customer Address at row " + Conversions.ToString(num15 + 1) + " exceeds the text limit");
								result = false;
								return result;
							}
							customer.NICNo = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[14].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, string.Empty, TextCompare: false) != 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) == 0)
									{
										result = true;
										return result;
									}
									if (!Regex.IsMatch(customer.NICNo, systemConfigurationValue))
									{
										sqlTransaction.Rollback();
										ModUtlGlobalFunctions.ShowErrorMessage("CNIC number at row " + Conversions.ToString(num15 + 1) + " is not in a proper format");
										result = false;
										return result;
									}
								}
							}
							else
							{
								customer.NICNo = string.Empty;
							}
							if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, "     -       -", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, string.Empty, TextCompare: false) != 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0 && !new CustomerDAL().IsValidNICNo(customer.NICNo, sqlTransaction))
							{
								ModUtlGlobalFunctions.ShowErrorMessage("CNIC number at row " + Conversions.ToString(num15 + 1) + " already exists.");
								sqlTransaction.Rollback();
								result = false;
								return result;
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[18].Value)))
							{
								customer.MemberDOB = DateTime.MinValue;
							}
							else
							{
								customer.MemberDOB = Conversions.ToDate(Interaction.IIf(string.IsNullOrEmpty(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[18].Value)), null, RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[18].Value)));
							}
							customer.CustomerTitle = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[15].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.CustomerTitle, "", TextCompare: false) == 0)
							{
								customer.CustomerTitle = string.Empty;
							}
							else
							{
								customer.CustomerTitle = Strings.Replace(customer.CustomerTitle, "'", "''");
							}
							customer.StartDate = DateTime.Now;
							text = null;
							commandText = null;
							text = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRows()[num15].Cells[16].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
							{
								customer.MobileNetwork = 0;
							}
							else
							{
								commandText = "Select CboID from CboTableCollection where engl_us = '" + text + "'";
								dataRow = ReturnDataRow(commandText, sqlTransaction);
								if (dataRow == null)
								{
									customer.MobileNetwork = 0;
								}
								else
								{
									customer.MobileNetwork = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
							}
							bool flag5 = false;
							try
							{
								flag5 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && grdAllRecords.RootTable.Columns.Count - 2 == 19) ? true : false)
							{
								customer.Source = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[19].Value)).ToUpper(), "FINJA", TextCompare: false) == 0, "Finja", null));
							}
							else
							{
								customer.Source = null;
							}
							if (!flag5)
							{
								if (global::Utility.Utility.blnIsLoyaltyClubOn)
								{
									commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblMemberInfo (Shop_id, member_no, member_ref_no, fee_exemption, member_type_id, [start_date], [expiry_date], member_name, member_occupation, Spouse_name, Spouse_Occupation, house_address, block_address, Street_address, City_id, City_Area_id, Country, email, Phone_Res,Phone_Off, Phone_mobile, [status], mailing_status, group_id, card_duplicate_no, Comments, Member_dob, Member_anni, nic_no, gender, End_date, Member_security_Code, Credit_limit, Allow_Credit, Cust_Address, Member_redemption_shop_id, gl_acc_Member,alternate_card_no,CustomerTitle,Mobile_Network,EnteredBy,EnteredDate) Values (" + Conversions.ToString(mobjModel.Shop.ShopID), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ", "), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "', N'"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') Select Ident_Current('tblMemberInfo')"));
									customer.MemberID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.status, "Activate", TextCompare: false) == 0)
									{
										string nicNo = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(customer.MemberID) + Conversions.ToString(mobjModel.Shop.ShopID)));
										mobjModel.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
										string commandText3 = "Update tblMemberInfo set Card_Pin_Code = '" + mobjModel.CardPinCode + "' where Member_id = " + Conversions.ToString(customer.MemberID) + " AND Shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
									}
								}
								else
								{
									commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblMemberInfo (Shop_id, member_no, member_ref_no, fee_exemption, member_type_id, [start_date], [expiry_date], member_name, member_occupation, Spouse_name, Spouse_Occupation, house_address, block_address, Street_address, City_id, City_Area_id, Country, email, Phone_Res,Phone_Off, Phone_mobile, [status], mailing_status, group_id, card_duplicate_no, Comments, Member_dob, Member_anni, nic_no, gender, End_date, Member_security_Code, Credit_limit, Allow_Credit, Cust_Address, Member_redemption_shop_id, gl_acc_Member,alternate_card_no,CustomerTitle,Mobile_Network,EnteredBy,EnteredDate) Values (" + Conversions.ToString(mobjModel.Shop.ShopID), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ", "), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "', N'"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') Select Ident_Current('tblMemberInfo')"));
									customer.MemberID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.status, "Activate", TextCompare: false) == 0)
									{
										string nicNo2 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(customer.MemberID) + Conversions.ToString(mobjModel.Shop.ShopID)));
										mobjModel.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo2), "f");
										string commandText4 = "Update tblMemberInfo set Card_Pin_Code = '" + mobjModel.CardPinCode + "' where Member_id = " + Conversions.ToString(customer.MemberID) + " AND Shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
									}
								}
							}
							else
							{
								customer.MemberID = new DAL.DALReports().GetMaxID("tblMemberInfo", "member_id", mobjModel.Shop.ShopID, sqlTransaction);
								if (global::Utility.Utility.blnIsLoyaltyClubOn)
								{
									commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblMemberInfo (member_id, Shop_id, member_no, member_ref_no, fee_exemption, member_type_id, [start_date], [expiry_date], member_name, member_occupation, Spouse_name, Spouse_Occupation, house_address, block_address, Street_address, City_id, City_Area_id, Country, email, Phone_Res,Phone_Off, Phone_mobile, [status], mailing_status, group_id, card_duplicate_no, Comments, Member_dob, Member_anni, nic_no, gender, End_date, Member_security_Code, Credit_limit, Allow_Credit, Cust_Address, Member_redemption_shop_id, gl_acc_Member,alternate_card_no,CustomerTitle,Mobile_Network,EnteredBy,EnteredDate,Source) Values (" + Conversions.ToString(customer.MemberID), ", "), Conversions.ToString(mobjModel.Shop.ShopID)), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ","), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "', N'"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), mobjModel.Source), "') "));
									string commandText5 = commandText;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.status, "Activate", TextCompare: false) == 0)
									{
										string nicNo3 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(customer.MemberID) + Conversions.ToString(mobjModel.Shop.ShopID)));
										mobjModel.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo3), "f");
										string commandText6 = "Update tblMemberInfo set Card_Pin_Code = '" + mobjModel.CardPinCode + "', Card_Approval = 1 where Member_id = " + Conversions.ToString(customer.MemberID) + " AND Shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
									}
									string sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo (member_id, shop_id, member_no, member_ref_no, fee_exemption, member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation, house_address, block_address, street_address, city_id, city_area_id, country, email, phone_res,phone_off, phone_mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date, member_security_code, credit_limit, allow_credit, cust_address, member_redemption_shop_id, gl_acc_member,alternate_card_no,customertitle,mobile_network,defaultbranch,candela_client_id,EnteredBy,EnteredDate) values (" + Conversions.ToString(customer.MemberID), ", "), Conversions.ToString(mobjModel.Shop.ShopID)), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ","), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "','"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ",NULL,"), global::Utility.Utility.gintWebStoreID), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
									mobjModel.ActivityLog.SQLType = "INSERT";
									mobjModel.ActivityLog.TableName = "tblMemberInfo";
									mobjModel.ActivityLog.SQL = sQL;
									mobjModel.ActivityLog.ShopID = mobjModel.Shop.ShopID;
									mobjModel.ActivityLog.ShopIDList = mobjModel.Shop.ShopID.ToString();
									UtilityDAL.BuildSQLLogForWebstore(mobjModel.ActivityLog, sqlTransaction);
								}
								else
								{
									commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblMemberInfo (member_id, Shop_id, member_no, member_ref_no, fee_exemption, member_type_id, [start_date], [expiry_date], member_name, member_occupation, Spouse_name, Spouse_Occupation, house_address, block_address, Street_address, City_id, City_Area_id, Country, email, Phone_Res,Phone_Off, Phone_mobile, [status], mailing_status, group_id, card_duplicate_no, Comments, Member_dob, Member_anni, nic_no, gender, End_date, Member_security_Code, Credit_limit, Allow_Credit, Cust_Address, Member_redemption_shop_id, gl_acc_Member,alternate_card_no,CustomerTitle,Mobile_Network,EnteredBy,EnteredDate,Source) Values (" + Conversions.ToString(customer.MemberID), ", "), Conversions.ToString(mobjModel.Shop.ShopID)), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ","), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "', N'"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), mobjModel.Source), "') "));
									string commandText7 = commandText;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.status, "Activate", TextCompare: false) == 0)
									{
										string nicNo4 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(customer.MemberID) + Conversions.ToString(mobjModel.Shop.ShopID)));
										mobjModel.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo4), "f");
										string commandText8 = "Update tblMemberInfo set Card_Pin_Code = '" + mobjModel.CardPinCode + "', Card_Approval = 1 where Member_id = " + Conversions.ToString(customer.MemberID) + " AND Shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
									}
									string sQL2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo (member_id, shop_id, member_no, member_ref_no, fee_exemption, member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation, house_address, block_address, street_address, city_id, city_area_id, country, email, phone_res,phone_off, phone_mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date, member_security_code, credit_limit, allow_credit, cust_address, member_redemption_shop_id, gl_acc_member,alternate_card_no,customertitle,mobile_network,defaultbranch,candela_client_id,EnteredBy,EnteredDate) values (" + Conversions.ToString(customer.MemberID), ", "), Conversions.ToString(mobjModel.Shop.ShopID)), ","), Conversions.ToString(mobjModel.MemberNo)), ", Null , Null, "), Conversions.ToString(mobjModel.MemberTypeID)), ",'"), mobjModel.StartDate.ToString("yyyy-MM-dd")), "','"), mobjModel.ExpiryDate.ToString("yyyy-MM-dd")), "' , N'"), mobjModel.MemberName), "', N'"), mobjModel.MemberOccupation), "', Null, Null , N'"), mobjModel.HouseAddress), "', NULL, Null,"), Interaction.IIf(mobjModel.CityArea.CityID == 0, "NULL", mobjModel.CityArea.CityID)), ","), Interaction.IIf(mobjModel.CityArea.CityAreaID == 0, "NULL", mobjModel.CityArea.CityAreaID)), ", 'Pakistan' , N'"), mobjModel.Email), "', '"), mobjModel.PhoneRes), "', '"), mobjModel.PhoneOff), "','"), mobjModel.PhoneMobile), "', '"), mobjModel.status), "',1,"), mobjModel.GroupID), ",1 , N'"), mobjModel.Comments), "',"), Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ",Null, N'"), mobjModel.NICNo), "', N'"), mobjModel.Gender), "',Null,'"), mobjModel.MemberSecurityCode), "','"), mobjModel.CreditLimit), "','"), mobjModel.AllowCredit), "', N'"), mobjModel.CustAddress), "',NULL,Null,'"), mobjModel.AlternateCardNo), "', N'"), mobjModel.CustomerTitle), "',"), mobjModel.MobileNetwork), ",NULL,"), global::Utility.Utility.gintWebStoreID), ","), mobjModel.EnteredBy), ",'"), Strings.Format(mobjModel.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
									mobjModel.ActivityLog.SQLType = "INSERT";
									mobjModel.ActivityLog.TableName = "tblMemberInfo";
									mobjModel.ActivityLog.SQL = sQL2;
									mobjModel.ActivityLog.ShopID = mobjModel.Shop.ShopID;
									mobjModel.ActivityLog.ShopIDList = mobjModel.Shop.ShopID.ToString();
									UtilityDAL.BuildSQLLogForWebstore(mobjModel.ActivityLog, sqlTransaction);
								}
							}
							log.TableName = "tblMemberInfo";
							log.SQLType = "Insert";
							log.ShopID = mobjModel.Shop.ShopID;
							log.SQL = commandText;
							log.UserID = ModUtlVariables.gObjUserInfo.UserID;
							log.Source = "Customer Loader";
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							if ((customer.OpeningBalance != 0.0) | flag4)
							{
								DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
								if (!flag5)
								{
									string[] array = new string[11]
									{
										"INSERT INTO tblMemberClosing (member_id,shop_id,closing_date,closing_balance,comments,transcation_time) Values (",
										Conversions.ToString(customer.MemberID),
										",",
										Conversions.ToString(customer.Shop.ShopID),
										",'",
										null,
										null,
										null,
										null,
										null,
										null
									};
									string[] array2 = array;
									DateTime now = DateAndTime.Now;
									TimeSpan value = new TimeSpan(1, 0, 0, 0);
									array2[5] = Strings.Format(now.Subtract(value), "yyyy-MM-dd");
									array[6] = "',";
									array[7] = Conversions.ToString(Conversion.Val(customer.OpeningBalance));
									array[8] = ",N'','";
									array[9] = Strings.Format(serverDateTime, "hh:mm:ss tt");
									array[10] = "') select Ident_Current('tblMemberClosing')";
									commandText = string.Concat(array);
									int num19 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
								}
								else
								{
									int maxID = new DAL.DALReports().GetMaxID("tblMemberClosing", "member_closing_id", customer.Shop.ShopID, sqlTransaction);
									string[] array = new string[13]
									{
										"INSERT INTO tblMemberClosing (member_closing_id, member_id,shop_id,closing_date,closing_balance,comments,transcation_time) Values (",
										Conversions.ToString(maxID),
										",",
										Conversions.ToString(customer.MemberID),
										",",
										Conversions.ToString(customer.Shop.ShopID),
										",'",
										null,
										null,
										null,
										null,
										null,
										null
									};
									string[] array3 = array;
									DateTime now = DateAndTime.Now;
									TimeSpan value = new TimeSpan(1, 0, 0, 0);
									array3[7] = Strings.Format(now.Subtract(value), "yyyy-MM-dd");
									array[8] = "',";
									array[9] = Conversions.ToString(Conversion.Val(customer.OpeningBalance));
									array[10] = ",N'','";
									array[11] = Strings.Format(serverDateTime, "hh:mm:ss tt");
									array[12] = "') ";
									commandText = string.Concat(array);
									string commandText9 = commandText;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
								}
								log.TableName = "tblMemberClosing";
								log.SQLType = "Insert";
								log.ShopID = mobjModel.Shop.ShopID;
								log.SQL = commandText;
								log.UserID = ModUtlVariables.gObjUserInfo.UserID;
								log.Source = "Customer Loader";
								UtilityDAL.BuildSQLLog(log, sqlTransaction);
							}
							commandText = null;
							customer = null;
							num15++;
							continue;
						}
						frmCustomerInfo2.Dispose();
						sqlTransaction.Commit();
						ModUtlGlobalFunctions.AddCityListToHashTable();
						ModUtlGlobalFunctions.AddAreaListToHashTable();
						ModUtlGlobalFunctions.AddCustomersListToHashTable();
						ModUtlGlobalFunctions.AddCustomerTypeListToHashTable();
						frmProgressBar_Dynamic2.Close();
						result = true;
						return result;
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				frmProgressBar_Dynamic2.Close();
				sqlTransaction.Rollback();
				throw ex4;
			}
			finally
			{
				frmProgressBar_Dynamic2.Close();
			}
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
					{
						flag = false;
						break;
					}
				}
				int num = (flag ? 1 : 0);
				int num2 = grdAllRecords.RecordCount - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					object obj = "select phone_Mobile ";
					obj = RuntimeHelpers.GetObjectValue(obj);
					obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, " from tblmemberinfo INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id ");
					obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "Where phone_Mobile='"), grdAllRecords.GetRow(num3).Cells[3].Value), "' and not (RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) = '"), Strings.Left(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value), 3)), "'");
					obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "and RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6) = '"), Strings.Mid(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value), grdAllRecords.GetRow(num3).Cells[9].Value.ToString().IndexOf("-") + 2, 6)), "')");
					using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null))
					{
						if (sqlDataReader.HasRows && !stringBuilder.ToString().Contains(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[3].Value)))
						{
							stringBuilder.AppendLine(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[3].Value));
						}
					}
					num3++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Following mobile numbers already exist against customers:\r\n\r\n" + stringBuilder.ToString());
					return false;
				}
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			bool flag2 = false;
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, grdAllRecords.RowCount, "Update Customers");
			bool result = default(bool);
			try
			{
				if (IsValidateforUpdate(global::Utility.Utility.EnumDataMode.New))
				{
					Application.DoEvents();
					Application.DoEvents();
					bool flag3 = true;
					foreach (GridEXCell item2 in (IEnumerable)grdAllRecords.GetRow(0).Cells)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item2.Value.ToString(), "", TextCompare: false) != 0)
						{
							flag3 = false;
							break;
						}
					}
					int num6 = (flag3 ? 1 : 0);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						int num7 = grdAllRecords.RecordCount - 1;
						int num8 = num6;
						while (true)
						{
							int num9 = num8;
							int num5 = num7;
							if (num9 > num5)
							{
								break;
							}
							string right = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num8).Cells[3].Value));
							int num10 = num8 + 1;
							int num11 = grdAllRecords.RecordCount - 1;
							int num12 = num10;
							while (true)
							{
								int num13 = num12;
								num5 = num11;
								if (num13 > num5)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num12).Cells[3].Value, right, TextCompare: false) && !stringBuilder.ToString().Contains(Conversions.ToString(grdAllRecords.GetRow(num8).Cells[3].Value)))
								{
									stringBuilder.AppendLine(Conversions.ToString(grdAllRecords.GetRow(num8).Cells[3].Value));
								}
								num12++;
							}
							num8++;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), string.Empty, TextCompare: false) != 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Following mobile numbers exist multiple times against customers:\r\n\r\n" + stringBuilder.ToString());
							sqlTransaction.Rollback();
							result = false;
							return result;
						}
					}
					int num14 = grdAllRecords.RecordCount - 1;
					int num15 = num6;
					while (true)
					{
						int num16 = num15;
						int num5 = num14;
						if (num16 <= num5)
						{
							frmProgressBar_Dynamic2.PB.Value++;
							Application.DoEvents();
							string text = "set start_date= start_date ";
							Customer customer = mobjModel;
							string text2 = Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value);
							string text3 = null;
							string text4 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[0].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Customer name missing at row  " + Conversions.ToString(num15 + 1));
								sqlTransaction.Rollback();
								result = false;
								return result;
							}
							if (text4.Length > 249)
							{
								ModUtlGlobalFunctions.ShowErrorMessage("Customer Name at row " + Conversions.ToString(num15 + 1) + " exceeds the text limit");
								result = false;
								return result;
							}
							text = text + ", member_name = N'" + funFilterReserveText(text4.Replace("'", "''")) + "'";
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[1].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select [Member_type_id] From [tblDefMemberTypes] Where field_name = '", grdAllRecords.GetRow(num15).Cells[1].Value), "'"));
								DataRow dataRow = ReturnDataRow(text3, sqlTransaction);
								if (dataRow == null)
								{
									break;
								}
								text = text + ", member_type_id = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0])));
							}
							text4 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[7].Value));
							text3 = null;
							long RecrodAffected;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text3 = "Select cboid from cboTableCollection Where CboTableName Like 'tblDefMamberShipGroups' And Engl_US  Like '" + text4.Replace("'", "''") + "' ";
								DataRow dataRow = ReturnDataRow(text3, sqlTransaction);
								if (dataRow == null)
								{
									text3 = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'tblDefMamberShipGroups'";
									int num17 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
									text3 = "INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, EnteredBy, EnteredDate)  VALUES ( N'" + "tblDefMamberShipGroups".Replace("'", "''") + "', " + Conversions.ToString(num17) + ", N'" + text4.Replace("'", "''") + "', " + Conversions.ToString(0) + " , " + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + ", GetDate()) ";
									string commandText = text3;
									RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
									log.TableName = "cboTableCollection";
									log.SQLType = "Insert";
									log.ShopID = -1;
									log.SQL = text3;
									log.UserID = ModUtlVariables.gObjUserInfo.UserID;
									UtilityDAL.BuildSQLLog(log, sqlTransaction);
									customer.GroupID = num17;
								}
								else
								{
									customer.GroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
								text = text + ", group_id = " + Conversions.ToString(customer.GroupID);
							}
							text4 = null;
							text4 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[2].Value));
							if ((Versioned.IsNumeric(text4) && Conversion.Val(text4 + "") > 0.0) ? true : false)
							{
								text = text + ", credit_limit = " + text4;
							}
							text4 = null;
							text4 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[8].Value));
							if (Information.IsDate(text4))
							{
								text = text + ", expiry_date = '" + text4.ToString() + "'";
							}
							text4 = null;
							text3 = null;
							text4 = null;
							text4 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[3].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								text = text + ", phone_mobile = '" + text4.ToString() + "'";
							}
							customer.AlternateCardNo = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[4].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.AlternateCardNo, "", TextCompare: false) != 0)
							{
								text = text + ", alternate_card_no = '" + customer.AlternateCardNo.ToString() + "'";
							}
							customer.CustAddress = funFilterReserveText(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[5].Value)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.CustAddress, "", TextCompare: false) != 0)
							{
								text = text + ", cust_address = N'" + customer.CustAddress + "'";
							}
							customer.Comments = funFilterReserveText(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[19].Value)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.Comments, "", TextCompare: false) != 0)
							{
								text = text + ", comments = N'" + customer.Comments + "'";
							}
							customer.Gender = funFilterReserveText(Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[10].Value)));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.Gender, "", TextCompare: false) != 0)
							{
								if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.Gender.ToLower(), "male", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.Gender.ToLower(), "female", TextCompare: false) == 0)))
								{
									ModUtlGlobalFunctions.ShowErrorMessage("Gender must be Male or Female");
									result = false;
									return result;
								}
								text = text + ", gender = N'" + customer.Gender.Substring(0, 1).ToUpper() + customer.Gender.Substring(1, customer.Gender.Length - 1).ToLower() + "'";
							}
							customer.NICNo = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[6].Value));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, string.Empty, TextCompare: false) != 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) == 0)
									{
										result = true;
										return result;
									}
									if (!Regex.IsMatch(customer.NICNo, systemConfigurationValue))
									{
										sqlTransaction.Rollback();
										ModUtlGlobalFunctions.ShowErrorMessage("CNIC number at row " + Conversions.ToString(num15 + 1) + " is not in a proper format");
										result = false;
										return result;
									}
								}
							}
							else
							{
								customer.NICNo = string.Empty;
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, "     -       -", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customer.NICNo, string.Empty, TextCompare: false) != 0))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0 && !new CustomerDAL().IsValidNICNo(customer.NICNo, sqlTransaction))
								{
									ModUtlGlobalFunctions.ShowErrorMessage("CNIC number at row " + Conversions.ToString(num15 + 1) + " already exists.");
									sqlTransaction.Rollback();
									result = false;
									return result;
								}
								text = text + ", nic_no = N'" + customer.NICNo + "'";
							}
							customer.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							customer.EditedDate = CBOCollectionDAL.GetServerDateTime();
							int num18 = 0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text3 = "select * from tblDefCities Where field_name = '" + grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim().Replace("'", "''") + "'";
								DataRow dataRow = ReturnDataRow(text3, sqlTransaction);
								if (dataRow == null)
								{
									text3 = "INSERT INTO TblDefCities ( field_name, field_code, city_preference, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES ( N'" + grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim().Replace("'", "''")
										.Substring(0, 3) + "', 0 , 0 , N'', '','" + Conversions.ToString(mobjModel.EditedBy) + "',GetDate())  Select Ident_Current('TblDefCities')";
									num18 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null)));
									text3 = "INSERT INTO TblDefCities ( city_id, field_name, field_code, city_preference, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(num18) + ", N'" + grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num15).Cells[12].Value.ToString().Trim().Replace("'", "''")
										.Substring(0, 3) + "', 0,0, N'', '','" + Conversions.ToString(mobjModel.EditedBy) + "',GetDate()) ";
									log.SQLType = "INSERT";
									log.TableName = "TblDefCities";
									log.SQL = text3;
									log.ShopID = -1;
									UtilityDAL.BuildSQLLog(log, sqlTransaction);
								}
								else
								{
									num18 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
								text = text + ", city_ID = " + Conversions.ToString(num18);
							}
							int num19 = 0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text3 = "select * from tblDefCityAreas Where field_name = '" + grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim().Replace("'", "''") + "' and city_id= " + Conversions.ToString(num18) + "";
								DataRow dataRow = ReturnDataRow(text3, sqlTransaction);
								if (dataRow == null)
								{
									text3 = "INSERT INTO TblDefCityAreas ( city_id, field_name, field_code, sort_order, comments, readonly,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(num18) + ", N'" + grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim().Substring(0, 3) + "', 0, N'', 0,'" + Conversions.ToString(mobjModel.EditedBy) + "' ,GetDate())  Select Ident_Current('TblDefCityAreas')";
									num19 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null)));
									text3 = "INSERT INTO TblDefCityAreas (City_Area_ID,city_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(num19) + ", " + Conversions.ToString(num18) + ", N'" + grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num15).Cells[13].Value.ToString().Trim().Substring(0, 3)
										.Replace("'", "''") + "', 0, N'', 0,'" + Conversions.ToString(mobjModel.EditedBy) + "',GetDate()) ";
									log.SQLType = "INSERT";
									log.TableName = "TblDefCityAreas";
									log.SQL = text3;
									log.ShopID = -1;
									UtilityDAL.BuildSQLLog(log, sqlTransaction);
								}
								else
								{
									num19 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
								text = text + ", City_Area_ID = " + Conversions.ToString(num19);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[14].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text = text + ", phone_Res = '" + grdAllRecords.GetRow(num15).Cells[14].Value.ToString().Trim() + "'";
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[15].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text = text + ", phone_Off = '" + grdAllRecords.GetRow(num15).Cells[15].Value.ToString().Trim() + "'";
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[16].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text = text + ", email = N'" + grdAllRecords.GetRow(num15).Cells[16].Value.ToString().Trim() + "'";
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[17].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text = text + ", member_occupation = N'" + grdAllRecords.GetRow(num15).Cells[17].Value.ToString().Trim() + "'";
							}
							int num20 = 0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num15).Cells[18].Value.ToString().Trim(), "", TextCompare: false) != 0)
							{
								text3 = "select CboID from cboTableCollection Where CboTableName ='cboMobileNetworks' and ENGL_US = '" + grdAllRecords.GetRow(num15).Cells[18].Value.ToString().Trim() + "'";
								DataRow dataRow = ReturnDataRow(text3, sqlTransaction);
								if (dataRow != null)
								{
									num20 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
								}
								text = text + ", Mobile_Network = " + Conversions.ToString(num20);
							}
							if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[11].Value)))
							{
								customer.MemberDOB = DateTime.MinValue;
							}
							else
							{
								customer.MemberDOB = Conversions.ToDate(Interaction.IIf(string.IsNullOrEmpty(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[11].Value)), null, RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[11].Value)));
							}
							customer.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							customer.EditedDate = CBOCollectionDAL.GetServerDateTime();
							text = text + ",EditedBy='" + Conversions.ToString(mobjModel.EditedBy) + "' ,EditedDate='" + Conversions.ToString(mobjModel.EditedDate) + "'";
							object objectValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[11].Value);
							if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(objectValue, "", TextCompare: false)) ? true : false)
							{
								text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",member_dob=", Interaction.IIf(DateTime.Compare(mobjModel.MemberDOB, Conversions.ToDate("#12:00:00 AM#")) == 0, "Null", "'" + Conversions.ToString(mobjModel.MemberDOB) + "'")), ""));
							}
							text3 = "update tblmemberinfo ";
							text3 += text;
							text3 += " from tblmemberinfo INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id ";
							text3 = text3 + "Where RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) = '" + Strings.Left(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value), 3) + "'";
							text3 = text3 + "and RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6) = '" + Strings.Mid(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value), grdAllRecords.GetRow(num15).Cells[9].Value.ToString().IndexOf("-") + 2, 6) + "'";
							text3 = text3 + "and RIGHT('00' + CONVERT(varchar(2),  dbo.tblMemberInfo.card_duplicate_no), 2) = '" + Strings.Right(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value), 2) + "'";
							string commandText2 = text3;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								mobjModel.MemberName = Conversions.ToString(Interaction.IIf(string.IsNullOrEmpty(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[0].Value)), null, RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[0].Value)));
								mobjModel.PhoneMobile = Conversions.ToString(Interaction.IIf(string.IsNullOrEmpty(grdAllRecords.GetRow(num15).Cells[3].Value.ToString()), "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num15).Cells[3].Value)));
								if (string.IsNullOrEmpty(mobjModel.AlternateCardNo))
								{
									object right2 = Strings.Left(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value), 3);
									object instance = Strings.Mid(Conversions.ToString(grdAllRecords.GetRow(num15).Cells[9].Value), grdAllRecords.GetRow(num15).Cells[9].Value.ToString().IndexOf("-") + 2, 6);
									string right3 = Conversions.ToString(NewLateBinding.LateGet(instance, null, "TrimStart", new object[1] { '0' }, null, null, null));
									string empty = string.Empty;
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" DECLARE @shopid INT SET @shopid = (SELECT shop_id FROM tblDefShops WHERE  RIGHT('000' + ShopMembershipCode, 3) ='", right2), "') "), " select isnull(alternate_card_no,'') from tblMemberInfo where shop_id = @shopid and member_id  ='"), right3), "'"));
									mobjModel.AlternateCardNo = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
								}
								if (!string.IsNullOrEmpty(mobjModel.AlternateCardNo))
								{
									UpdateCustomerMaxis();
								}
							}
							log.TableName = "tblMemberInfo";
							log.SQLType = "Update";
							log.ShopID = -1;
							log.SQL = text3;
							log.UserID = ModUtlVariables.gObjUserInfo.UserID;
							log.Source = "Customer Loader";
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							text3 = null;
							customer = null;
							num15++;
							continue;
						}
						sqlTransaction.Commit();
						ModUtlGlobalFunctions.AddCityListToHashTable();
						ModUtlGlobalFunctions.AddAreaListToHashTable();
						ModUtlGlobalFunctions.AddCustomersListToHashTable();
						ModUtlGlobalFunctions.AddCustomerTypeListToHashTable();
						frmProgressBar_Dynamic2.Close();
						result = true;
						return result;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("Some member types are not defined in the system. \r\nKindly define them first to update the records.");
					sqlTransaction.Rollback();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				frmProgressBar_Dynamic2.Close();
				sqlTransaction.Rollback();
				throw ex2;
			}
			finally
			{
				frmProgressBar_Dynamic2.Close();
			}
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			ModUtlGlobalFunctions.ShowProgressBar("Loading Customers......", this);
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
			{
				return;
			}
			empty2 = OpenFileDialog1.FileName;
			empty = ((!File.Exists(empty2 + ".xlsx")) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\""));
			oleDbConnection = new OleDbConnection(empty);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
			string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
			DataTable dataTable = new DataTable("Customer");
			oleDbDataAdapter.Fill(dataTable);
			if (chkEnhancedFun.Checked)
			{
				if (mode == global::Utility.Utility.EnumDataMode.Edit)
				{
					if (dataTable.Columns.Count < 4)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 4 mandatory columns:\r\n\r\n - Customer Name \r\n - Customer Type\r\n - Customer Group\r\n - Customer No.");
						return;
					}
					CustomerLoaderMapper customerLoaderMapper = new CustomerLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(customerLoaderMapper, customerLoaderMapper.Name);
					customerLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					customerLoaderMapper.IsUpdateMode = true;
					customerLoaderMapper.dtCustomer = dataTable;
					customerLoaderMapper.ShowDialog();
					DataTable dtCustomerToReturn = customerLoaderMapper.dtCustomerToReturn;
					grdAllRecords.DataSource = dtCustomerToReturn;
				}
				else
				{
					if (dataTable.Columns.Count < 3)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Customer Name \r\n - Customer Type\r\n - Customer Group Type");
						return;
					}
					CustomerLoaderMapper customerLoaderMapper2 = new CustomerLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(customerLoaderMapper2, customerLoaderMapper2.Name);
					customerLoaderMapper2.StartPosition = FormStartPosition.CenterScreen;
					customerLoaderMapper2.IsUpdateMode = false;
					customerLoaderMapper2.dtCustomer = dataTable;
					customerLoaderMapper2.ShowDialog();
					DataTable dtCustomerToReturn2 = customerLoaderMapper2.dtCustomerToReturn;
					grdAllRecords.DataSource = dtCustomerToReturn2;
				}
			}
			else
			{
				grdAllRecords.DataSource = dataTable;
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? true : false, "FinjaIntegrationON", "")));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	public bool funIsSpecialcharacter(string strProduct)
	{
		try
		{
			int num = Strings.Len(strProduct);
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					string left = Strings.Mid(strProduct, num2, 1);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "!", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "@", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "#", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "$", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "+", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "-", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "%", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "^", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "&", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "(", TextCompare: false) == 0))
					{
						return true;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ";", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ",", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "`", TextCompare: false) == 0))
					{
						return true;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "{", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "}", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ")", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "_", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "=", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "[", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "~", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "]", TextCompare: false) == 0))
					{
						return true;
					}
					num2 = checked(num2 + 1);
					continue;
				}
				break;
			}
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

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void GetTextFileData()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading Customers......", this);
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet == null)
			{
				return;
			}
			if (chkEnhancedFun.Checked)
			{
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				if (dataTable.Columns.Count < 3)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Customer Name \r\n - Customer Type\r\n - Customer Group Type");
					return;
				}
				CustomerLoaderMapper customerLoaderMapper = new CustomerLoaderMapper();
				ModUtlGlobalFunctions.ApplyStyleSheet(customerLoaderMapper, customerLoaderMapper.Name);
				customerLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
				customerLoaderMapper.dtCustomer = dataTable;
				customerLoaderMapper.ShowDialog();
				DataTable dtCustomerToReturn = customerLoaderMapper.dtCustomerToReturn;
				grdAllRecords.DataSource = dtCustomerToReturn;
			}
			else
			{
				grdAllRecords.DataSource = dataSet.Tables["MyDataTable"];
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? true : false, "FinjaIntegrationON", "")));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			mode = global::Utility.Utility.EnumDataMode.New;
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|CSV Files|*.csv|Text Files|*.txt";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else if (OpenFileDialog1.FileName.Contains(".csv"))
				{
					LoadIntoGridFromCSV();
				}
				else
				{
					proReadExcelFile();
				}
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerLoaderHelpGeneral"));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			stringBuilder.AppendLine(" 20. Source  21 Comments");
		}
		else
		{
			stringBuilder.AppendLine(" 20. Comments");
		}
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSaveCustomers_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Load a valid excel file first");
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes && Save())
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerLoaderSaveInfo"));
				grdAllRecords.DataSource = null;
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

	private void frmCustomerLoader_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCustomerLoader_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnExit.Enabled)
				{
					btnSaveCustomers_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Loader");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerLoader_Load(object sender, EventArgs e)
	{
		try
		{
			chkEnhancedFun.Checked = false;
			lblUserGuide.Font = new Font(lblUserGuide.Font, FontStyle.Bold);
			lblUserGuide.ForeColor = Color.Red;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				return;
			}
			if (global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey") != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey"), "", TextCompare: false) != 0)
				{
					MaxisTokenKey = global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey");
				}
				else
				{
					MaxisTokenKey = "h3047g8zkaif7c0ow58apen90eo2d144";
				}
			}
			else
			{
				MaxisTokenKey = "h3047g8zkaif7c0ow58apen90eo2d144";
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

	private void btnClearGrid_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "", 1, -1, CompareMethod.Text);
	}

	private void btnLoadUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			mode = global::Utility.Utility.EnumDataMode.Edit;
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|CSV Files|*.csv|Text Files|*.txt";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else if (OpenFileDialog1.FileName.Contains(".csv"))
				{
					LoadIntoGridFromCSV();
				}
				else
				{
					proReadExcelFile();
				}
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Load a valid excel file first");
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes && Update1())
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerLoaderSaveInfo"));
				grdAllRecords.DataSource = null;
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

	private bool IsValidateforUpdate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		checked
		{
			try
			{
				if (grdAllRecords.RootTable.Columns.Count != 20)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Excel file is not in desired format");
					return false;
				}
				if (!grdAllRecords.RootTable.Columns[9].Caption.Contains("Customer No"))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Customer no/Alternate card number doesn't exists in grid, which is mandatory for update");
					return false;
				}
				try
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdAllRecords.DataSource;
					DataRow[] array = dataTable.Select("[Cell Phone] = '' ");
					if (array.Length != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkEnforceCustMob").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnforceCustMobile"));
						return false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					return false;
				}
				bool flag = true;
				foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
					{
						flag = false;
						break;
					}
				}
				int num = (flag ? 1 : 0);
				int num2 = grdAllRecords.RecordCount - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[9].Text.Trim(), "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Customer no. is missing against some customers which is mandatory to update the records.");
						return false;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num3).Cells[4].Value)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[4].Value.ToString(), "", TextCompare: false) != 0)
					{
						object obj = "";
						obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select member_no from  tblMemberInfo where alternate_card_no ='", grdAllRecords.GetRow(num3).Cells[4].Value), "' and RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6) <> "), Strings.Mid(Conversions.ToString(grdAllRecords.GetRow(num3).Cells[9].Value), grdAllRecords.GetRow(num3).Cells[9].Value.ToString().IndexOf("-") + 2, 6)), "");
						using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
						if (sqlDataReader.HasRows)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Alternate Card# [ ", grdAllRecords.GetRow(num3).Cells[4].Value), " ] is already defined against another customer")));
							return false;
						}
					}
					num3++;
				}
				return true;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private void btnHelpUpdate_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for Customer loader file for update:  \r\n  \r\n 1. Customer Name  2. Customer Type 3. Credit Limit  4. Mobile No.  5. Alternate Card No.  6. Address   7. CNIC # (With Dashes)   8. Customer Group   9. Expiry Date  10. Customer No.    11. Gender  12. Date Of Birth (YYYY-MM-DD)   13. City   14. Area   15. Phone Residence   16. Phone Office   17. Email   18. Occupation     19. Mobile Network       20. Comments       ");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	public void UpdateCustomerMaxis()
	{
		try
		{
			MaxisCustomerUpdate maxisCustomerUpdate = new MaxisCustomerUpdate();
			maxisCustomerUpdate.firstname = mobjModel.MemberName;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt"), "1/1/0001 12:00:00 AM", TextCompare: false) == 0)
			{
				maxisCustomerUpdate.dob = DateTime.Now.ToString("M/d/yyyy h:mm:ss tt");
			}
			else
			{
				maxisCustomerUpdate.dob = mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.Gender, "Female", TextCompare: false) == 0)
			{
				maxisCustomerUpdate.gender = 2;
			}
			else
			{
				maxisCustomerUpdate.gender = 1;
			}
			maxisCustomerUpdate.created_at = mobjModel.EditedDate.ToString("M/d/yyyy h:mm:ss tt");
			MaxisCustomAttribute maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "customer_mobile_no";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.PhoneMobile, "", TextCompare: false) == 0)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = mobjModel.PhoneMobile;
			}
			List<MaxisCustomAttribute> list = new List<MaxisCustomAttribute>();
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_country_id";
			if (mobjModel.CityArea.CityID < 1)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = Conversions.ToString(mobjModel.CityArea.CityID);
			}
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_group_id";
			maxisCustomAttribute.value = Conversions.ToString(mobjModel.MemberTypeID);
			list.Add(maxisCustomAttribute);
			maxisCustomerUpdate.custom_attributes = list;
			MaxisRootUpdate maxisRootUpdate = new MaxisRootUpdate();
			maxisRootUpdate.customer = maxisCustomerUpdate;
			string content = JsonConvert.SerializeObject(maxisRootUpdate);
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("MaxisBaseURL");
			string requestUri = systemConfigurationValue + "customers/" + mobjModel.AlternateCardNo;
			Thread thread = new Thread([SpecialName] () =>
			{
				try
				{
					using HttpClient httpClient = new HttpClient();
					httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", MaxisTokenKey);
					HttpContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
					object obj = httpClient.PutAsync(requestUri, content2).Result;
					object obj2 = obj.ToString();
					string empty = string.Empty;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(obj, null, "StatusCode", new object[0], null, null, null), (HttpStatusCode)308, TextCompare: false))
					{
						object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Headers", new object[0], null, null, null), null, "Location", new object[0], null, null, null));
						empty = objectValue.ToString();
						content2 = new StringContent(content, Encoding.UTF8, "application/json");
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(objectValue),
							content2
						};
						bool[] array2 = new bool[2] { true, true };
						object instance = NewLateBinding.LateGet(httpClient, null, "PutAsync", array, null, null, array2);
						if (array2[0])
						{
							objectValue = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array2[1])
						{
							content2 = (HttpContent)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(HttpContent));
						}
						obj = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "Result", new object[0], null, null, null));
					}
					object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					throw ex4;
				}
			});
			thread.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ReadCSV(string filePath, ref DataTable dataTable)
	{
		checked
		{
			using TextFieldParser textFieldParser = new TextFieldParser(filePath);
			ModUtlGlobalFunctions.ShowProgressBar("Loading Customers......", this);
			textFieldParser.TextFieldType = FieldType.Delimited;
			textFieldParser.SetDelimiters(",");
			string[] array = textFieldParser.ReadFields();
			string[] array2 = array;
			foreach (string text in array2)
			{
				dataTable.Columns.Add(text.Trim());
			}
			while (!textFieldParser.EndOfData)
			{
				string[] array3 = textFieldParser.ReadFields();
				DataRow dataRow = dataTable.NewRow();
				int num = array3.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataRow[num2] = array3[num2].Trim();
					num2++;
				}
				dataTable.Rows.Add(dataRow);
			}
		}
	}

	private void LoadIntoGridFromCSV()
	{
		try
		{
			DataTable dataTable = new DataTable();
			ReadCSV(OpenFileDialog1.FileName, ref dataTable);
			if (chkEnhancedFun.Checked)
			{
				if (mode == global::Utility.Utility.EnumDataMode.Edit)
				{
					if (dataTable.Columns.Count < 4)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 4 mandatory columns:\r\n\r\n - Customer Name \r\n - Customer Type\r\n - Customer Group\r\n - Customer No.");
						return;
					}
					CustomerLoaderMapper customerLoaderMapper = new CustomerLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(customerLoaderMapper, customerLoaderMapper.Name);
					customerLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					customerLoaderMapper.IsUpdateMode = true;
					customerLoaderMapper.dtCustomer = dataTable;
					customerLoaderMapper.ShowDialog();
					DataTable dtCustomerToReturn = customerLoaderMapper.dtCustomerToReturn;
					grdAllRecords.DataSource = dtCustomerToReturn;
				}
				else
				{
					if (dataTable.Columns.Count < 3)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Customer Name \r\n - Customer Type\r\n - Customer Group Type");
						return;
					}
					CustomerLoaderMapper customerLoaderMapper2 = new CustomerLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(customerLoaderMapper2, customerLoaderMapper2.Name);
					customerLoaderMapper2.StartPosition = FormStartPosition.CenterScreen;
					customerLoaderMapper2.IsUpdateMode = false;
					customerLoaderMapper2.dtCustomer = dataTable;
					customerLoaderMapper2.ShowDialog();
					DataTable dtCustomerToReturn2 = customerLoaderMapper2.dtCustomerToReturn;
					grdAllRecords.DataSource = dtCustomerToReturn2;
				}
			}
			else
			{
				grdAllRecords.DataSource = dataTable;
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? true : false, "FinjaIntegrationON", "")));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}
}
