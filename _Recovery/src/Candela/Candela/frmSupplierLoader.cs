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
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSupplierLoader : Form, IGeneral
{
	private enum EnumGrid
	{
		SupplierName,
		SupplierCode,
		Shop,
		Contact_Person,
		Address,
		SuppCity,
		Phone1,
		Phone2,
		Mobile,
		Email,
		Fax,
		Opening_Balance,
		Opening_Date,
		Comments,
		Credit_Days,
		Supplier_Region,
		HoldingTaxPercentage
	}

	private enum EnumGridUpdate
	{
		SupplierName,
		SupplierCode,
		Shop,
		Contact_Person,
		Address,
		SuppCity,
		Phone1,
		Phone2,
		Mobile,
		Email,
		Fax,
		Opening_Balance,
		Opening_Date,
		Comments,
		Credit_Days,
		Supplier_Region,
		HoldingTaxPercentage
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

	[AccessedThroughProperty("btnSaveSuppliers")]
	private Button _btnSaveSuppliers;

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

	[AccessedThroughProperty("btnUpdateSupplier")]
	private Button _btnUpdateSupplier;

	[AccessedThroughProperty("btnHelpUpdate")]
	private Button _btnHelpUpdate;

	[AccessedThroughProperty("chkEnhancedFun")]
	private CheckBox _chkEnhancedFun;

	private NameValueCollection mobjControlList;

	private Supplier mobjModel;

	private ActivityLog log;

	private global::Utility.Utility.EnumDataMode mode;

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

	internal virtual Button btnSaveSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveSuppliers_Click;
			if (_btnSaveSuppliers != null)
			{
				_btnSaveSuppliers.Click -= value2;
			}
			_btnSaveSuppliers = value;
			if (_btnSaveSuppliers != null)
			{
				_btnSaveSuppliers.Click += value2;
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

	internal virtual Button btnUpdateSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateSupplier_Click;
			if (_btnUpdateSupplier != null)
			{
				_btnUpdateSupplier.Click -= value2;
			}
			_btnUpdateSupplier = value;
			if (_btnUpdateSupplier != null)
			{
				_btnUpdateSupplier.Click += value2;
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

	public frmSupplierLoader()
	{
		base.KeyDown += frmSupplierLoader_KeyDown;
		base.Load += frmSupplierLoader_Load;
		base.FormClosing += frmCustomerLoader_FormClosing;
		__ENCAddToList(this);
		mobjModel = new Supplier();
		log = new ActivityLog();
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
		this.btnUpdateSupplier = new System.Windows.Forms.Button();
		this.lblUserGuide = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSaveSuppliers = new System.Windows.Forms.Button();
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
		System.Drawing.Size size = new System.Drawing.Size(159, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Tag = "";
		this.lblTitle.Text = "Supplier Loader";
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
		location = new System.Drawing.Point(142, 12);
		checkBox.Location = location;
		this.chkEnhancedFun.Name = "chkEnhancedFun";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnhancedFun;
		size = new System.Drawing.Size(126, 18);
		checkBox2.Size = size;
		this.chkEnhancedFun.TabIndex = 5;
		this.chkEnhancedFun.Text = "Enhanced Loader ";
		this.chkEnhancedFun.UseVisualStyleBackColor = true;
		this.chkEnhancedFun.Visible = false;
		this.btnHelpUpdate.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelpUpdate;
		location = new System.Drawing.Point(609, 9);
		button.Location = location;
		this.btnHelpUpdate.Name = "btnHelpUpdate";
		System.Windows.Forms.Button button2 = this.btnHelpUpdate;
		size = new System.Drawing.Size(22, 23);
		button2.Size = size;
		this.btnHelpUpdate.TabIndex = 4;
		this.btnHelpUpdate.UseVisualStyleBackColor = true;
		this.btnHelpUpdate.Visible = false;
		System.Windows.Forms.Button button3 = this.btnLoadUpdate;
		location = new System.Drawing.Point(462, 5);
		button3.Location = location;
		this.btnLoadUpdate.Name = "btnLoadUpdate";
		System.Windows.Forms.Button button4 = this.btnLoadUpdate;
		size = new System.Drawing.Size(144, 31);
		button4.Size = size;
		this.btnLoadUpdate.TabIndex = 3;
		this.btnLoadUpdate.Text = "Load File for Update";
		this.btnLoadUpdate.UseVisualStyleBackColor = true;
		this.btnLoadUpdate.Visible = false;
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
		location = new System.Drawing.Point(357, 9);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(22, 23);
		button8.Size = size;
		this.btnHelp.TabIndex = 1;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLoadFile;
		location = new System.Drawing.Point(274, 5);
		button9.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button10 = this.btnLoadFile;
		size = new System.Drawing.Size(82, 31);
		button10.Size = size;
		this.btnLoadFile.TabIndex = 0;
		this.btnLoadFile.TabStop = false;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnUpdateSupplier);
		this.Panel3.Controls.Add(this.lblUserGuide);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveSuppliers);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(4, 676);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(1013, 66);
		panel4.Size = size;
		this.Panel3.TabIndex = 3;
		this.btnUpdateSupplier.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnUpdateSupplier;
		location = new System.Drawing.Point(815, 31);
		button11.Location = location;
		this.btnUpdateSupplier.Name = "btnUpdateSupplier";
		System.Windows.Forms.Button button12 = this.btnUpdateSupplier;
		size = new System.Drawing.Size(140, 25);
		button12.Size = size;
		this.btnUpdateSupplier.TabIndex = 3;
		this.btnUpdateSupplier.Text = "Update Suppliers >>>";
		this.btnUpdateSupplier.UseVisualStyleBackColor = true;
		this.btnUpdateSupplier.Visible = false;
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
		this.btnSaveSuppliers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnSaveSuppliers;
		location = new System.Drawing.Point(814, 3);
		button15.Location = location;
		this.btnSaveSuppliers.Name = "btnSaveSuppliers";
		System.Windows.Forms.Button button16 = this.btnSaveSuppliers;
		size = new System.Drawing.Size(140, 25);
		button16.Size = size;
		this.btnSaveSuppliers.TabIndex = 0;
		this.btnSaveSuppliers.Text = "Save Suppliers >>>";
		this.btnSaveSuppliers.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1013, 601);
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
		size = new System.Drawing.Size(1005, 562);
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
		this.HelpButton = true;
		this.KeyPreview = true;
		this.Name = "frmSupplierLoader";
		this.Text = "Supplier Loader";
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnSaveSuppliers.Enabled = false;
					btnLoadFile.Enabled = false;
				}
				else
				{
					btnSaveSuppliers.Enabled = true;
					btnLoadFile.Enabled = true;
				}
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
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[1].Text.Trim(), "", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Supplier Code is Required");
						return false;
					}
					num3++;
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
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
		foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			int num = 1;
		}
		else
		{
			int num = 0;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		bool flag2 = false;
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, grdAllRecords.RowCount, "Save Suppliers");
		checked
		{
			bool result = default(bool);
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					Application.DoEvents();
					frmDefSupplier frmDefSupplier2 = new frmDefSupplier();
					bool flag3 = true;
					foreach (GridEXCell item2 in (IEnumerable)grdAllRecords.GetRow(0).Cells)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item2.Value.ToString(), "", TextCompare: false) != 0)
						{
							flag3 = false;
							break;
						}
					}
					int num2 = (flag3 ? 1 : 0);
					int num3 = grdAllRecords.RecordCount - 1;
					int num4 = num2;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
						sqlConnection.Open();
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						Supplier supplier = mobjModel;
						string commandText = "SELECT ISNULL(MAX(supplier_id),0) from tblDefSuppliers";
						int num7 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
						commandText = null;
						supplier.SupplierName = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[0].Value)).Trim();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(supplier.SupplierName, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Supplier name missing at row  " + Conversions.ToString(num4 + 1));
							sqlTransaction.Rollback();
							result = false;
							return result;
						}
						if (supplier.SupplierName.Length > 499)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Supplier Name at row " + Conversions.ToString(num4 + 1) + " exceeds the text limit");
							result = false;
							return result;
						}
						supplier.SupplierCode = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[1].Value)).Trim();
						supplier.ContactPerson = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[3].Value));
						string text = funFilterReserveText(supplier.ContactPerson);
						supplier.Address = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[4].Value));
						string cityName = grdAllRecords.GetRow(num4).Cells[5].Value.ToString();
						City city = new City();
						city.CityName = cityName;
						supplier.SupplierCity = city;
						supplier.Phone1 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[6].Value));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(supplier.Phone1, "", TextCompare: false) == 0)
						{
							text = string.Empty;
						}
						else
						{
							text = funFilterReserveText(supplier.Phone1);
						}
						supplier.Phone2 = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[7].Value));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(supplier.Phone2, "", TextCompare: false) == 0)
						{
							text = string.Empty;
						}
						else
						{
							text = funFilterReserveText(supplier.Phone2);
						}
						supplier.Mobile = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[8].Value));
						supplier.EMail = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[9].Value));
						supplier.Fax = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[10].Value));
						object objectValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[11].Value);
						objectValue = (double.TryParse(objectValue.ToString(), out var result2) ? funFilterReserveText(Conversions.ToString(result2)) : string.Empty);
						DateTime dateTime = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[12].Value)) ? DateTime.MinValue : Conversions.ToDate(grdAllRecords.GetRow(num4).Cells[12].Value));
						if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
						{
							supplier.OpeningDate = DateTime.Now;
						}
						else
						{
							supplier.OpeningDate = dateTime;
						}
						supplier.Comments = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[13].Value)).Trim();
						object objectValue2 = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[14].Value);
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2)))
						{
							supplier.Credit_Days = Conversions.ToInteger(objectValue2);
						}
						else
						{
							supplier.Credit_Days = 0;
						}
						object objectValue3 = RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[15].Value);
						objectValue3 = (((objectValue3 == null || string.IsNullOrEmpty(objectValue3.ToString())) && 0 == 0) ? "" : objectValue3.ToString());
						try
						{
							string commandText2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT    shop_type_id FROM         cboShopType  WHERE field_name = N'", NewLateBinding.LateGet(objectValue3, null, "Replace", new object[2] { "'", "''" }, null, null, null)), "'  "));
							object value = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null)));
							using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText2, null))
							{
								if (sqlDataReader.HasRows)
								{
									supplier.Supp_Region = Conversions.ToInteger(value);
								}
								else
								{
									supplier.Supp_Region = 0;
								}
							}
							supplier.HoldingTaxPerc = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[16].Value)), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[16].Value)));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							throw ex2;
						}
						object instance = Convert.ToString(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow(num4).Cells[2].Value));
						try
						{
							string commandText3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT    shop_id FROM         tblDefShops  WHERE shop_name = N'", NewLateBinding.LateGet(instance, null, "Replace", new object[2] { "'", "''" }, null, null, null)), "'  "));
							object value2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText3, null)));
							using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText3, null);
							if (sqlDataReader2.HasRows)
							{
								supplier.ShopID = Conversions.ToInteger(value2);
							}
							else
							{
								supplier.ShopID = 0;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							throw ex4;
						}
						try
						{
							string commandText4 = "SELECT     supplier_id  , field_name FROM         tblDefSuppliers  WHERE field_name = N'" + mobjModel.SupplierName.Replace("'", "''") + "'  ";
							using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText4, null);
							if (sqlDataReader3.HasRows)
							{
								throw new Exception("'" + mobjModel.SupplierName + "' " + global::Utility.Utility.gstrMsgDuplicateName + " at Row no. " + Conversions.ToString(num4));
							}
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							throw ex6;
						}
						try
						{
							string commandText5 = "SELECT     supplier_id  , field_code FROM         tblDefSuppliers  WHERE field_code = N'" + mobjModel.SupplierCode.Replace("'", "''") + "'  ";
							using SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText5, null);
							if (sqlDataReader4.HasRows)
							{
								throw new Exception("'" + mobjModel.SupplierCode + "' " + global::Utility.Utility.gstrMsgDuplicateCode + " at Row no. " + Conversions.ToString(num4));
							}
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							throw ex8;
						}
						try
						{
							commandText = "INSERT INTO [tblDefSuppliers]([field_name],[field_code],[phone1],[phone2],[mobile],[EMail],[fax],[address],[comments],[Contact_Person],[supplier_City],Supp_Region,Credit_Days,Shop_ID,EnteredDate,WithHoldingTax_Perc) VALUES ('" + mobjModel.SupplierName.Trim().Replace("'", "''") + "', '" + mobjModel.SupplierCode.Trim().Replace("'", "''") + "', '" + mobjModel.Phone1.Trim().Replace("'", "''") + "', '" + mobjModel.Phone2.Trim().Replace("'", "''") + "', '" + mobjModel.Mobile.Trim().Replace("'", "''") + "', '" + mobjModel.EMail.Trim().Replace("'", "''") + "', '" + mobjModel.Fax.Trim().Replace("'", "''") + "', '" + mobjModel.Address.Trim().Replace("'", "''") + "', '" + mobjModel.Comments.Trim().Replace("'", "''") + "', '" + mobjModel.ContactPerson.Trim().Replace("'", "''") + "', '" + mobjModel.SupplierCity.CityName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(mobjModel.Supp_Region) + "', '" + Conversions.ToString(mobjModel.Credit_Days) + "', '" + Conversions.ToString(mobjModel.ShopID) + "', '" + Conversions.ToString(mobjModel.OpeningDate) + "', '" + Conversions.ToString(mobjModel.HoldingTaxPerc) + "' ) SELECT IDENT_CURRENT('tblDefSuppliers')";
							commandText = (mobjModel.EndDate.HasValue ? (commandText + ", '" + mobjModel.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (commandText + ", NULL"));
							mobjModel.SupplierID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
							commandText = "INSERT INTO [tblDefSuppliers]([Supplier_ID],[field_name],[field_code],[phone1],[phone2],[mobile],[EMail],[fax],[address],[comments],[Contact_Person],[supplier_City],Supp_Region,Credit_Days,Shop_ID,EnteredDate,WithHoldingTax_Perc) VALUES (" + Conversions.ToString(mobjModel.SupplierID) + ", N'" + mobjModel.SupplierName.Trim().Replace("'", "''") + "', '" + mobjModel.SupplierCode.Trim().Replace("'", "''") + "', '" + mobjModel.Phone1.Trim().Replace("'", "''") + "', '" + mobjModel.Phone2.Trim().Replace("'", "''") + "', '" + mobjModel.Mobile.Trim().Replace("'", "''") + "', '" + mobjModel.EMail.Trim().Replace("'", "''") + "', '" + mobjModel.Fax.Trim().Replace("'", "''") + "', '" + mobjModel.Address.Trim().Replace("'", "''") + "', '" + mobjModel.Comments.Trim().Replace("'", "''") + "', '" + mobjModel.ContactPerson.Trim().Replace("'", "''") + "', '" + mobjModel.SupplierCity.CityName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(mobjModel.Supp_Region) + "', '" + Conversions.ToString(mobjModel.Credit_Days) + "', '" + Conversions.ToString(mobjModel.ShopID) + "', '" + Conversions.ToString(mobjModel.OpeningDate) + "', '" + Conversions.ToString(mobjModel.HoldingTaxPerc) + "' )";
							mobjModel.ActivityLog.SQLType = "INSERT";
							mobjModel.ActivityLog.TableName = "tblDefSuppliers";
							mobjModel.ActivityLog.SQL = commandText;
							mobjModel.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(mobjModel.ActivityLog, sqlTransaction);
							DateTime dateTime2 = Conversions.ToDate(mobjModel.OpeningDate.ToString("yyyy-MM-dd"));
							commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,user_id ) values (" + Conversions.ToString(mobjModel.SupplierID), ",'"), Strings.Format(dateTime2, "yyyy-MM-dd")), "' ,"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false), 0, RuntimeHelpers.GetObjectValue(objectValue))), ",'"), mobjModel.ActivityLog.UserID), "') Select Ident_Current('tblSupplierClosingBalance')"));
							int num8 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
							commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierClosingBalance (closing_id,supplier_id, closing_date, closing_balance,user_id ) values (" + Conversions.ToString(num8), ","), Conversions.ToString(mobjModel.SupplierID)), ",'"), Strings.Format(dateTime2, "yyyy-MM-dd")), "' ,"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false), 0, RuntimeHelpers.GetObjectValue(objectValue))), ",'"), mobjModel.ActivityLog.UserID), "') "));
							mobjModel.ActivityLog.SQLType = "INSERT";
							mobjModel.ActivityLog.TableName = "tblSupplierClosingBalance";
							mobjModel.ActivityLog.SQL = commandText;
							mobjModel.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(mobjModel.ActivityLog, sqlTransaction);
							commandText = "SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(mobjModel.SupplierID) + "')";
							if (new DAL.DALReports().GetDataTable(commandText, sqlTransaction).Rows.Count == 1)
							{
								new SupplierAccountClosingDAL().SaveDummyInvoice(dateTime2, global::Utility.Utility.gintFirstWareHouseShopID, mobjModel.SupplierID, mobjModel.OpeningBalance, mobjModel.ActivityLog, sqlTransaction);
							}
							sqlTransaction.Commit();
							sqlConnection.Close();
						}
						catch (SqlException ex9)
						{
							ProjectData.SetProjectError(ex9);
							SqlException ex10 = ex9;
							sqlTransaction.Rollback();
							throw ex10;
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							sqlTransaction.Rollback();
							throw ex12;
						}
						supplier = null;
						num4++;
					}
					frmDefSupplier2.Dispose();
					frmProgressBar_Dynamic2.Close();
					result = true;
					return result;
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				frmProgressBar_Dynamic2.Close();
				throw ex14;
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
		bool result = default(bool);
		return result;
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
			ModUtlGlobalFunctions.ShowProgressBar("Loading Suppliers......", this);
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
			DataTable dataTable = new DataTable("Suppliers");
			oleDbDataAdapter.Fill(dataTable);
			if (chkEnhancedFun.Checked)
			{
				if (mode == global::Utility.Utility.EnumDataMode.Edit)
				{
					if (dataTable.Columns.Count < 2)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 2 mandatory columns:\r\n\r\n - Supplier Name\r\n - Supplier GL Account");
						return;
					}
				}
				else if (dataTable.Columns.Count < 2)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 2 mandatory columns:\r\n\r\n - Supplier Name \r\n - Supplier GL Account");
					return;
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
		DataRow result = default(DataRow);
		return result;
	}

	private void GetTextFileData()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading Suppliers......", this);
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet == null)
			{
				return;
			}
			if (chkEnhancedFun.Checked)
			{
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				if (dataTable.Columns.Count < 2)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 2 mandatory columns:\r\n\r\n - Suppliers Name \r\n - Supplier GL Account");
					return;
				}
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
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					proReadExcelFile();
				}
			}
			btnUpdateSupplier.Enabled = false;
			btnSaveSuppliers.Enabled = true;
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
		stringBuilder.AppendLine("Following is the sequence of columns for Supplier loader file :  \r\n  \r\n 1. Supplier Name  2. Code 3. Shop Name 4.Contact Person 5. Address  6. City  7. Phone1  8. Phone2   9. Mobile   10. Email  11. Fax   12. Opening Balance 13. Opening Date   14. Comments   15. Credit Days   16. Supplier Region   17. Withholding Tax (%)");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSaveSuppliers_Click(object sender, EventArgs e)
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

	private void frmSupplierLoader_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnExit.Enabled)
				{
					btnSaveSuppliers_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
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

	private void frmSupplierLoader_Load(object sender, EventArgs e)
	{
		try
		{
			chkEnhancedFun.Checked = false;
			lblUserGuide.Font = new Font(lblUserGuide.Font, FontStyle.Bold);
			lblUserGuide.ForeColor = Color.Red;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					proReadExcelFile();
				}
			}
			btnUpdateSupplier.Enabled = true;
			btnSaveSuppliers.Enabled = false;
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
				if (grdAllRecords.RootTable.Columns.Count != 16)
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
						ModUtlGlobalFunctions.ShowInformationMessage("Supplier Name is missing against some Suppliers which is mandatory to update the records.");
						return false;
					}
					num3++;
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnHelpUpdate_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for Supplier loader file for update:  \r\n  \r\n 1. Supplier Name  2. Code 3.Contact Person 4. Address  5. City  6. Phone1  7. Phone2   8. Mobile   9. Email  10. Fax   11. Opening Balance 12. Opening Date   13. Comments   14. Credit Days   15. Supplier Region  16. Supplier New Name   17. Withholding Tax (%)");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnUpdateSupplier_Click(object sender, EventArgs e)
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
}
