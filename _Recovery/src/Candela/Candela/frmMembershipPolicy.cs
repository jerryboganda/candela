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
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMembershipPolicy : Form, IGeneral
{
	private enum EnumGridgrpPolicy
	{
		GrpPolicyID,
		MemberTypeID,
		PolicyName,
		CashDisc,
		PointsPer,
		SwitchTo,
		SwitchAfterPoints,
		OnePointEqual,
		MinPointOfRed,
		NearToExpir,
		GrpName,
		SwitchToID
	}

	private enum EnumGridDetail
	{
		LineItemID,
		LineItemName,
		CashDiscount,
		Points,
		CashDisDuringSales,
		PointsDisDuringSales
	}

	private enum EnumBDPoints
	{
		GroupPolicyId,
		MemberType,
		Points,
		DoublePoints
	}

	private enum EnumTab
	{
		Tab1
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMemberBulkGen")]
	private TabControl _TabMemberBulkGen;

	[AccessedThroughProperty("TabPgMemberBulkGen")]
	private TabPage _TabPgMemberBulkGen;

	[AccessedThroughProperty("grdResult")]
	private GroupBox _grdResult;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("txtpolicyname")]
	private TextBox _txtpolicyname;

	[AccessedThroughProperty("lblpolicyname")]
	private Label _lblpolicyname;

	[AccessedThroughProperty("txtMinimumPoints")]
	private TextBox _txtMinimumPoints;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("ddlgrpname")]
	private ComboBox _ddlgrpname;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdLineItems")]
	private GridEX _grdLineItems;

	[AccessedThroughProperty("txtPointPrice")]
	private TextBox _txtPointPrice;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerType")]
	private ToolStripMenuItem _btnCustomerType;

	[AccessedThroughProperty("TbBirthDayPolicy")]
	private TabPage _TbBirthDayPolicy;

	[AccessedThroughProperty("lblMemberType")]
	private Label _lblMemberType;

	[AccessedThroughProperty("lblBPoints")]
	private Label _lblBPoints;

	[AccessedThroughProperty("txtBPoints")]
	private TextBox _txtBPoints;

	[AccessedThroughProperty("cboMemberType")]
	private ComboBox _cboMemberType;

	[AccessedThroughProperty("chkDoubleLoyalPoints")]
	private CheckBox _chkDoubleLoyalPoints;

	[AccessedThroughProperty("lblBirthdayLoyalPointsChk")]
	private Label _lblBirthdayLoyalPointsChk;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAllBirthdayRecords")]
	private GridEX _grdAllBirthdayRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	private NameValueCollection mobjControlList;

	private MembershipPolicyModel mobjModel;

	private int intPkId;

	private int intBDId;

	private bool isvalidateForBD;

	internal virtual TabControl TabMemberBulkGen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemberBulkGen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabMemberBulkGen_Click;
			if (_TabMemberBulkGen != null)
			{
				_TabMemberBulkGen.Click -= value2;
			}
			_TabMemberBulkGen = value;
			if (_TabMemberBulkGen != null)
			{
				_TabMemberBulkGen.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgMemberBulkGen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMemberBulkGen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMemberBulkGen = value;
		}
	}

	internal virtual GroupBox grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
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

	internal virtual TextBox txtpolicyname
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtpolicyname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtpolicyname = value;
		}
	}

	internal virtual Label lblpolicyname
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblpolicyname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblpolicyname = value;
		}
	}

	internal virtual TextBox txtMinimumPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMinimumPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMinimumPoints = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual ComboBox ddlgrpname
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlgrpname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlgrpname = value;
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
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

	internal virtual GridEX grdLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdLineItems = value;
		}
	}

	internal virtual TextBox txtPointPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPointPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPointPrice = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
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

	internal virtual TabPage TbBirthDayPolicy
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbBirthDayPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbBirthDayPolicy = value;
		}
	}

	internal virtual Label lblMemberType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemberType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemberType = value;
		}
	}

	internal virtual Label lblBPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBPoints = value;
		}
	}

	internal virtual TextBox txtBPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBPoints = value;
		}
	}

	internal virtual ComboBox cboMemberType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboMemberType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboMemberType = value;
		}
	}

	internal virtual CheckBox chkDoubleLoyalPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDoubleLoyalPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDoubleLoyalPoints = value;
		}
	}

	internal virtual Label lblBirthdayLoyalPointsChk
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBirthdayLoyalPointsChk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBirthdayLoyalPointsChk = value;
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

	internal virtual GridEX grdAllBirthdayRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllBirthdayRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdAllBirthdayRecords_SelectionChanged;
			if (_grdAllBirthdayRecords != null)
			{
				_grdAllBirthdayRecords.SelectionChanged -= value2;
			}
			_grdAllBirthdayRecords = value;
			if (_grdAllBirthdayRecords != null)
			{
				_grdAllBirthdayRecords.SelectionChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	public frmMembershipPolicy()
	{
		base.FormClosing += frmMembershipPolicy_FormClosing;
		base.KeyDown += frmMembershipPolicy_KeyDown;
		base.Load += frmMembershipPolicy_Load;
		__ENCAddToList(this);
		isvalidateForBD = false;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabMemberBulkGen = new System.Windows.Forms.TabControl();
		this.TabPgMemberBulkGen = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdLineItems = new Janus.Windows.GridEX.GridEX();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtPointPrice = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtpolicyname = new System.Windows.Forms.TextBox();
		this.lblpolicyname = new System.Windows.Forms.Label();
		this.txtMinimumPoints = new System.Windows.Forms.TextBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.ddlgrpname = new System.Windows.Forms.ComboBox();
		this.TbBirthDayPolicy = new System.Windows.Forms.TabPage();
		this.lblMemberType = new System.Windows.Forms.Label();
		this.lblBPoints = new System.Windows.Forms.Label();
		this.txtBPoints = new System.Windows.Forms.TextBox();
		this.cboMemberType = new System.Windows.Forms.ComboBox();
		this.chkDoubleLoyalPoints = new System.Windows.Forms.CheckBox();
		this.lblBirthdayLoyalPointsChk = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdAllBirthdayRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerType = new System.Windows.Forms.ToolStripMenuItem();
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
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabMemberBulkGen.SuspendLayout();
		this.TabPgMemberBulkGen.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).BeginInit();
		this.grdResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TbBirthDayPolicy.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllBirthdayRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabMemberBulkGen.Controls.Add(this.TabPgMemberBulkGen);
		this.TabMemberBulkGen.Controls.Add(this.TbBirthDayPolicy);
		System.Windows.Forms.TabControl tabMemberBulkGen = this.TabMemberBulkGen;
		System.Drawing.Point location = new System.Drawing.Point(2, -3);
		tabMemberBulkGen.Location = location;
		System.Windows.Forms.TabControl tabMemberBulkGen2 = this.TabMemberBulkGen;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMemberBulkGen2.Margin = margin;
		this.TabMemberBulkGen.Name = "TabMemberBulkGen";
		System.Windows.Forms.TabControl tabMemberBulkGen3 = this.TabMemberBulkGen;
		location = new System.Drawing.Point(0, 0);
		tabMemberBulkGen3.Padding = location;
		this.TabMemberBulkGen.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberBulkGen4 = this.TabMemberBulkGen;
		System.Drawing.Size size = new System.Drawing.Size(1021, 542);
		tabMemberBulkGen4.Size = size;
		this.TabMemberBulkGen.TabIndex = 2;
		this.TabPgMemberBulkGen.Controls.Add(this.GroupBox2);
		this.TabPgMemberBulkGen.Controls.Add(this.grdResult);
		this.TabPgMemberBulkGen.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgMemberBulkGen = this.TabPgMemberBulkGen;
		location = new System.Drawing.Point(4, 22);
		tabPgMemberBulkGen.Location = location;
		System.Windows.Forms.TabPage tabPgMemberBulkGen2 = this.TabPgMemberBulkGen;
		margin = new System.Windows.Forms.Padding(0);
		tabPgMemberBulkGen2.Margin = margin;
		this.TabPgMemberBulkGen.Name = "TabPgMemberBulkGen";
		System.Windows.Forms.TabPage tabPgMemberBulkGen3 = this.TabPgMemberBulkGen;
		size = new System.Drawing.Size(1013, 516);
		tabPgMemberBulkGen3.Size = size;
		this.TabPgMemberBulkGen.TabIndex = 0;
		this.TabPgMemberBulkGen.Text = "Group Policy";
		this.TabPgMemberBulkGen.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdLineItems);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(436, 4);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(573, 254);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdLineItems.DesignTimeLayout = gridEXLayout;
		this.grdLineItems.EmptyRows = true;
		this.grdLineItems.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdLineItems.GroupByBoxVisible = false;
		this.grdLineItems.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdLineItems;
		location = new System.Drawing.Point(3, 13);
		gridEX.Location = location;
		this.grdLineItems.Name = "grdLineItems";
		this.grdLineItems.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdLineItems;
		size = new System.Drawing.Size(564, 235);
		gridEX2.Size = size;
		this.grdLineItems.TabIndex = 0;
		this.grdLineItems.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdResult.Controls.Add(this.grdAllRecords);
		this.grdResult.Controls.Add(this.UiCtrlGridBar1);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grdResult;
		location = new System.Drawing.Point(6, 259);
		groupBox3.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox4 = this.grdResult;
		size = new System.Drawing.Size(1004, 254);
		groupBox4.Size = size;
		this.grdResult.TabIndex = 1;
		this.grdResult.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout2;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 43);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(995, 205);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.txtPointPrice);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.txtpolicyname);
		this.GroupBox1.Controls.Add(this.lblpolicyname);
		this.GroupBox1.Controls.Add(this.txtMinimumPoints);
		this.GroupBox1.Controls.Add(this.lblShop);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.ddlgrpname);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 4);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(425, 254);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtPointPrice;
		location = new System.Drawing.Point(141, 126);
		textBox.Location = location;
		this.txtPointPrice.MaxLength = 8;
		this.txtPointPrice.Name = "txtPointPrice";
		System.Windows.Forms.TextBox textBox2 = this.txtPointPrice;
		size = new System.Drawing.Size(138, 20);
		textBox2.Size = size;
		this.txtPointPrice.TabIndex = 27;
		this.txtPointPrice.Tag = "IsRequired";
		this.txtPointPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label9;
		location = new System.Drawing.Point(18, 129);
		label.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label2 = this.Label9;
		size = new System.Drawing.Size(117, 35);
		label2.Size = size;
		this.Label9.TabIndex = 28;
		this.Label9.Text = "1 Point Price";
		System.Windows.Forms.TextBox textBox3 = this.txtpolicyname;
		location = new System.Drawing.Point(141, 18);
		textBox3.Location = location;
		this.txtpolicyname.MaxLength = 300;
		this.txtpolicyname.Multiline = true;
		this.txtpolicyname.Name = "txtpolicyname";
		System.Windows.Forms.TextBox textBox4 = this.txtpolicyname;
		size = new System.Drawing.Size(274, 28);
		textBox4.Size = size;
		this.txtpolicyname.TabIndex = 1;
		this.txtpolicyname.Tag = "IsRequired";
		this.lblpolicyname.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblpolicyname;
		location = new System.Drawing.Point(15, 25);
		label3.Location = location;
		this.lblpolicyname.Name = "lblpolicyname";
		System.Windows.Forms.Label label4 = this.lblpolicyname;
		size = new System.Drawing.Size(92, 15);
		label4.Size = size;
		this.lblpolicyname.TabIndex = 26;
		this.lblpolicyname.Text = "Policy Name";
		System.Windows.Forms.TextBox textBox5 = this.txtMinimumPoints;
		location = new System.Drawing.Point(141, 93);
		textBox5.Location = location;
		this.txtMinimumPoints.MaxLength = 8;
		this.txtMinimumPoints.Name = "txtMinimumPoints";
		System.Windows.Forms.TextBox textBox6 = this.txtMinimumPoints;
		size = new System.Drawing.Size(138, 20);
		textBox6.Size = size;
		this.txtMinimumPoints.TabIndex = 8;
		this.txtMinimumPoints.Tag = "IsRequired";
		this.txtMinimumPoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblShop;
		location = new System.Drawing.Point(15, 59);
		label5.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label6 = this.lblShop;
		size = new System.Drawing.Size(92, 15);
		label6.Size = size;
		this.lblShop.TabIndex = 0;
		this.lblShop.Text = "Group Name";
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(18, 88);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(117, 30);
		label8.Size = size;
		this.Label6.TabIndex = 16;
		this.Label6.Text = "Minimum Points \r\nOf Redemption\r\n";
		this.ddlgrpname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlgrpname.FormattingEnabled = true;
		this.ddlgrpname.Items.AddRange(new object[3] { "Silver", "Gold", "Platinum" });
		System.Windows.Forms.ComboBox comboBox = this.ddlgrpname;
		location = new System.Drawing.Point(141, 59);
		comboBox.Location = location;
		this.ddlgrpname.Name = "ddlgrpname";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlgrpname;
		size = new System.Drawing.Size(138, 21);
		comboBox2.Size = size;
		this.ddlgrpname.TabIndex = 2;
		this.ddlgrpname.Tag = "IsRequired";
		this.TbBirthDayPolicy.Controls.Add(this.lblMemberType);
		this.TbBirthDayPolicy.Controls.Add(this.lblBPoints);
		this.TbBirthDayPolicy.Controls.Add(this.txtBPoints);
		this.TbBirthDayPolicy.Controls.Add(this.cboMemberType);
		this.TbBirthDayPolicy.Controls.Add(this.chkDoubleLoyalPoints);
		this.TbBirthDayPolicy.Controls.Add(this.lblBirthdayLoyalPointsChk);
		this.TbBirthDayPolicy.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tbBirthDayPolicy = this.TbBirthDayPolicy;
		location = new System.Drawing.Point(4, 22);
		tbBirthDayPolicy.Location = location;
		this.TbBirthDayPolicy.Name = "TbBirthDayPolicy";
		System.Windows.Forms.TabPage tbBirthDayPolicy2 = this.TbBirthDayPolicy;
		size = new System.Drawing.Size(1013, 516);
		tbBirthDayPolicy2.Size = size;
		this.TbBirthDayPolicy.TabIndex = 1;
		this.TbBirthDayPolicy.Text = "Birthday Policy";
		this.TbBirthDayPolicy.UseVisualStyleBackColor = true;
		this.lblMemberType.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblMemberType;
		location = new System.Drawing.Point(24, 63);
		label9.Location = location;
		this.lblMemberType.Name = "lblMemberType";
		System.Windows.Forms.Label label10 = this.lblMemberType;
		size = new System.Drawing.Size(72, 13);
		label10.Size = size;
		this.lblMemberType.TabIndex = 9;
		this.lblMemberType.Text = "Member Type";
		this.lblBPoints.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblBPoints;
		location = new System.Drawing.Point(24, 104);
		label11.Location = location;
		this.lblBPoints.Name = "lblBPoints";
		System.Windows.Forms.Label label12 = this.lblBPoints;
		size = new System.Drawing.Size(77, 13);
		label12.Size = size;
		this.lblBPoints.TabIndex = 8;
		this.lblBPoints.Text = "Birthday Points";
		System.Windows.Forms.TextBox textBox7 = this.txtBPoints;
		location = new System.Drawing.Point(118, 97);
		textBox7.Location = location;
		this.txtBPoints.MaxLength = 8;
		this.txtBPoints.Name = "txtBPoints";
		System.Windows.Forms.TextBox textBox8 = this.txtBPoints;
		size = new System.Drawing.Size(229, 20);
		textBox8.Size = size;
		this.txtBPoints.TabIndex = 7;
		this.txtBPoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.cboMemberType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboMemberType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboMemberType;
		location = new System.Drawing.Point(118, 60);
		comboBox3.Location = location;
		this.cboMemberType.Name = "cboMemberType";
		System.Windows.Forms.ComboBox comboBox4 = this.cboMemberType;
		size = new System.Drawing.Size(229, 21);
		comboBox4.Size = size;
		this.cboMemberType.TabIndex = 5;
		this.chkDoubleLoyalPoints.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDoubleLoyalPoints;
		location = new System.Drawing.Point(332, 22);
		checkBox.Location = location;
		this.chkDoubleLoyalPoints.Name = "chkDoubleLoyalPoints";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDoubleLoyalPoints;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkDoubleLoyalPoints.TabIndex = 4;
		this.chkDoubleLoyalPoints.UseVisualStyleBackColor = true;
		this.lblBirthdayLoyalPointsChk.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblBirthdayLoyalPointsChk;
		location = new System.Drawing.Point(24, 22);
		label13.Location = location;
		this.lblBirthdayLoyalPointsChk.Name = "lblBirthdayLoyalPointsChk";
		System.Windows.Forms.Label label14 = this.lblBirthdayLoyalPointsChk;
		size = new System.Drawing.Size(217, 13);
		label14.Size = size;
		this.lblBirthdayLoyalPointsChk.TabIndex = 3;
		this.lblBirthdayLoyalPointsChk.Text = "Double Loyalty Points During Birthday Month";
		this.GroupBox3.Controls.Add(this.grdAllBirthdayRecords);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(6, 259);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1004, 254);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.grdAllBirthdayRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout3.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllBirthdayRecords.DesignTimeLayout = gridEXLayout3;
		this.grdAllBirthdayRecords.EmptyRows = true;
		this.grdAllBirthdayRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllBirthdayRecords.GroupByBoxVisible = false;
		this.grdAllBirthdayRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllBirthdayRecords;
		location = new System.Drawing.Point(3, 43);
		gridEX5.Location = location;
		this.grdAllBirthdayRecords.Name = "grdAllBirthdayRecords";
		this.grdAllBirthdayRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllBirthdayRecords;
		size = new System.Drawing.Size(995, 205);
		gridEX6.Size = size;
		this.grdAllBirthdayRecords.TabIndex = 0;
		this.grdAllBirthdayRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllBirthdayRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		location = new System.Drawing.Point(6, 542);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1016, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(678, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnCustomerType });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerType.Name = "btnCustomerType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerType;
		size = new System.Drawing.Size(153, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerType.Text = "Customer Type";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 12);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 12);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllBirthdayRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberBulkGen);
		this.KeyPreview = true;
		this.Name = "frmMembershipPolicy";
		this.Text = "Membership Policy";
		this.TabMemberBulkGen.ResumeLayout(false);
		this.TabPgMemberBulkGen.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).EndInit();
		this.grdResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TbBirthDayPolicy.ResumeLayout(false);
		this.TbBirthDayPolicy.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllBirthdayRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmMembershipPolicy_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmMembershipPolicy_KeyDown(object sender, KeyEventArgs e)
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
				if (TabMemberBulkGen.SelectedIndex == 0)
				{
					if (btnCancel.Enabled)
					{
						grdAllRecords_SelectionChanged(null, null);
					}
				}
				else if (btnCancel.Enabled)
				{
					grdAllBirthdayRecords_SelectionChanged(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Membership Policy");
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

	private void frmMembershipPolicy_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetButtonImages();
			GetAllRecords();
			ReSetControls();
			GetAllRecords("BDPoints");
			ReSetControls("BDPoints");
			grdAllBirthdayRecords.Enabled = false;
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
				ReSetControls("BDPoints");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if (TabMemberBulkGen.SelectedIndex == 0)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
				else
				{
					grdAllBirthdayRecords_SelectionChanged(null, null);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update1();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable.Columns.Count == 0)
			{
				return;
			}
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow() != null && grdAllRecords.RowCount != 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				ddlgrpname.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), " ", grdAllRecords.GetValue(10).ToString()));
				txtMinimumPoints.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
				txtPointPrice.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
				txtpolicyname.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
				grdLineItems.DataSource = new MembershipPolicyDal().GetGroupPolicyDetail(intPkId);
				grdLineItems.RetrieveStructure();
				ApplyLineItemGridSettings();
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	protected virtual void Finalize()
	{
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].Caption = "Policy Name";
			grdAllRecords.RootTable.Columns[2].Width = 300;
			grdAllRecords.RootTable.Columns[10].Caption = "Group Name";
			grdAllRecords.RootTable.Columns[10].Width = 200;
			grdAllRecords.RootTable.Columns[3].Caption = "Cash Discount";
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = "#########." + new string('0', 2);
			grdAllRecords.RootTable.Columns[4].Caption = "points%";
			grdAllRecords.RootTable.Columns[4].Width = 70;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].Caption = "Valid For Switch To";
			grdAllRecords.RootTable.Columns[5].Width = 130;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Caption = "After Points";
			grdAllRecords.RootTable.Columns[6].Width = 70;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].Caption = "1 Point Price";
			grdAllRecords.RootTable.Columns[7].Width = 90;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = "#########." + new string('0', 2);
			grdAllRecords.RootTable.Columns[4].FormatString = "#########." + new string('0', 2);
			grdAllRecords.RootTable.Columns[8].Caption = "Min Points Of Red";
			grdAllRecords.RootTable.Columns[8].Width = 150;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].Caption = "Near To Expire";
			grdAllRecords.RootTable.Columns[9].Width = 70;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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

	public void ApplyGridSettingsBDPoints(string Condition = "")
	{
		grdAllBirthdayRecords.RootTable.Columns[0].Visible = false;
		grdAllBirthdayRecords.RootTable.Columns[2].FormatString = "";
		grdAllBirthdayRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
		grdAllBirthdayRecords.RootTable.Columns[2].Width = 200;
		grdAllBirthdayRecords.RootTable.Columns[1].Width = 200;
		grdAllBirthdayRecords.RootTable.Columns[3].Width = 200;
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (TabMemberBulkGen.SelectedIndex == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
					grdAllRecords.Enabled = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					if (mobjControlList["btnSave"] == null)
					{
						btnSave.Enabled = false;
					}
					else
					{
						btnSave.Enabled = true;
					}
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = true;
					SetNavigationButtons(Mode);
					grdAllRecords.Enabled = false;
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
					grdAllRecords.Enabled = true;
					grdAllRecords.Focus();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllBirthdayRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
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
				grdAllBirthdayRecords.Enabled = true;
				grdAllBirthdayRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllBirthdayRecords.Enabled = true;
				grdAllBirthdayRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabMemberBulkGen.SelectedIndex == 0)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
					{
						DialogResult dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
						if (dialogResult == DialogResult.Yes)
						{
							Cursor = Cursors.WaitCursor;
							if (new MembershipPolicyDal().Deleted(mobjModel))
							{
								int num = grdAllRecords.Row;
								GetAllRecords();
								grdAllRecords_SelectionChanged(null, null);
								if (num > grdAllRecords.RowCount - 1)
								{
									num = grdAllRecords.RowCount - 1;
								}
								if (num >= 0)
								{
									grdAllRecords.Row = num;
								}
							}
						}
					}
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult2 == DialogResult.Yes && new MembershipPolicyDal().DeleteBDPoints(mobjModel))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
						GetAllRecords("BDPoints");
						grdAllBirthdayRecords_SelectionChanged(null, null);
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
			finally
			{
				Cursor = Cursors.Arrow;
			}
			bool result = default(bool);
			return result;
		}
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
			DataTable dataTable = new MembershipPolicyDal().FillcOmbo();
			DataRow dataRow = dataTable.NewRow();
			dataRow["member_type_id"] = 0;
			dataRow["field_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			ddlgrpname.DisplayMember = "field_name";
			ddlgrpname.ValueMember = "member_type_id";
			ddlgrpname.DataSource = dataTable;
			DataTable dataTable2 = new DataTable();
			dataTable2 = dataTable.Copy();
			DataRow dataRow2 = dataTable2.NewRow();
			cboMemberType.DisplayMember = "field_name";
			cboMemberType.ValueMember = "member_type_id";
			cboMemberType.DataSource = dataTable2;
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

	/// <summary>
	///  CR # 5505
	///  </summary>
	/// <remarks></remarks>
	private void ApplyLineItemGridSettings()
	{
		try
		{
			grdLineItems.RootTable.Columns[0].Visible = false;
			grdLineItems.RootTable.Columns[2].FormatString = "n";
			grdLineItems.RootTable.Columns[3].FormatString = "n";
			grdLineItems.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdLineItems.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdLineItems.RootTable.Columns[1].Selectable = true;
			grdLineItems.RootTable.Columns[4].Width = 140;
			grdLineItems.RootTable.Columns[4].FormatString = "n";
			grdLineItems.RootTable.Columns[5].Width = 140;
			grdLineItems.RootTable.Columns[5].FormatString = "n";
			grdLineItems.RootTable.Columns[3].Width = 60;
			grdLineItems.RootTable.Columns[2].Width = 100;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdLineItems.Name, grdLineItems);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new MembershipPolicyModel();
			MembershipPolicyModel membershipPolicyModel = mobjModel;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BDPoints", TextCompare: false) == 0)
			{
				membershipPolicyModel.DoubleLoyaltyPoints = chkDoubleLoyalPoints.Checked;
				membershipPolicyModel.MemberType = cboMemberType.Text;
				membershipPolicyModel.BirthdayPoints = Conversions.ToInteger(txtBPoints.Text);
				membershipPolicyModel.BdMemberTypeID = Conversions.ToInteger(cboMemberType.SelectedValue);
				membershipPolicyModel.BirthdayID = intBDId;
			}
			else
			{
				membershipPolicyModel.membertypeid = Conversions.ToInteger(ddlgrpname.SelectedValue);
				membershipPolicyModel.policyID = intPkId;
				membershipPolicyModel.policyName = funFilterReserveText(txtpolicyname.Text);
				membershipPolicyModel.grpName = ddlgrpname.Text;
				membershipPolicyModel.onePointEqual = Conversions.ToDecimal(txtPointPrice.Text.Trim());
				membershipPolicyModel.dtLineItems = (DataTable)grdLineItems.DataSource;
				membershipPolicyModel.minPointredemtion = Conversions.ToDecimal(txtMinimumPoints.Text);
				membershipPolicyModel.ActivityLog.ShopID = -1;
				membershipPolicyModel.ActivityLog.ScreenTitle = TabMemberBulkGen.Text;
				membershipPolicyModel.ActivityLog.LogGroup = "HOActivities";
				membershipPolicyModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			membershipPolicyModel = null;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BDPoints", TextCompare: false) == 0)
			{
				DataTable allBDRecords = new MembershipPolicyDal().GetAllBDRecords();
				grdAllBirthdayRecords.DataSource = allBDRecords;
				grdAllBirthdayRecords.RetrieveStructure();
				ApplyGridSettingsBDPoints();
			}
			else
			{
				DataTable all = new MembershipPolicyDal().GetAll();
				grdAllRecords.DataSource = all;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (TabMemberBulkGen.SelectedIndex == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtpolicyname.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPolicyName"));
					txtpolicyname.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlgrpname.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGroupName"));
					ddlgrpname.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMinimumPoints.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMinPoints"));
					txtMinimumPoints.Focus();
					result = false;
					return result;
				}
				if (!Versioned.IsNumeric(txtMinimumPoints.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMinPointsText"));
					txtMinimumPoints.Text = "";
					txtMinimumPoints.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPointPrice.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPointPrice"));
					txtPointPrice.Focus();
					result = false;
					return result;
				}
				if (!Versioned.IsNumeric(txtPointPrice.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPointPriceText"));
					txtPointPrice.Text = "";
					txtPointPrice.Focus();
					result = false;
					return result;
				}
				FillModel();
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
					if (!new MembershipPolicyDal().IsValidCardType(mobjModel.membertypeid))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidPolicy"));
						result = false;
						return result;
					}
					break;
				case global::Utility.Utility.EnumDataMode.Edit:
					if (!new MembershipPolicyDal().IsValidCardType(mobjModel.membertypeid, mobjModel.policyID))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidPolicy"));
						result = false;
						return result;
					}
					break;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboMemberType.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBDPolicyName"));
					cboMemberType.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBPoints.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBDPoints"));
					txtBPoints.Focus();
					result = false;
					return result;
				}
				if (!Versioned.IsNumeric(txtBPoints.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBDPointsText"));
					txtBPoints.Text = "";
					txtBPoints.Focus();
					result = false;
					return result;
				}
				FillModel("BDPoints");
				if (isvalidateForBD)
				{
					switch (Mode)
					{
					case global::Utility.Utility.EnumDataMode.New:
						if (!new MembershipPolicyDal().IsValidCardTypeForBirthDay(mobjModel.BdMemberTypeID))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidBDPolicy"));
							result = false;
							return result;
						}
						break;
					case global::Utility.Utility.EnumDataMode.Edit:
						if (!new MembershipPolicyDal().IsValidCardTypeForBirthDay(mobjModel.BdMemberTypeID, mobjModel.BirthdayID))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidBDPolicy"));
							result = false;
							return result;
						}
						break;
					}
				}
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BDPoints", TextCompare: false) == 0)
			{
				intBDId = 0;
				chkDoubleLoyalPoints.CheckState = CheckState.Unchecked;
				cboMemberType.SelectedValue = 0;
				txtBPoints.Text = "";
			}
			else
			{
				ActiveControl = txtpolicyname;
				intPkId = 0;
				ddlgrpname.SelectedValue = 0;
				txtpolicyname.Text = "";
				txtMinimumPoints.Text = "";
				txtPointPrice.Text = string.Empty;
				grdLineItems.DataSource = new MembershipPolicyDal().GetGroupPolicyDetail(0);
				grdLineItems.RetrieveStructure();
				ApplyLineItemGridSettings();
				txtpolicyname.Focus();
			}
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (TabMemberBulkGen.SelectedIndex == 0)
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						if (new MembershipPolicyDal().Add(mobjModel))
						{
							GetAllRecords();
							ReSetControls();
						}
					}
				}
			}
			else
			{
				isvalidateForBD = true;
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult2 == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						if (new MembershipPolicyDal().AddBDPoints(mobjModel))
						{
							GetAllRecords("BDPoints");
							ReSetControls("BDPoints");
						}
					}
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
		finally
		{
			Cursor = Cursors.Arrow;
		}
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
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
		checked
		{
			try
			{
				if (TabMemberBulkGen.SelectedIndex == 0)
				{
					if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
					{
						DialogResult dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.Yes)
						{
							Cursor = Cursors.WaitCursor;
							if (new MembershipPolicyDal().Update(mobjModel))
							{
								GetAllRecords();
								short num = (short)(grdAllRecords.RowCount - 1);
								short num2 = 0;
								while (true)
								{
									short num3 = num2;
									short num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.policyID, TextCompare: false))
									{
										grdAllRecords.Row = num2;
										break;
									}
									num2 = (short)unchecked(num2 + 1);
								}
								grdAllRecords_SelectionChanged(null, null);
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult2 == DialogResult.Yes && new MembershipPolicyDal().UpdateBDPoints(mobjModel))
					{
						GetAllRecords("BDPoints");
						short num5 = (short)(grdAllBirthdayRecords.RowCount - 1);
						short num6 = 0;
						while (true)
						{
							short num7 = num6;
							short num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllBirthdayRecords.GetRow(num6).Cells[0].Value, mobjModel.BirthdayID, TextCompare: false))
							{
								grdAllBirthdayRecords.Row = num6;
								break;
							}
							num6 = (short)unchecked(num6 + 1);
						}
						grdAllBirthdayRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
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
			finally
			{
				Cursor = Cursors.Arrow;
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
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
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllBirthdayRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllBirthdayRecords.RootTable.Columns.Count == 0)
			{
				return;
			}
			if (((DataTable)grdAllBirthdayRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls("BDPoints");
			}
			else
			{
				if (grdAllBirthdayRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllBirthdayRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllBirthdayRecords.Row = checked(grdAllBirthdayRecords.Row - 1);
					return;
				}
				if (grdAllBirthdayRecords.GetRow() != null && grdAllBirthdayRecords.RowCount != 0 && grdAllBirthdayRecords.GetRow().RowType != RowType.FilterRow)
				{
					intBDId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllBirthdayRecords.GetValue(0).ToString()), " ", grdAllBirthdayRecords.GetValue(0).ToString()));
					cboMemberType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllBirthdayRecords.GetValue(1).ToString()), " ", grdAllBirthdayRecords.GetValue(1).ToString()));
					txtBPoints.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllBirthdayRecords.GetValue(2).ToString()), " ", grdAllBirthdayRecords.GetValue(2).ToString()));
					chkDoubleLoyalPoints.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllBirthdayRecords.GetValue(3))), "False", RuntimeHelpers.GetObjectValue(grdAllBirthdayRecords.GetValue(3))));
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void TabMemberBulkGen_Click(object sender, EventArgs e)
	{
		if (TabMemberBulkGen.SelectedIndex == 0)
		{
			btnSave.Enabled = true;
			btnCancel.Enabled = true;
			btnUpdate.Enabled = false;
			btnNew.Enabled = false;
			btnDelete.Enabled = false;
			return;
		}
		cboMemberType.SelectedIndex = 0;
		btnSave.Enabled = true;
		btnCancel.Enabled = true;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnDelete.Enabled = false;
		txtpolicyname.Text = "";
		ddlgrpname.SelectedIndex = 0;
		txtMinimumPoints.Text = "";
		txtPointPrice.Text = "";
		chkDoubleLoyalPoints.CheckState = CheckState.Unchecked;
		cboMemberType.SelectedIndex = 0;
		txtBPoints.Text = "";
	}
}
