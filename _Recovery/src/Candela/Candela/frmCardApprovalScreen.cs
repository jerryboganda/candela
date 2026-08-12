using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCardApprovalScreen : Form, IGeneral
{
	private enum EnumGridCardApproval
	{
		MemberId,
		Member_Type_ID,
		MemberNo,
		MemberName,
		ShopName,
		MemberNumberString,
		StartDate,
		ExpiryDate,
		FieldName,
		Status,
		Flag,
		ShopID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("TabCardApprovalScreen")]
	private TabControl _TabCardApprovalScreen;

	[AccessedThroughProperty("TabPgCardApprovalScreen")]
	private TabPage _TabPgCardApprovalScreen;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblMemebershipNo")]
	private Label _lblMemebershipNo;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("cmdSearch")]
	private Button _cmdSearch;

	[AccessedThroughProperty("cmdReset")]
	private Button _cmdReset;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("txtNIC")]
	private MaskedTextBox _txtNIC;

	[AccessedThroughProperty("txtFamilyCode")]
	private TextBox _txtFamilyCode;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("ChkSelectAll")]
	private CheckBox _ChkSelectAll;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerDefinition")]
	private ToolStripMenuItem _btnCustomerDefinition;

	[AccessedThroughProperty("btnCustomerType")]
	private ToolStripMenuItem _btnCustomerType;

	[AccessedThroughProperty("btnMemberCardActivation")]
	private ToolStripMenuItem _btnMemberCardActivation;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual TabControl TabCardApprovalScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCardApprovalScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCardApprovalScreen = value;
		}
	}

	internal virtual TabPage TabPgCardApprovalScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCardApprovalScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCardApprovalScreen = value;
		}
	}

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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
			}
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

	internal virtual Label lblMemebershipNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemebershipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemebershipNo = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode = value;
		}
	}

	internal virtual Button cmdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdSearch_Click;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click -= value2;
			}
			_cmdSearch = value;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click += value2;
			}
		}
	}

	internal virtual Button cmdReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdReset_Click;
			if (_cmdReset != null)
			{
				_cmdReset.Click -= value2;
			}
			_cmdReset = value;
			if (_cmdReset != null)
			{
				_cmdReset.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual MaskedTextBox txtNIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNIC = value;
		}
	}

	internal virtual TextBox txtFamilyCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFamilyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFamilyCode = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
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

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual CheckBox ChkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkSelectAll_CheckedChanged;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged -= value2;
			}
			_ChkSelectAll = value;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbType = value;
		}
	}

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnCustomerDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerDefinition_Click;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click -= value2;
			}
			_btnCustomerDefinition = value;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerType_Click;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click -= value2;
			}
			_btnCustomerType = value;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMemberCardActivation
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMemberCardActivation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMemberCardActivation_Click;
			if (_btnMemberCardActivation != null)
			{
				_btnMemberCardActivation.Click -= value2;
			}
			_btnMemberCardActivation = value;
			if (_btnMemberCardActivation != null)
			{
				_btnMemberCardActivation.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCardApprovalScreen()
	{
		base.FormClosing += frmCardApprovalScreen_FormClosing;
		base.KeyDown += frmCardApprovalScreen_KeyDown;
		base.Load += frmCardApprovalScreen_Load;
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
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.TabCardApprovalScreen = new System.Windows.Forms.TabControl();
		this.TabPgCardApprovalScreen = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkSelectAll = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.lblType = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.txtNIC = new System.Windows.Forms.MaskedTextBox();
		this.txtFamilyCode = new System.Windows.Forms.TextBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblMemebershipNo = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.cmdReset = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnNew = new System.Windows.Forms.Button();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMemberCardActivation = new System.Windows.Forms.ToolStripMenuItem();
		this.TabCardApprovalScreen.SuspendLayout();
		this.TabPgCardApprovalScreen.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnFirst;
		System.Drawing.Point location = new System.Drawing.Point(12, 0);
		button.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button2 = this.btnFirst;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.TabCardApprovalScreen.Controls.Add(this.TabPgCardApprovalScreen);
		System.Windows.Forms.TabControl tabCardApprovalScreen = this.TabCardApprovalScreen;
		location = new System.Drawing.Point(0, 0);
		tabCardApprovalScreen.Location = location;
		System.Windows.Forms.TabControl tabCardApprovalScreen2 = this.TabCardApprovalScreen;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCardApprovalScreen2.Margin = margin;
		this.TabCardApprovalScreen.Name = "TabCardApprovalScreen";
		System.Windows.Forms.TabControl tabCardApprovalScreen3 = this.TabCardApprovalScreen;
		location = new System.Drawing.Point(0, 0);
		tabCardApprovalScreen3.Padding = location;
		this.TabCardApprovalScreen.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCardApprovalScreen4 = this.TabCardApprovalScreen;
		size = new System.Drawing.Size(1021, 555);
		tabCardApprovalScreen4.Size = size;
		this.TabCardApprovalScreen.TabIndex = 2;
		this.TabPgCardApprovalScreen.Controls.Add(this.GroupBox2);
		this.TabPgCardApprovalScreen.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCardApprovalScreen = this.TabPgCardApprovalScreen;
		location = new System.Drawing.Point(4, 22);
		tabPgCardApprovalScreen.Location = location;
		System.Windows.Forms.TabPage tabPgCardApprovalScreen2 = this.TabPgCardApprovalScreen;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCardApprovalScreen2.Margin = margin;
		this.TabPgCardApprovalScreen.Name = "TabPgCardApprovalScreen";
		System.Windows.Forms.TabPage tabPgCardApprovalScreen3 = this.TabPgCardApprovalScreen;
		size = new System.Drawing.Size(1013, 529);
		tabPgCardApprovalScreen3.Size = size;
		this.TabPgCardApprovalScreen.TabIndex = 0;
		this.TabPgCardApprovalScreen.Text = "Card Approval Screen";
		this.TabPgCardApprovalScreen.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.ChkSelectAll);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 111);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 415);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.ChkSelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox chkSelectAll = this.ChkSelectAll;
		location = new System.Drawing.Point(933, 18);
		chkSelectAll.Location = location;
		this.ChkSelectAll.Name = "ChkSelectAll";
		System.Windows.Forms.CheckBox chkSelectAll2 = this.ChkSelectAll;
		size = new System.Drawing.Size(70, 17);
		chkSelectAll2.Size = size;
		this.ChkSelectAll.TabIndex = 7;
		this.ChkSelectAll.Text = "Select All";
		this.ChkSelectAll.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(10, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(990, 368);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(929, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.cmbType);
		this.GroupBox1.Controls.Add(this.cmbStatus);
		this.GroupBox1.Controls.Add(this.lblType);
		this.GroupBox1.Controls.Add(this.lblStatus);
		this.GroupBox1.Controls.Add(this.txtNIC);
		this.GroupBox1.Controls.Add(this.txtFamilyCode);
		this.GroupBox1.Controls.Add(this.Label20);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.lblMemebershipNo);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox1.Controls.Add(this.cmdSearch);
		this.GroupBox1.Controls.Add(this.cmdReset);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 112);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[3] { "Pending", "Approved", "Activated" });
		System.Windows.Forms.ComboBox comboBox = this.cmbType;
		location = new System.Drawing.Point(437, 17);
		comboBox.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbType;
		size = new System.Drawing.Size(106, 21);
		comboBox2.Size = size;
		this.cmbType.TabIndex = 16;
		this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[3] { "Pending", "Approved", "Activated" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbStatus;
		location = new System.Drawing.Point(437, 46);
		comboBox3.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbStatus;
		size = new System.Drawing.Size(106, 21);
		comboBox4.Size = size;
		this.cmbStatus.TabIndex = 16;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(348, 21);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(78, 13);
		label2.Size = size;
		this.lblType.TabIndex = 15;
		this.lblType.Text = "Customer Type";
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblStatus;
		location = new System.Drawing.Point(348, 49);
		label3.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label4 = this.lblStatus;
		size = new System.Drawing.Size(37, 13);
		label4.Size = size;
		this.lblStatus.TabIndex = 15;
		this.lblStatus.Text = "Status";
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtNIC;
		location = new System.Drawing.Point(113, 40);
		maskedTextBox.Location = location;
		this.txtNIC.Mask = "#####-#######-#";
		this.txtNIC.Name = "txtNIC";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtNIC;
		size = new System.Drawing.Size(217, 20);
		maskedTextBox2.Size = size;
		this.txtNIC.TabIndex = 2;
		System.Windows.Forms.TextBox textBox = this.txtFamilyCode;
		location = new System.Drawing.Point(113, 64);
		textBox.Location = location;
		this.txtFamilyCode.MaxLength = 4;
		this.txtFamilyCode.Name = "txtFamilyCode";
		System.Windows.Forms.TextBox textBox2 = this.txtFamilyCode;
		size = new System.Drawing.Size(217, 20);
		textBox2.Size = size;
		this.txtFamilyCode.TabIndex = 3;
		this.Label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label20;
		location = new System.Drawing.Point(9, 68);
		label5.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label6 = this.Label20;
		size = new System.Drawing.Size(75, 15);
		label6.Size = size;
		this.Label20.TabIndex = 14;
		this.Label20.Text = "Family Code";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(9, 43);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(72, 13);
		label8.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Customer NIC";
		this.lblMemebershipNo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblMemebershipNo;
		location = new System.Drawing.Point(8, 18);
		label9.Location = location;
		this.lblMemebershipNo.Name = "lblMemebershipNo";
		System.Windows.Forms.Label label10 = this.lblMemebershipNo;
		size = new System.Drawing.Size(71, 13);
		label10.Size = size;
		this.lblMemebershipNo.TabIndex = 0;
		this.lblMemebershipNo.Text = "Customer No.";
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj2.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(113, 15);
		obj3.Location = location;
		this.UiCtrlCustomerCode.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.Mobile_Network = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		this.UiCtrlCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(217, 20);
		obj4.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 1;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		System.Windows.Forms.Button button5 = this.cmdSearch;
		location = new System.Drawing.Point(372, 79);
		button5.Location = location;
		this.cmdSearch.Name = "cmdSearch";
		System.Windows.Forms.Button button6 = this.cmdSearch;
		size = new System.Drawing.Size(66, 26);
		button6.Size = size;
		this.cmdSearch.TabIndex = 4;
		this.cmdSearch.Tag = "HideText";
		this.cmdSearch.Text = "Search";
		this.cmdSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.cmdReset;
		location = new System.Drawing.Point(452, 79);
		button7.Location = location;
		this.cmdReset.Name = "cmdReset";
		System.Windows.Forms.Button button8 = this.cmdReset;
		size = new System.Drawing.Size(66, 26);
		button8.Size = size;
		this.cmdReset.TabIndex = 5;
		this.cmdReset.Tag = "HideText";
		this.cmdReset.Text = "Reset";
		this.cmdReset.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button15.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button16 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button21.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button22 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1021, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 2;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(719, 3);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnCustomerDefinition, this.btnCustomerType, this.btnMemberCardActivation });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerDefinition.Name = "btnCustomerDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerDefinition;
		size = new System.Drawing.Size(204, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerDefinition.Text = "Customer Definition";
		this.btnCustomerType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerType.Name = "btnCustomerType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnCustomerType;
		size = new System.Drawing.Size(204, 22);
		toolStripMenuItem2.Size = size;
		this.btnCustomerType.Text = "Customer Type";
		this.btnMemberCardActivation.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMemberCardActivation.Name = "btnMemberCardActivation";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnMemberCardActivation;
		size = new System.Drawing.Size(204, 22);
		toolStripMenuItem3.Size = size;
		this.btnMemberCardActivation.Text = "Member Card Activation";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 605);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabCardApprovalScreen);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCardApprovalScreen";
		this.Text = "Card Approval Screen";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCardApprovalScreen.ResumeLayout(false);
		this.TabPgCardApprovalScreen.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[4].Width = 160;
			grdAllRecords.RootTable.Columns[3].Width = 230;
			grdAllRecords.RootTable.Columns[6].Width = 130;
			grdAllRecords.RootTable.Columns[7].Width = 130;
			grdAllRecords.RootTable.Columns[9].Width = 130;
			grdAllRecords.RootTable.Columns[10].Width = 60;
			grdAllRecords.RootTable.Columns[2].Width = 130;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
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
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cmbType.ValueMember = "Customer Type ID";
			cmbType.DisplayMember = "Customer Type Name";
			cmbType.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCardStatusList.ToString()], "");
			cmbStatus.ValueMember = "Card Status ID";
			cmbStatus.DisplayMember = "Card Status Name";
			cmbStatus.DataSource = filterDataFromDataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Customer();
			Customer customer = mobjModel;
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length > 0)
			{
				customer.Shop.ShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				customer.MemberID = UiCtrlCustomerCode.CustomerID;
				customer.MemberNo = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(Strings.Mid(UiCtrlCustomerCode.Text, 5, 6))));
			}
			customer.OnlyApplied = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), string.Empty, TextCompare: false) == 0, true, false));
			customer.NICNo = txtNIC.Text;
			customer.FamilyCode = txtFamilyCode.Text;
			customer.ShowPendingRequests = Conversions.ToInteger(cmbStatus.SelectedValue);
			customer.MemberTypeID = Conversions.ToInteger(cmbType.SelectedValue);
			customer.ActivityLog.ShopID = -1;
			customer.ActivityLog.ScreenTitle = Text;
			customer.ActivityLog.LogGroup = "Customer Club";
			customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customer = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			mobjModel = new Customer();
			FillModel();
			DataTable all = new CardApprovalDAL().GetAll(mobjModel);
			grdAllRecords.DataSource = all;
			grdAllRecords.ClearStructure();
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if ((UiCtrlCustomerCode.txtCustomerCode.Text.Length > 0) & (all.Rows.Count > 0))
			{
				cmbType.SelectedValue = RuntimeHelpers.GetObjectValue(all.Rows[0]["Member_Type_ID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mobjModel = null;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			cmbStatus.SelectedIndex = 0;
			UiCtrlCustomerCode.txtCustomerCode.Text = string.Empty;
			ActiveControl = UiCtrlCustomerCode;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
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
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		mobjModel = new Customer();
		int num = 0;
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdAllRecords.DataSource;
				if (dataTable != null)
				{
					int count = dataTable.Rows.Count;
					ArrayList arrayList = new ArrayList();
					int num2 = count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3]["Approved"].ToString(), "True", TextCompare: false) == 0)
						{
							arrayList.Add(dataTable.Rows[num3][0].ToString() + "&" + dataTable.Rows[num3][11].ToString() + "&" + dataTable.Rows[num3]["Approved"].ToString());
						}
						num3++;
					}
					dataTable.AcceptChanges();
					foreach (DataRow row in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Approved"].ToString(), "True", TextCompare: false) == 0)
						{
							num++;
						}
					}
					if (num == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtleastOneRecord"));
					}
					else
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.Yes)
						{
							dataTable = new CardApprovalDAL().Update(mobjModel, arrayList, cmbStatus.SelectedIndex);
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							GetAllRecords();
						}
						else
						{
							GetAllRecords();
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtleastOneRecord"));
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
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmCardApprovalScreen_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCardApprovalScreen_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					grdAllRecords.UpdateData();
					Update1();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Member Card Approval");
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

	private void frmCardApprovalScreen_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		try
		{
			UiCtrlCustomerCode.txtCustomerCode.Focus();
			GetAllRecords();
			ChkSelectAll.Checked = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		finally
		{
			mobjModel = null;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void cmdReset_Click(object sender, EventArgs e)
	{
		try
		{
			txtNIC.Text = string.Empty;
			txtFamilyCode.Text = string.Empty;
			cmbStatus.SelectedIndex = 0;
			UiCtrlCustomerCode.txtCustomerCode.Text = string.Empty;
			UiCtrlCustomerCode.txtCustomerCode.Focus();
			cmbType.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkSelectAll.Checked)
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[10].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[10].Value = false;
					gridEXRow2.EndEdit();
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

	private void btnCustomerDefinition_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerInfo);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerType_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMemberCardActivation_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerCardActivation);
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
