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
public class frmDefLineItem : Form, IGeneral
{
	private enum EnumGridLineItems
	{
		LineItemID,
		LineItemName,
		LineItemCode,
		ProductCode,
		SortOrder,
		Comments,
		ISReadOnly,
		GLAccountID,
		GLAccountCode,
		GLAccountTitle,
		WithSizeAndColor,
		IsOneloadlineItem,
		IsAllowDecimal,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		IsJewelleryDepertment,
		IsServiceLineItem
	}

	private enum EnumGridPOS
	{
		POSID,
		POSName,
		SelectPOS
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("TabPgLineItems")]
	private TabPage _TabPgLineItems;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("TabLineItems")]
	private TabControl _TabLineItems;

	[AccessedThroughProperty("UiCtrlGLAccount1")]
	private uiCtrlGLAccount _UiCtrlGLAccount1;

	[AccessedThroughProperty("lblGLShopAc")]
	private Label _lblGLShopAc;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkWithSizeColor")]
	private CheckBox _chkWithSizeColor;

	[AccessedThroughProperty("grdPOSbasedlineitems")]
	private GridEX _grdPOSbasedlineitems;

	[AccessedThroughProperty("lblPos")]
	private Label _lblPos;

	[AccessedThroughProperty("chkConfigOneLoad")]
	private CheckBox _chkConfigOneLoad;

	[AccessedThroughProperty("chkAllowDecimal")]
	private CheckBox _chkAllowDecimal;

	[AccessedThroughProperty("ChkJewelleryDepartment")]
	private CheckBox _ChkJewelleryDepartment;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnSize")]
	private ToolStripMenuItem _btnSize;

	[AccessedThroughProperty("btnColor")]
	private ToolStripMenuItem _btnColor;

	[AccessedThroughProperty("chkIsServiceLineItem")]
	private CheckBox _chkIsServiceLineItem;

	private NameValueCollection mobjControlList;

	private LineItem mobjModel;

	private int intPkId;

	private string str;

	private string strIsGLIntegrated;

	private bool IsLineItemWiseIntegrate;

	private bool strPOSLineItem_in_Personal;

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

	internal virtual TabPage TabPgLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgLineItems = value;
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
			EventHandler value2 = GroupBox3_Enter;
			if (_GroupBox3 != null)
			{
				_GroupBox3.Enter -= value2;
			}
			_GroupBox3 = value;
			if (_GroupBox3 != null)
			{
				_GroupBox3.Enter += value2;
			}
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtCode_Validating;
			if (_txtCode != null)
			{
				_txtCode.Validating -= value2;
			}
			_txtCode = value;
			if (_txtCode != null)
			{
				_txtCode.Validating += value2;
			}
		}
	}

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSortOrder = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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

	internal virtual TabControl TabLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabLineItems = value;
		}
	}

	internal virtual uiCtrlGLAccount UiCtrlGLAccount1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGLAccount1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGLAccount1 = value;
		}
	}

	internal virtual Label lblGLShopAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLShopAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLShopAc = value;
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

	internal virtual CheckBox chkWithSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWithSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkWithSizeColor_CheckedChanged;
			if (_chkWithSizeColor != null)
			{
				_chkWithSizeColor.CheckedChanged -= value2;
			}
			_chkWithSizeColor = value;
			if (_chkWithSizeColor != null)
			{
				_chkWithSizeColor.CheckedChanged += value2;
			}
		}
	}

	internal virtual GridEX grdPOSbasedlineitems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPOSbasedlineitems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPOSbasedlineitems = value;
		}
	}

	internal virtual Label lblPos
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPos = value;
		}
	}

	internal virtual CheckBox chkConfigOneLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkConfigOneLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkConfigOneLoad_CheckedChanged;
			if (_chkConfigOneLoad != null)
			{
				_chkConfigOneLoad.CheckedChanged -= value2;
			}
			_chkConfigOneLoad = value;
			if (_chkConfigOneLoad != null)
			{
				_chkConfigOneLoad.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkAllowDecimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowDecimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowDecimal = value;
		}
	}

	internal virtual CheckBox ChkJewelleryDepartment
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkJewelleryDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkJewelleryDepartment = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnDefProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefProducts_Click;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click -= value2;
			}
			_btnDefProducts = value;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSize_Click;
			if (_btnSize != null)
			{
				_btnSize.Click -= value2;
			}
			_btnSize = value;
			if (_btnSize != null)
			{
				_btnSize.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnColor_Click;
			if (_btnColor != null)
			{
				_btnColor.Click -= value2;
			}
			_btnColor = value;
			if (_btnColor != null)
			{
				_btnColor.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkIsServiceLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsServiceLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsServiceLineItem = value;
		}
	}

	public frmDefLineItem()
	{
		base.KeyDown += frmDefLineItem_KeyDown;
		base.Load += frmDefLineItem_Load;
		base.FormClosing += frmDefLineItem_FormClosing;
		base.Activated += frmDefLineItem_Activated;
		__ENCAddToList(this);
		IsLineItemWiseIntegrate = false;
		strPOSLineItem_in_Personal = false;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDefLineItem));
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnCancel = new System.Windows.Forms.Button();
		this.TabPgLineItems = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkIsServiceLineItem = new System.Windows.Forms.CheckBox();
		this.ChkJewelleryDepartment = new System.Windows.Forms.CheckBox();
		this.chkAllowDecimal = new System.Windows.Forms.CheckBox();
		this.lblPos = new System.Windows.Forms.Label();
		this.grdPOSbasedlineitems = new Janus.Windows.GridEX.GridEX();
		this.chkConfigOneLoad = new System.Windows.Forms.CheckBox();
		this.chkWithSizeColor = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblGLShopAc = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSize = new System.Windows.Forms.ToolStripMenuItem();
		this.btnColor = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.TabLineItems = new System.Windows.Forms.TabControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGLAccount1 = new Candela.uiCtrlGLAccount();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgLineItems.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPOSbasedlineitems).BeginInit();
		this.ToolStrip1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.TabLineItems.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnLast;
		System.Drawing.Point location = new System.Drawing.Point(174, 0);
		button.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button2 = this.btnLast;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button3.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button4 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button5.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button6 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 243);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 281);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 9;
		this.GroupBox1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 44);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(997, 234);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.TabPgLineItems.Controls.Add(this.GroupBox1);
		this.TabPgLineItems.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgLineItems = this.TabPgLineItems;
		location = new System.Drawing.Point(4, 22);
		tabPgLineItems.Location = location;
		System.Windows.Forms.TabPage tabPgLineItems2 = this.TabPgLineItems;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgLineItems2.Margin = margin;
		this.TabPgLineItems.Name = "TabPgLineItems";
		System.Windows.Forms.TabPage tabPgLineItems3 = this.TabPgLineItems;
		size = new System.Drawing.Size(1020, 528);
		tabPgLineItems3.Size = size;
		this.TabPgLineItems.TabIndex = 0;
		this.TabPgLineItems.Text = "Line Item";
		this.TabPgLineItems.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.chkIsServiceLineItem);
		this.GroupBox3.Controls.Add(this.ChkJewelleryDepartment);
		this.GroupBox3.Controls.Add(this.chkAllowDecimal);
		this.GroupBox3.Controls.Add(this.lblPos);
		this.GroupBox3.Controls.Add(this.grdPOSbasedlineitems);
		this.GroupBox3.Controls.Add(this.chkConfigOneLoad);
		this.GroupBox3.Controls.Add(this.chkWithSizeColor);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.UiCtrlGLAccount1);
		this.GroupBox3.Controls.Add(this.lblGLShopAc);
		this.GroupBox3.Controls.Add(this.lblCode);
		this.GroupBox3.Controls.Add(this.lblSortOrder);
		this.GroupBox3.Controls.Add(this.lblComments);
		this.GroupBox3.Controls.Add(this.txtCode);
		this.GroupBox3.Controls.Add(this.txtSortOrder);
		this.GroupBox3.Controls.Add(this.txtComments);
		this.GroupBox3.Controls.Add(this.txtName);
		this.GroupBox3.Controls.Add(this.lblName);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(3, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(1010, 234);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.chkIsServiceLineItem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIsServiceLineItem;
		location = new System.Drawing.Point(322, 120);
		checkBox.Location = location;
		this.chkIsServiceLineItem.Name = "chkIsServiceLineItem";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsServiceLineItem;
		size = new System.Drawing.Size(133, 17);
		checkBox2.Size = size;
		this.chkIsServiceLineItem.TabIndex = 25;
		this.chkIsServiceLineItem.Tag = "";
		this.chkIsServiceLineItem.Text = "Service Line Item";
		this.chkIsServiceLineItem.UseVisualStyleBackColor = true;
		this.ChkJewelleryDepartment.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkJewelleryDepartment = this.ChkJewelleryDepartment;
		location = new System.Drawing.Point(322, 97);
		chkJewelleryDepartment.Location = location;
		this.ChkJewelleryDepartment.Name = "ChkJewelleryDepartment";
		System.Windows.Forms.CheckBox chkJewelleryDepartment2 = this.ChkJewelleryDepartment;
		size = new System.Drawing.Size(133, 17);
		chkJewelleryDepartment2.Size = size;
		this.ChkJewelleryDepartment.TabIndex = 24;
		this.ChkJewelleryDepartment.Tag = "JewelleryDepartment";
		this.ChkJewelleryDepartment.Text = "Jewellery Department";
		this.ChkJewelleryDepartment.UseVisualStyleBackColor = true;
		this.ChkJewelleryDepartment.Visible = false;
		this.chkAllowDecimal.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkAllowDecimal.Checked = true;
		this.chkAllowDecimal.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkAllowDecimal;
		location = new System.Drawing.Point(322, 71);
		checkBox3.Location = location;
		this.chkAllowDecimal.Name = "chkAllowDecimal";
		System.Windows.Forms.CheckBox checkBox4 = this.chkAllowDecimal;
		size = new System.Drawing.Size(133, 20);
		checkBox4.Size = size;
		this.chkAllowDecimal.TabIndex = 23;
		this.chkAllowDecimal.Tag = "AllowDecimalForLineItem";
		this.chkAllowDecimal.Text = "Allow Decimal";
		this.chkAllowDecimal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblPos;
		location = new System.Drawing.Point(492, 18);
		label.Location = location;
		this.lblPos.Name = "lblPos";
		System.Windows.Forms.Label label2 = this.lblPos;
		size = new System.Drawing.Size(76, 15);
		label2.Size = size;
		this.lblPos.TabIndex = 22;
		this.lblPos.Text = "Select POS";
		gridEXLayout.LayoutString = resources.GetString("grdPOSbasedlineitems_DesignTimeLayout.LayoutString");
		this.grdPOSbasedlineitems.DesignTimeLayout = gridEXLayout;
		this.grdPOSbasedlineitems.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPOSbasedlineitems.EmptyRows = true;
		this.grdPOSbasedlineitems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdPOSbasedlineitems.GroupByBoxVisible = false;
		this.grdPOSbasedlineitems.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdPOSbasedlineitems;
		location = new System.Drawing.Point(493, 37);
		gridEX3.Location = location;
		this.grdPOSbasedlineitems.Name = "grdPOSbasedlineitems";
		this.grdPOSbasedlineitems.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdPOSbasedlineitems;
		size = new System.Drawing.Size(301, 190);
		gridEX4.Size = size;
		this.grdPOSbasedlineitems.TabIndex = 21;
		this.grdPOSbasedlineitems.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPOSbasedlineitems.Tag = "NotSearchScreen";
		this.grdPOSbasedlineitems.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.chkConfigOneLoad.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkConfigOneLoad;
		location = new System.Drawing.Point(322, 45);
		checkBox5.Location = location;
		this.chkConfigOneLoad.Name = "chkConfigOneLoad";
		System.Windows.Forms.CheckBox checkBox6 = this.chkConfigOneLoad;
		size = new System.Drawing.Size(133, 17);
		checkBox6.Size = size;
		this.chkConfigOneLoad.TabIndex = 20;
		this.chkConfigOneLoad.Text = "Talk Time Line Item";
		this.chkConfigOneLoad.UseVisualStyleBackColor = true;
		this.chkWithSizeColor.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkWithSizeColor;
		location = new System.Drawing.Point(322, 17);
		checkBox7.Location = location;
		this.chkWithSizeColor.Name = "chkWithSizeColor";
		System.Windows.Forms.CheckBox checkBox8 = this.chkWithSizeColor;
		size = new System.Drawing.Size(133, 17);
		checkBox8.Size = size;
		this.chkWithSizeColor.TabIndex = 20;
		this.chkWithSizeColor.Text = "With Size and Color";
		this.chkWithSizeColor.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(305, 204);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "Label1";
		System.Windows.Forms.Label label5 = this.lblGLShopAc;
		location = new System.Drawing.Point(7, 204);
		label5.Location = location;
		this.lblGLShopAc.Name = "lblGLShopAc";
		System.Windows.Forms.Label label6 = this.lblGLShopAc;
		size = new System.Drawing.Size(80, 15);
		label6.Size = size;
		this.lblGLShopAc.TabIndex = 17;
		this.lblGLShopAc.Text = "GL Shop";
		System.Windows.Forms.Label label7 = this.lblCode;
		location = new System.Drawing.Point(7, 45);
		label7.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label8 = this.lblCode;
		size = new System.Drawing.Size(80, 15);
		label8.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "Code";
		System.Windows.Forms.Label label9 = this.lblSortOrder;
		location = new System.Drawing.Point(7, 71);
		label9.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label10 = this.lblSortOrder;
		size = new System.Drawing.Size(80, 15);
		label10.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.Label label11 = this.lblComments;
		location = new System.Drawing.Point(7, 95);
		label11.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label12 = this.lblComments;
		size = new System.Drawing.Size(80, 15);
		label12.Size = size;
		this.lblComments.TabIndex = 8;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox = this.txtCode;
		location = new System.Drawing.Point(89, 42);
		textBox.Location = location;
		this.txtCode.MaxLength = 2;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtCode.TabIndex = 3;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtSortOrder;
		location = new System.Drawing.Point(89, 68);
		textBox3.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox4 = this.txtSortOrder;
		size = new System.Drawing.Size(103, 20);
		textBox4.Size = size;
		this.txtSortOrder.TabIndex = 4;
		System.Windows.Forms.TextBox textBox5 = this.txtComments;
		location = new System.Drawing.Point(89, 95);
		textBox5.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox6 = this.txtComments;
		size = new System.Drawing.Size(212, 95);
		textBox6.Size = size;
		this.txtComments.TabIndex = 5;
		System.Windows.Forms.TextBox textBox7 = this.txtName;
		location = new System.Drawing.Point(89, 17);
		textBox7.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox8 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(7, 20);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(80, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(680, 5);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 54;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnDefProducts, this.btnSize, this.btnColor });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnDefProducts;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnSize.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSize.Name = "btnSize";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnSize;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem2.Size = size;
		this.btnSize.Text = "Size Definition";
		this.btnColor.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnColor.Name = "btnColor";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnColor;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem3.Size = size;
		this.btnColor.Text = "Color Definition";
		this.Panel2.Controls.Add(this.ToolStrip1);
		this.Panel2.Controls.Add(this.btnFirst);
		this.Panel2.Controls.Add(this.btnPrevious);
		this.Panel2.Controls.Add(this.btnNext);
		this.Panel2.Controls.Add(this.btnLast);
		this.Panel2.Controls.Add(this.btnNew);
		this.Panel2.Controls.Add(this.btnSave);
		this.Panel2.Controls.Add(this.btnUpdate);
		this.Panel2.Controls.Add(this.btnDelete);
		this.Panel2.Controls.Add(this.btnCancel);
		this.Panel2.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel2;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel3 = this.Panel2;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel2.TabIndex = 10;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button13.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button14 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.TabLineItems.Controls.Add(this.TabPgLineItems);
		System.Windows.Forms.TabControl tabLineItems = this.TabLineItems;
		location = new System.Drawing.Point(0, 0);
		tabLineItems.Location = location;
		System.Windows.Forms.TabControl tabLineItems2 = this.TabLineItems;
		margin = new System.Windows.Forms.Padding(0);
		tabLineItems2.Margin = margin;
		this.TabLineItems.Name = "TabLineItems";
		System.Windows.Forms.TabControl tabLineItems3 = this.TabLineItems;
		location = new System.Drawing.Point(0, 0);
		tabLineItems3.Padding = location;
		this.TabLineItems.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabLineItems4 = this.TabLineItems;
		size = new System.Drawing.Size(1028, 554);
		tabLineItems4.Size = size;
		this.TabLineItems.TabIndex = 9;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(991, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlGLAccount1.AccountNameLabel = this.Label1;
		this.UiCtrlGLAccount1.GLAccountID = 0;
		Candela.uiCtrlGLAccount uiCtrlGLAccount2 = this.UiCtrlGLAccount1;
		location = new System.Drawing.Point(89, 201);
		uiCtrlGLAccount2.Location = location;
		this.UiCtrlGLAccount1.Name = "UiCtrlGLAccount1";
		this.UiCtrlGLAccount1.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount uiCtrlGLAccount3 = this.UiCtrlGLAccount1;
		size = new System.Drawing.Size(212, 20);
		uiCtrlGLAccount3.Size = size;
		this.UiCtrlGLAccount1.TabIndex = 18;
		this.UiCtrlGLAccount1.Tag = "";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 603);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.TabLineItems);
		this.KeyPreview = true;
		this.Name = "frmDefLineItem";
		this.ShowInTaskbar = false;
		this.Text = "Line Item";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgLineItems.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPOSbasedlineitems).EndInit();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.TabLineItems.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdAllRecords", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[1].Width = 200;
				grdAllRecords.RootTable.Columns[4].Width = 70;
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0)
				{
					string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal)
					{
						grdAllRecords.RootTable.Columns[5].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[5].Width = 500;
					}
				}
				grdAllRecords.RootTable.Columns[3].Caption = "Line Item Code";
				grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdPOSbasedlineitems", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0)
			{
				string value2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Conversions.ToDouble(value2) != 1.0) | strPOSLineItem_in_Personal)
				{
					grdPOSbasedlineitems.RootTable.Columns[0].FormatString = "";
					grdPOSbasedlineitems.RootTable.Columns[0].Visible = false;
					grdPOSbasedlineitems.RootTable.Columns[1].FormatString = "";
					grdPOSbasedlineitems.RootTable.Columns[1].Width = 150;
					grdPOSbasedlineitems.RootTable.Columns[2].Width = 80;
				}
			}
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[15].FormatString = "";
			grdAllRecords.RootTable.Columns[17].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new LineItemDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
				ProjectData.ClearProjectError();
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
			mobjModel = new LineItem();
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0 && ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal))
			{
				str = GetAllSelectedPOS().ToString();
			}
			LineItem lineItem = mobjModel;
			lineItem.LineItemID = intPkId;
			lineItem.LineItemName = txtName.Text.Trim();
			lineItem.LineItemCode = txtName.Text.Trim();
			lineItem.ProductCode = txtCode.Text.Trim();
			lineItem.SortOrder = Conversions.ToInteger(txtSortOrder.Text.Trim());
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0)
			{
				if ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal)
				{
					lineItem.Comments = str;
				}
				else
				{
					lineItem.Comments = txtComments.Text.Trim();
				}
			}
			else
			{
				lineItem.Comments = txtComments.Text.Trim();
			}
			lineItem.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			lineItem.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			lineItem.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			lineItem.EditedDate = CBOCollectionDAL.GetServerDateTime();
			lineItem.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			lineItem.ActivityLog.ScreenTitle = "Line Item Configuration";
			lineItem.ActivityLog.LogGroup = "Configuration -> Misc";
			lineItem.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			lineItem.WithSizeAndColor = chkWithSizeColor.Checked;
			lineItem.AllowDecimal = chkAllowDecimal.Checked;
			lineItem.isOneLoadLineItem = chkConfigOneLoad.Checked;
			lineItem.IsServiceLineItem = chkIsServiceLineItem.Checked;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strIsGLIntegrated, "1", TextCompare: false) == 0 && IsLineItemWiseIntegrate) ? true : false)
			{
				lineItem.GLAccountID = UiCtrlGLAccount1.GLAccountID;
			}
			lineItem.IsJewelleryDepertment = ChkJewelleryDepartment.Checked;
			lineItem = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
		{
			try
			{
				DataTable all = new LineItemDAL().GetAll();
				grdAllRecords.DataSource = all;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("grdAllRecords");
				ModUtlGlobalFunctions.AddLineItemListToHashTable();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "POSBasedLineItemGrid", TextCompare: false) == 0 && ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal))
		{
			DataTable dataTable = new DataTable();
			dataTable = new DAL.DALReports().GetDataTable("Select computer_id,computer_name as [POS Name], Convert(bit, 0) as [Select POS] from dbo.tblComputerList Where computer_type = 'POS' ");
			grdPOSbasedlineitems.DataSource = dataTable;
			grdPOSbasedlineitems.RetrieveStructure();
			ApplyGridSettings("grdPOSbasedlineitems");
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtSortOrder.Text = Conversions.ToString(0);
				}
				else
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtSortOrder.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtSortOrder.Focus();
						return false;
					}
					if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strIsGLIntegrated, "1", TextCompare: false) == 0) & IsLineItemWiseIntegrate) && UiCtrlGLAccount1.txtACCode.Text.Length == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLAccountValidation"));
						UiCtrlGLAccount1.txtACCode.Focus();
						return false;
					}
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new LineItemDAL().IsValidateForDelete(mobjModel);
			}
			new LineItemDAL().IsValidateForSave(mobjModel);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			chkIsServiceLineItem.Checked = false;
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			txtSortOrder.Text = Conversions.ToString(0);
			txtComments.Text = string.Empty;
			txtName.Focus();
			UiCtrlGLAccount1.txtACCode.Text = string.Empty;
			Label1.Text = string.Empty;
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			chkWithSizeColor.Enabled = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only"), "True", TextCompare: false) == 0, false, true));
			chkWithSizeColor.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only"), "True", TextCompare: false) == 0, false, true));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0 && ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal))
			{
				GetAllRecords("POSBasedLineItemGrid");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableLineItemBasedDecimalPointsinQty").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkAllowDecimal.Visible = true;
				chkAllowDecimal.Checked = false;
			}
			else
			{
				chkAllowDecimal.Checked = false;
				chkAllowDecimal.Visible = false;
			}
			chkConfigOneLoad.Checked = false;
			chkAllowDecimal.Checked = true;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			bool visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only"), "True", TextCompare: false) == 0, false, true));
			btnColor.Visible = visible;
			btnSize.Visible = visible;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new LineItemDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.LineItemID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						ReSetControls();
						ModUtlGlobalFunctions.AddSizeListToHashTable();
						ModUtlGlobalFunctions.AddCombinitionListToHashTable();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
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
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strIsGLIntegrated, "1", TextCompare: false) == 0 && IsLineItemWiseIntegrate) ? true : false)
			{
				lblGLShopAc.Visible = true;
				UiCtrlGLAccount1.Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
				Label1.Visible = true;
			}
			else
			{
				lblGLShopAc.Visible = false;
				UiCtrlGLAccount1.Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				Label1.Visible = false;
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new LineItemDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.LineItemID, TextCompare: false))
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDefLineItem_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
		txtName.Focus();
	}

	private void frmDefLineItem_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefLineItem_KeyDown(object sender, KeyEventArgs e)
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
					Update();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Line Item");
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

	private void frmDefLineItem_Load(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("PrintJewelleryCertificate")))
			{
				ChkJewelleryDepartment.Visible = true;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			strIsGLIntegrated = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), out IsLineItemWiseIntegrate);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
				string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POSBaseLineItem"), "f");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 5), Strings.Right(systemConfigurationValue, 5), TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(text, 1), "1", TextCompare: false) == 0)
				{
					strPOSLineItem_in_Personal = true;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				strPOSLineItem_in_Personal = false;
				ProjectData.ClearProjectError();
			}
			GetAllRecords();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0)
			{
				string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal)
				{
					txtComments.Visible = false;
					lblComments.Visible = false;
					grdPOSbasedlineitems.Visible = true;
					GetAllRecords("POSBasedLineItemGrid");
				}
				else
				{
					grdPOSbasedlineitems.Visible = false;
					lblPos.Visible = false;
				}
			}
			else
			{
				grdPOSbasedlineitems.Visible = false;
				lblPos.Visible = false;
			}
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("OneLoadUserName"), string.Empty, TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("OneLoadPassword"), string.Empty, TextCompare: false) != 0))
				{
					chkConfigOneLoad.Visible = true;
				}
				else
				{
					chkConfigOneLoad.Visible = false;
					CheckBox checkBox = chkAllowDecimal;
					Point location = new Point(322, 71);
					checkBox.Location = location;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
			ReSetControls();
			SetConfigurationBaseSetting();
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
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
				Update();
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
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
				{
					ReSetControls();
				}
				else
				{
					if (grdAllRecords.GetRow() == null)
					{
						return;
					}
					if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
					{
						grdAllRecords.Row -= 1;
					}
					else
					{
						if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
						{
							return;
						}
						intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))))
						{
							chkIsServiceLineItem.Checked = false;
						}
						else
						{
							chkIsServiceLineItem.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(18)), true, false));
						}
						txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
						txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
						txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(4).ToString()))));
						txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: false) == 0)
						{
							string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
							if ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal)
							{
								GetAllRecords("POSBasedLineItemGrid");
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(5).ToString(), "", TextCompare: false) != 0)
								{
									string text = grdAllRecords.GetValue(5).ToString();
									string[] array = text.Split('|');
									string[] array2 = array[1].Split(',');
									for (int i = 0; i < array2.Length - 1; i++)
									{
										DataTable dataTable = (DataTable)grdPOSbasedlineitems.DataSource;
										GridEXRow[] rows = grdPOSbasedlineitems.GetRows();
										foreach (GridEXRow gridEXRow in rows)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[0].Text, array2[i].Trim(), TextCompare: false) == 0)
											{
												gridEXRow.BeginEdit();
												gridEXRow.Cells[2].Value = true;
												gridEXRow.EndEdit();
											}
										}
									}
								}
							}
							else
							{
								txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
							}
						}
						UiCtrlGLAccount1.GLAccountID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(7).ToString()))));
						UiCtrlGLAccount1.txtACCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
						UiCtrlGLAccount1.txtACName_Validating(null, null);
						chkWithSizeColor.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(10)), true, false));
						chkAllowDecimal.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(12)), true, false));
						chkWithSizeColor.Enabled = LineItemDAL.LineItemTypeCanbeChanged(intPkId);
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(17))))
						{
							ChkJewelleryDepartment.Checked = false;
						}
						else
						{
							ChkJewelleryDepartment.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(17)), true, false));
						}
						chkConfigOneLoad.Checked = Conversions.ToBoolean(Interaction.IIf(Conversions.ToBoolean(grdAllRecords.GetValue(11)), true, false));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(6).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
						}
						else
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						}
						SetConfigurationBaseSetting();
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
	}

	private void txtCode_Validating(object sender, CancelEventArgs e)
	{
		txtCode.Text = new string('0', checked(2 - txtCode.Text.Trim().Length)) + txtCode.Text;
	}

	private string GetAllSelectedPOS()
	{
		DataTable dataTable = (DataTable)grdPOSbasedlineitems.DataSource;
		dataTable.AcceptChanges();
		string text = string.Empty;
		foreach (DataRow row in dataTable.Rows)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select POS"], true, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row["computer_id"]));
				text += ",";
			}
		}
		return txtCode.Text + "|," + text;
	}

	private void chkConfigOneLoad_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void GroupBox3_Enter(object sender, EventArgs e)
	{
	}

	private void btnDefProducts_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSize_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSizes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnColor_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefCombinitions);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkWithSizeColor_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkWithSizeColor.Checked)
			{
				if (chkIsServiceLineItem.Checked)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgServiceLineItem"));
					chkIsServiceLineItem.Checked = false;
					chkIsServiceLineItem.Enabled = false;
				}
				else
				{
					chkIsServiceLineItem.Enabled = false;
				}
			}
			else
			{
				chkIsServiceLineItem.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
