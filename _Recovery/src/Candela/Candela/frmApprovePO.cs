using System;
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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmApprovePO : Form, IGeneral
{
	public enum EnumGrid
	{
		Shop,
		Supplier,
		PoID,
		PoNo,
		PODate,
		MadeBy,
		Qty,
		Value,
		Selector,
		ShopID,
		UserType,
		View
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("TabApprovePO")]
	private TabControl _TabApprovePO;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GrpCiteria")]
	private GroupBox _GrpCiteria;

	[AccessedThroughProperty("TabPOs")]
	private TabPage _TabPOs;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("BtnApprove")]
	private Button _BtnApprove;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("GrpDate")]
	private GroupBox _GrpDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtToPO")]
	private TextBox _txtToPO;

	[AccessedThroughProperty("txtFromPo")]
	private TextBox _txtFromPo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("BtnLoad")]
	private Button _BtnLoad;

	[AccessedThroughProperty("GrpShops")]
	private GroupBox _GrpShops;

	[AccessedThroughProperty("GrpSuppliers")]
	private GroupBox _GrpSuppliers;

	[AccessedThroughProperty("lstSuppliers")]
	private uiListControl _lstSuppliers;

	[AccessedThroughProperty("BtnReject")]
	private Button _BtnReject;

	private NameValueCollection mobjControlList;

	private List<PurchaseOrder> mobjModel;

	private string UnApprovedPos;

	private string ApprovedPos;

	private decimal POApprovalLimit;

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
			_btnFirst = value;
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
			_btnCancel = value;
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
			_btnPrevious = value;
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
			_btnDelete = value;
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
			_btnNext = value;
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
			_btnUpdate = value;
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
			_btnLast = value;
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
			_btnSave = value;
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
			_btnNew = value;
		}
	}

	internal virtual TabControl TabApprovePO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabApprovePO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabApprovePO = value;
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
		}
	}

	internal virtual GroupBox GrpCiteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpCiteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpCiteria = value;
		}
	}

	internal virtual TabPage TabPOs
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPOs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPOs = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_LinkClicked;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LinkClicked -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LinkClicked += value2;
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

	internal virtual Button BtnApprove
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnApprove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnApprove_Click;
			if (_BtnApprove != null)
			{
				_BtnApprove.Click -= value2;
			}
			_BtnApprove = value;
			if (_BtnApprove != null)
			{
				_BtnApprove.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
		}
	}

	internal virtual GroupBox GrpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual TextBox txtToPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtToPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtToPO_TextChanged;
			if (_txtToPO != null)
			{
				_txtToPO.TextChanged -= value2;
			}
			_txtToPO = value;
			if (_txtToPO != null)
			{
				_txtToPO.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtFromPo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromPo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtFromPo_TextChanged;
			if (_txtFromPo != null)
			{
				_txtFromPo.TextChanged -= value2;
			}
			_txtFromPo = value;
			if (_txtFromPo != null)
			{
				_txtFromPo.TextChanged += value2;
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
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

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

	internal virtual Button BtnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnLoad_Click;
			if (_BtnLoad != null)
			{
				_BtnLoad.Click -= value2;
			}
			_BtnLoad = value;
			if (_BtnLoad != null)
			{
				_BtnLoad.Click += value2;
			}
		}
	}

	internal virtual GroupBox GrpShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpShops = value;
		}
	}

	internal virtual GroupBox GrpSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpSuppliers = value;
		}
	}

	internal virtual uiListControl lstSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSuppliers = value;
		}
	}

	internal virtual Button BtnReject
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnReject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnReject_Click;
			if (_BtnReject != null)
			{
				_BtnReject.Click -= value2;
			}
			_BtnReject = value;
			if (_BtnReject != null)
			{
				_BtnReject.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmApprovePO()
	{
		base.FormClosing += frmApprovePO_FormClosing;
		base.KeyDown += frmApprovePO_KeyDown;
		base.Load += frmApprovePO_Load;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabApprovePO = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GrpCiteria = new System.Windows.Forms.GroupBox();
		this.GrpSuppliers = new System.Windows.Forms.GroupBox();
		this.lstSuppliers = new Candela.uiListControl();
		this.GrpShops = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.BtnLoad = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtToPO = new System.Windows.Forms.TextBox();
		this.txtFromPo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.GrpDate = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabPOs = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.BtnReject = new System.Windows.Forms.Button();
		this.BtnApprove = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabApprovePO.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GrpCiteria.SuspendLayout();
		this.GrpSuppliers.SuspendLayout();
		this.GrpShops.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GrpDate.SuspendLayout();
		this.TabPOs.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 683);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(969, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabApprovePO.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabApprovePO.Controls.Add(this.TabPgCriteria);
		this.TabApprovePO.Controls.Add(this.TabPOs);
		System.Windows.Forms.TabControl tabApprovePO = this.TabApprovePO;
		location = new System.Drawing.Point(0, 3);
		tabApprovePO.Location = location;
		System.Windows.Forms.TabControl tabApprovePO2 = this.TabApprovePO;
		margin = new System.Windows.Forms.Padding(0);
		tabApprovePO2.Margin = margin;
		this.TabApprovePO.Name = "TabApprovePO";
		System.Windows.Forms.TabControl tabApprovePO3 = this.TabApprovePO;
		location = new System.Drawing.Point(0, 0);
		tabApprovePO3.Padding = location;
		this.TabApprovePO.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabApprovePO4 = this.TabApprovePO;
		size = new System.Drawing.Size(1028, 680);
		tabApprovePO4.Size = size;
		this.TabApprovePO.TabIndex = 6;
		this.TabPgCriteria.Controls.Add(this.GrpCiteria);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 654);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GrpCiteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrpCiteria.Controls.Add(this.GrpSuppliers);
		this.GrpCiteria.Controls.Add(this.GrpShops);
		this.GrpCiteria.Controls.Add(this.BtnLoad);
		this.GrpCiteria.Controls.Add(this.GroupBox3);
		this.GrpCiteria.Controls.Add(this.GrpDate);
		this.GrpCiteria.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox grpCiteria = this.GrpCiteria;
		location = new System.Drawing.Point(4, 6);
		grpCiteria.Location = location;
		this.GrpCiteria.Name = "GrpCiteria";
		System.Windows.Forms.GroupBox grpCiteria2 = this.GrpCiteria;
		size = new System.Drawing.Size(1010, 645);
		grpCiteria2.Size = size;
		this.GrpCiteria.TabIndex = 1;
		this.GrpCiteria.TabStop = false;
		this.GrpSuppliers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GrpSuppliers.Controls.Add(this.lstSuppliers);
		System.Windows.Forms.GroupBox grpSuppliers = this.GrpSuppliers;
		location = new System.Drawing.Point(259, 58);
		grpSuppliers.Location = location;
		this.GrpSuppliers.Name = "GrpSuppliers";
		System.Windows.Forms.GroupBox grpSuppliers2 = this.GrpSuppliers;
		size = new System.Drawing.Size(248, 581);
		grpSuppliers2.Size = size;
		this.GrpSuppliers.TabIndex = 9;
		this.GrpSuppliers.TabStop = false;
		this.GrpSuppliers.Text = "Supplier(s)";
		this.lstSuppliers.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSuppliers.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSuppliers.BackColor = System.Drawing.Color.Transparent;
		this.lstSuppliers.disableWhenChecked = false;
		this.lstSuppliers.HeadingLabelName = null;
		this.lstSuppliers.HeadingText = "Suppliers";
		Candela.uiListControl obj = this.lstSuppliers;
		location = new System.Drawing.Point(6, 22);
		obj.Location = location;
		this.lstSuppliers.Name = "lstSuppliers";
		this.lstSuppliers.ShopOwnerID = null;
		this.lstSuppliers.ShowAddNewButton = false;
		this.lstSuppliers.ShowFilterButton = true;
		this.lstSuppliers.ShowInverse = true;
		this.lstSuppliers.ShowMagnifierButton = true;
		this.lstSuppliers.ShowNoCheck = false;
		this.lstSuppliers.ShowResetAllButton = true;
		this.lstSuppliers.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSuppliers;
		size = new System.Drawing.Size(225, 540);
		obj2.Size = size;
		this.lstSuppliers.TabIndex = 8;
		this.lstSuppliers.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GrpShops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GrpShops.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox grpShops = this.GrpShops;
		location = new System.Drawing.Point(6, 58);
		grpShops.Location = location;
		this.GrpShops.Name = "GrpShops";
		System.Windows.Forms.GroupBox grpShops2 = this.GrpShops;
		size = new System.Drawing.Size(248, 581);
		grpShops2.Size = size;
		this.GrpShops.TabIndex = 7;
		this.GrpShops.TabStop = false;
		this.GrpShops.Text = "Select Store(s)";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(15, 22);
		obj3.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 540);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 6;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.BtnLoad.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button btnLoad = this.BtnLoad;
		location = new System.Drawing.Point(859, 590);
		btnLoad.Location = location;
		this.BtnLoad.Name = "BtnLoad";
		System.Windows.Forms.Button btnLoad2 = this.BtnLoad;
		size = new System.Drawing.Size(145, 49);
		btnLoad2.Size = size;
		this.BtnLoad.TabIndex = 9;
		this.BtnLoad.Text = "Load";
		this.BtnLoad.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.txtToPO);
		this.GroupBox3.Controls.Add(this.txtFromPo);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(439, 9);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(446, 43);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtToPO;
		location = new System.Drawing.Point(278, 15);
		textBox.Location = location;
		this.txtToPO.Name = "txtToPO";
		System.Windows.Forms.TextBox textBox2 = this.txtToPO;
		size = new System.Drawing.Size(159, 20);
		textBox2.Size = size;
		this.txtToPO.TabIndex = 6;
		this.txtToPO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtFromPo;
		location = new System.Drawing.Point(97, 15);
		textBox3.Location = location;
		this.txtFromPo.Name = "txtFromPo";
		System.Windows.Forms.TextBox textBox4 = this.txtFromPo;
		size = new System.Drawing.Size(159, 20);
		textBox4.Size = size;
		this.txtFromPo.TabIndex = 5;
		this.txtFromPo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(262, 20);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(10, 13);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "-";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(9, 18);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(87, 13);
		label4.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "PO Value Range";
		this.GrpDate.Controls.Add(this.Label2);
		this.GrpDate.Controls.Add(this.dtpToDate);
		this.GrpDate.Controls.Add(this.Label1);
		this.GrpDate.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox grpDate = this.GrpDate;
		location = new System.Drawing.Point(6, 9);
		grpDate.Location = location;
		this.GrpDate.Name = "GrpDate";
		System.Windows.Forms.GroupBox grpDate2 = this.GrpDate;
		size = new System.Drawing.Size(419, 43);
		grpDate2.Size = size;
		this.GrpDate.TabIndex = 1;
		this.GrpDate.TabStop = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(238, 20);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(10, 13);
		label6.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "-";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(251, 16);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(154, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(9, 18);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label8.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Date Range";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(80, 16);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(154, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 2;
		this.TabPOs.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPOs = this.TabPOs;
		location = new System.Drawing.Point(4, 22);
		tabPOs.Location = location;
		this.TabPOs.Name = "TabPOs";
		System.Windows.Forms.TabPage tabPOs2 = this.TabPOs;
		margin = new System.Windows.Forms.Padding(3);
		tabPOs2.Padding = margin;
		System.Windows.Forms.TabPage tabPOs3 = this.TabPOs;
		size = new System.Drawing.Size(1020, 654);
		tabPOs3.Size = size;
		this.TabPOs.TabIndex = 1;
		this.TabPOs.Text = "POs";
		this.TabPOs.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.BtnReject);
		this.GroupBox2.Controls.Add(this.BtnApprove);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(5, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 649);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.BtnReject.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button btnReject = this.BtnReject;
		location = new System.Drawing.Point(838, 620);
		btnReject.Location = location;
		this.BtnReject.Name = "BtnReject";
		System.Windows.Forms.Button btnReject2 = this.BtnReject;
		size = new System.Drawing.Size(167, 23);
		btnReject2.Size = size;
		this.BtnReject.TabIndex = 6;
		this.BtnReject.Text = "Reject";
		this.BtnReject.UseVisualStyleBackColor = true;
		this.BtnApprove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button btnApprove = this.BtnApprove;
		location = new System.Drawing.Point(653, 620);
		btnApprove.Location = location;
		this.BtnApprove.Name = "BtnApprove";
		System.Windows.Forms.Button btnApprove2 = this.BtnApprove;
		size = new System.Drawing.Size(167, 23);
		btnApprove2.Size = size;
		this.BtnApprove.TabIndex = 5;
		this.BtnApprove.Text = "Approve";
		this.BtnApprove.UseVisualStyleBackColor = true;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 574);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 733);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabApprovePO);
		this.KeyPreview = true;
		this.Name = "frmApprovePO";
		this.Text = "Approve PO";
		this.Panel1.ResumeLayout(false);
		this.TabApprovePO.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GrpCiteria.ResumeLayout(false);
		this.GrpSuppliers.ResumeLayout(false);
		this.GrpShops.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GrpDate.ResumeLayout(false);
		this.GrpDate.PerformLayout();
		this.TabPOs.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[8].Caption = " ";
			grdAllRecords.RootTable.Columns[8].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].Width = 200;
			grdAllRecords.RootTable.Columns[1].Width = 185;
			grdAllRecords.RootTable.Columns[8].Width = 50;
			grdAllRecords.RootTable.Columns[4].Width = 140;
			grdAllRecords.RootTable.Columns[8].UseHeaderSelector = true;
			grdAllRecords.RootTable.Columns[8].ActAsSelector = true;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.CheckBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].ColumnType = ColumnType.Link;
			grdAllRecords.RootTable.Columns[11].Width = 150;
			grdAllRecords.RootTable.Columns[11].Position = 8;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			if (mobjControlList["BtnApprove"] == null)
			{
				BtnApprove.Enabled = false;
			}
			else
			{
				BtnApprove.Enabled = true;
			}
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnUpdate.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
		checked
		{
			try
			{
				mobjModel = new List<PurchaseOrder>();
				UnApprovedPos = string.Empty;
				ApprovedPos = string.Empty;
				GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (decimal.Compare(Convert.ToDecimal(gridEXRow.Cells[7].Text), Convert.ToDecimal(POApprovalLimit)) <= 0)
					{
						PurchaseOrder purchaseOrder = new PurchaseOrder();
						purchaseOrder.po_id = (int)Convert.ToInt64(gridEXRow.Cells[2].Text);
						purchaseOrder.shop_id = (int)Convert.ToUInt64(gridEXRow.Cells[9].Text);
						purchaseOrder.UserType = gridEXRow.Cells[10].Text;
						purchaseOrder.po_no = (int)Convert.ToInt64(gridEXRow.Cells[3].Text);
						purchaseOrder.ApprovedBy = ModUtlVariables.gObjUserInfo.UserID;
						mobjModel.Add(purchaseOrder);
						ApprovedPos = ApprovedPos + gridEXRow.Cells[3].Text + ",";
					}
					else
					{
						UnApprovedPos = UnApprovedPos + gridEXRow.Cells[3].Text + ",";
					}
				}
				UnApprovedPos = UnApprovedPos.TrimEnd(',');
				ApprovedPos = ApprovedPos.TrimEnd(',');
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillModelforRejectPO(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new List<PurchaseOrder>();
				ApprovedPos = string.Empty;
				GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					PurchaseOrder purchaseOrder = new PurchaseOrder();
					purchaseOrder.po_id = (int)Convert.ToInt64(gridEXRow.Cells[2].Text);
					purchaseOrder.shop_id = (int)Convert.ToUInt64(gridEXRow.Cells[9].Text);
					purchaseOrder.UserType = gridEXRow.Cells[10].Text;
					purchaseOrder.po_no = (int)Convert.ToInt64(gridEXRow.Cells[3].Text);
					purchaseOrder.ApprovedBy = ModUtlVariables.gObjUserInfo.UserID;
					mobjModel.Add(purchaseOrder);
					ApprovedPos = ApprovedPos + gridEXRow.Cells[3].Text + ",";
				}
				ApprovedPos = ApprovedPos.TrimEnd(',');
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFromPo.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtToPO.Text, string.Empty, TextCompare: false) == 0)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfo.SelectedItems, string.Empty, TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstSuppliers.SelectedItems, string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Value required");
				return;
			}
			string empty = string.Empty;
			string havingClause = string.Empty;
			empty = " AND Po_date >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' AND Po_date <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'";
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFromPo.Text, string.Empty, TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtToPO.Text, string.Empty, TextCompare: false) != 0))
			{
				havingClause = " having Sum(Product_Unit_Price * Po_Qty) >=" + Conversions.ToString(Convert.ToDecimal(txtFromPo.Text)) + " AND Sum(Product_Unit_Price * Po_Qty)<=" + Conversions.ToString(Convert.ToDecimal(txtToPO.Text)) + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfo.SelectedItems, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + " AND tblPurchaseOrders.Shop_Id in (" + lstShopInfo.SelectedIDs + ")";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstSuppliers.SelectedItems, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + " AND tblPurchaseOrders.supplier_Id in (" + lstSuppliers.SelectedIDs + ")";
			}
			object pOs = new PurchaseOrderDAL().GetPOs(empty, havingClause);
			DataColumn dataColumn = new DataColumn("View", typeof(string));
			dataColumn.DefaultValue = "View Detail";
			object instance = NewLateBinding.LateGet(pOs, null, "Columns", new object[0], null, null, null);
			object[] array = new object[1] { dataColumn };
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance, null, "Add", array, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataColumn = (DataColumn)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataColumn));
			}
			grdAllRecords.DataSource = RuntimeHelpers.GetObjectValue(pOs);
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: false) == 0 && pOs != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(pOs, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					TabApprovePO.SelectTab(TabPOs);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (grdAllRecords.GetDataRows().Length > 0)
		{
			if (grdAllRecords.GetCheckedRows().Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select any PO!");
				return false;
			}
			return true;
		}
		return false;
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

	private void frmApprovePO_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmApprovePO_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Approve PO");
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

	private void frmApprovePO_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			lstShopInfo.ConfigureControl();
			lstSuppliers.ListItem.DisplayMember = "Supplier Name";
			lstSuppliers.ListItem.ValueMember = "Supplier ID";
			lstSuppliers.ListItem.DataSource = new SupplierDAL().GetAll();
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

	private void BtnLoad_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnApprove_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				return;
			}
			POApprovalLimit = new PurchaseOrderDAL().GetPOLimit(ModUtlVariables.gObjUserInfo.UserID);
			FillModel();
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdatePO"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes || !new PurchaseOrderDAL().UpdatePOStatus(mobjModel))
			{
				return;
			}
			if (ModUtlVariables.gblnShowAfterUpdateMessages)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UnApprovedPos, string.Empty, TextCompare: false) != 0)
				{
					string[] array = UnApprovedPos.Split(',');
					string text = "Following POs are not approved because your PO Approval Limit has been exceeded.  ";
					if (grdAllRecords.GetCheckedRows().Length == 1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Following PO is not approved because your PO Approval Limit has been exceeded.  " + UnApprovedPos);
					}
					else if (grdAllRecords.GetCheckedRows().Length == array.Length)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(text + "\nUnApproved POs:  " + UnApprovedPos);
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Approved POs:  " + ApprovedPos + "\n" + text + "\nUnApproved POs:  " + UnApprovedPos);
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdatePO"));
				}
			}
			GetAllRecords("After Approval");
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

	private void txtFromPo_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtFromPo.Text.Trim()))
			{
				txtFromPo.Text = "";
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

	private void txtToPO_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtToPO.Text.Trim()))
			{
				txtToPO.Text = "";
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

	private void BtnReject_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				return;
			}
			FillModelforRejectPO();
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgRejectPO"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				if (new PurchaseOrderDAL().RejectPO(mobjModel))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterRejectPO"));
				}
				GetAllRecords("After Approval");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 11)
			{
				MyProject.Forms.frmPODetailPopup.POID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[2].Value);
				MyProject.Forms.frmPODetailPopup.ShopID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[9].Value);
				MyProject.Forms.frmPODetailPopup.UserType = Conversions.ToString(grdAllRecords.GetRow().Cells[10].Value);
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmPODetailPopup, MyProject.Forms.frmPODetailPopup.Name);
				MyProject.Forms.frmPODetailPopup.ShowDialog();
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
