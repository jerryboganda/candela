using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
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
public class frmSTRBeforeGeneration : Form, IGeneral
{
	public enum GrdMasterSTR
	{
		Product_Item_ID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerPayment")]
	private TabControl _TabCustomerPayment;

	[AccessedThroughProperty("TabPgCustomerPayment")]
	private TabPage _TabPgCustomerPayment;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnDeleteEmpRows")]
	private Button _btnDeleteEmpRows;

	[AccessedThroughProperty("chkIgnore")]
	private CheckBox _chkIgnore;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblPaymentAmt")]
	private Label _lblPaymentAmt;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("dtpSTR")]
	private DateTimePicker _dtpSTR;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMasterSTRRef")]
	private TextBox _txtMasterSTRRef;

	[AccessedThroughProperty("txtSourceShop")]
	private TextBox _txtSourceShop;

	[AccessedThroughProperty("txtSize")]
	private TextBox _txtSize;

	[AccessedThroughProperty("lblSize")]
	private Label _lblSize;

	[AccessedThroughProperty("txtComb")]
	private TextBox _txtComb;

	[AccessedThroughProperty("lblComb")]
	private Label _lblComb;

	[AccessedThroughProperty("lblItemName")]
	private Label _lblItemName;

	[AccessedThroughProperty("btnUpdateInv")]
	private Button _btnUpdateInv;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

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

	[AccessedThroughProperty("grdDelivery")]
	private GridEX _grdDelivery;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnPackQty")]
	private Button _btnPackQty;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private DataTable dtPrd;

	private DataTable dtDestShop;

	private int ShopID;

	private string Shop;

	private string strIncludeSrcQty;

	private Model.strBeforeGeneration mobjModel;

	private string STRMode;

	private DataTable dtMedia;

	private DataTable dtPrd_ForSave;

	private DataTable dtLangScript;

	private string varBatchNo;

	private NameValueCollection mobjControlList;

	private frmProgressBar_Dynamic frmProgBar;

	private SMSConfigurationDAL objdall;

	private int _StrReqId;

	private int _StrReqShopID;

	private int _CRID;

	private int _CRShopID;

	private bool varisTalkTimeSTR;

	private STROneToOne objSTRModel;

	[AccessedThroughProperty("frmprcsreq")]
	private frmConsolidate _frmprcsreq;

	internal virtual TabControl TabCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerPayment = value;
		}
	}

	internal virtual TabPage TabPgCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerPayment = value;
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

	internal virtual Button btnDeleteEmpRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteEmpRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteEmpRows_Click;
			if (_btnDeleteEmpRows != null)
			{
				_btnDeleteEmpRows.Click -= value2;
			}
			_btnDeleteEmpRows = value;
			if (_btnDeleteEmpRows != null)
			{
				_btnDeleteEmpRows.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkIgnore
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIgnore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIgnore = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
				_grdAllRecords.SelectionChanged += value3;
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

	internal virtual Label lblPaymentAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentAmt = value;
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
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

	internal virtual DateTimePicker dtpSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSTR = value;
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
			_txtCode = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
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

	internal virtual TextBox txtMasterSTRRef
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMasterSTRRef = value;
		}
	}

	internal virtual TextBox txtSourceShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSourceShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSourceShop = value;
		}
	}

	internal virtual TextBox txtSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSize = value;
		}
	}

	internal virtual Label lblSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSize = value;
		}
	}

	internal virtual TextBox txtComb
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComb = value;
		}
	}

	internal virtual Label lblComb
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComb = value;
		}
	}

	internal virtual Label lblItemName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblItemName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblItemName = value;
		}
	}

	internal virtual Button btnUpdateInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateInv_Click;
			if (_btnUpdateInv != null)
			{
				_btnUpdateInv.Click -= value2;
			}
			_btnUpdateInv = value;
			if (_btnUpdateInv != null)
			{
				_btnUpdateInv.Click += value2;
			}
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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

	internal virtual GridEX grdDelivery
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDelivery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdDelivery_UpdatingCell;
			if (_grdDelivery != null)
			{
				_grdDelivery.UpdatingCell -= value2;
			}
			_grdDelivery = value;
			if (_grdDelivery != null)
			{
				_grdDelivery.UpdatingCell += value2;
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

	internal virtual Button btnPackQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPackQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPackQty_Click;
			if (_btnPackQty != null)
			{
				_btnPackQty.Click -= value2;
			}
			_btnPackQty = value;
			if (_btnPackQty != null)
			{
				_btnPackQty.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	private frmConsolidate frmprcsreq
	{
		[DebuggerNonUserCode]
		get
		{
			return _frmprcsreq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_frmprcsreq = value;
		}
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSTRBeforeGeneration));
		this.TabCustomerPayment = new System.Windows.Forms.TabControl();
		this.TabPgCustomerPayment = new System.Windows.Forms.TabPage();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Button1 = new System.Windows.Forms.Button();
		this.btnGenerate = new System.Windows.Forms.Button();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblItemName = new System.Windows.Forms.Label();
		this.txtComb = new System.Windows.Forms.TextBox();
		this.lblComb = new System.Windows.Forms.Label();
		this.txtSize = new System.Windows.Forms.TextBox();
		this.lblSize = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnPackQty = new System.Windows.Forms.Button();
		this.grdDelivery = new Janus.Windows.GridEX.GridEX();
		this.btnUpdateInv = new System.Windows.Forms.Button();
		this.btnDeleteEmpRows = new System.Windows.Forms.Button();
		this.chkIgnore = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtMasterSTRRef = new System.Windows.Forms.TextBox();
		this.txtSourceShop = new System.Windows.Forms.TextBox();
		this.dtpSTR = new System.Windows.Forms.DateTimePicker();
		this.lblPaymentAmt = new System.Windows.Forms.Label();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.TabCustomerPayment.SuspendLayout();
		this.TabPgCustomerPayment.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDelivery).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCustomerPayment.Controls.Add(this.TabPgCustomerPayment);
		System.Windows.Forms.TabControl tabCustomerPayment = this.TabCustomerPayment;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCustomerPayment.Location = location;
		System.Windows.Forms.TabControl tabCustomerPayment2 = this.TabCustomerPayment;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerPayment2.Margin = margin;
		this.TabCustomerPayment.Name = "TabCustomerPayment";
		System.Windows.Forms.TabControl tabCustomerPayment3 = this.TabCustomerPayment;
		location = new System.Drawing.Point(0, 0);
		tabCustomerPayment3.Padding = location;
		this.TabCustomerPayment.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerPayment4 = this.TabCustomerPayment;
		System.Drawing.Size size = new System.Drawing.Size(1028, 606);
		tabCustomerPayment4.Size = size;
		this.TabCustomerPayment.TabIndex = 2;
		this.TabPgCustomerPayment.Controls.Add(this.Panel1);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox3);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox2);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerPayment = this.TabPgCustomerPayment;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerPayment.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerPayment2 = this.TabPgCustomerPayment;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerPayment2.Margin = margin;
		this.TabPgCustomerPayment.Name = "TabPgCustomerPayment";
		System.Windows.Forms.TabPage tabPgCustomerPayment3 = this.TabPgCustomerPayment;
		size = new System.Drawing.Size(1020, 580);
		tabPgCustomerPayment3.Size = size;
		this.TabPgCustomerPayment.TabIndex = 0;
		this.TabPgCustomerPayment.Text = "STR View Before Generation";
		this.TabPgCustomerPayment.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.Button1);
		this.Panel1.Controls.Add(this.btnGenerate);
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
		location = new System.Drawing.Point(0, 523);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(649, 9);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.Button1.TabIndex = 37;
		this.Button1.Text = "Button1";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		this.btnGenerate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnGenerate;
		location = new System.Drawing.Point(785, 9);
		button3.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button4 = this.btnGenerate;
		size = new System.Drawing.Size(110, 23);
		button4.Size = size;
		this.btnGenerate.TabIndex = 8;
		this.btnGenerate.Text = "Generate STR";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.lblItemName);
		this.GroupBox3.Controls.Add(this.txtComb);
		this.GroupBox3.Controls.Add(this.lblComb);
		this.GroupBox3.Controls.Add(this.txtSize);
		this.GroupBox3.Controls.Add(this.lblSize);
		this.GroupBox3.Controls.Add(this.txtCode);
		this.GroupBox3.Controls.Add(this.lblProductCode);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(475, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(536, 82);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 244;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Selected Product Information";
		System.Windows.Forms.Label label = this.lblItemName;
		location = new System.Drawing.Point(9, 58);
		label.Location = location;
		this.lblItemName.Name = "lblItemName";
		System.Windows.Forms.Label label2 = this.lblItemName;
		size = new System.Drawing.Size(112, 15);
		label2.Size = size;
		this.lblItemName.TabIndex = 36;
		this.lblItemName.Text = "Item Name Display";
		this.txtComb.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtComb;
		location = new System.Drawing.Point(306, 36);
		textBox.Location = location;
		this.txtComb.Name = "txtComb";
		System.Windows.Forms.TextBox textBox2 = this.txtComb;
		size = new System.Drawing.Size(185, 20);
		textBox2.Size = size;
		this.txtComb.TabIndex = 35;
		this.txtComb.TabStop = false;
		System.Windows.Forms.Label label3 = this.lblComb;
		location = new System.Drawing.Point(303, 18);
		label3.Location = location;
		this.lblComb.Name = "lblComb";
		System.Windows.Forms.Label label4 = this.lblComb;
		size = new System.Drawing.Size(37, 17);
		label4.Size = size;
		this.lblComb.TabIndex = 34;
		this.lblComb.Text = "Comb";
		this.txtSize.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtSize;
		location = new System.Drawing.Point(217, 36);
		textBox3.Location = location;
		this.txtSize.Name = "txtSize";
		System.Windows.Forms.TextBox textBox4 = this.txtSize;
		size = new System.Drawing.Size(83, 20);
		textBox4.Size = size;
		this.txtSize.TabIndex = 33;
		this.txtSize.TabStop = false;
		System.Windows.Forms.Label label5 = this.lblSize;
		location = new System.Drawing.Point(214, 18);
		label5.Location = location;
		this.lblSize.Name = "lblSize";
		System.Windows.Forms.Label label6 = this.lblSize;
		size = new System.Drawing.Size(37, 17);
		label6.Size = size;
		this.lblSize.TabIndex = 32;
		this.lblSize.Text = "Size";
		this.txtCode.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtCode;
		location = new System.Drawing.Point(6, 36);
		textBox5.Location = location;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox6 = this.txtCode;
		size = new System.Drawing.Size(205, 20);
		textBox6.Size = size;
		this.txtCode.TabIndex = 30;
		this.txtCode.TabStop = false;
		System.Windows.Forms.Label label7 = this.lblProductCode;
		location = new System.Drawing.Point(261, 59);
		label7.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label8 = this.lblProductCode;
		size = new System.Drawing.Size(112, 15);
		label8.Size = size;
		this.lblProductCode.TabIndex = 4;
		this.lblProductCode.Text = "Product Code Display";
		this.lblProductCode.Visible = false;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(9, 21);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(37, 17);
		label10.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Code";
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.btnPackQty);
		this.GroupBox2.Controls.Add(this.grdDelivery);
		this.GroupBox2.Controls.Add(this.btnUpdateInv);
		this.GroupBox2.Controls.Add(this.btnDeleteEmpRows);
		this.GroupBox2.Controls.Add(this.chkIgnore);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 91);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 429);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.btnPackQty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button25 = this.btnPackQty;
		location = new System.Drawing.Point(516, 7);
		button25.Location = location;
		this.btnPackQty.Name = "btnPackQty";
		System.Windows.Forms.Button button26 = this.btnPackQty;
		size = new System.Drawing.Size(97, 23);
		button26.Size = size;
		this.btnPackQty.TabIndex = 8;
		this.btnPackQty.Text = "Pack Quantity";
		this.btnPackQty.UseVisualStyleBackColor = true;
		this.grdDelivery.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDelivery.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdDelivery_DesignTimeLayout.LayoutString");
		this.grdDelivery.DesignTimeLayout = gridEXLayout;
		this.grdDelivery.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDelivery.EmptyRows = true;
		this.grdDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDelivery.GroupByBoxVisible = false;
		this.grdDelivery.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDelivery;
		location = new System.Drawing.Point(4, 259);
		gridEX.Location = location;
		this.grdDelivery.Name = "grdDelivery";
		this.grdDelivery.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDelivery;
		size = new System.Drawing.Size(986, 165);
		gridEX2.Size = size;
		this.grdDelivery.TabIndex = 7;
		this.grdDelivery.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDelivery.Tag = "NotSearchScreen";
		this.grdDelivery.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.btnUpdateInv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button27 = this.btnUpdateInv;
		location = new System.Drawing.Point(726, 7);
		button27.Location = location;
		this.btnUpdateInv.Name = "btnUpdateInv";
		System.Windows.Forms.Button button28 = this.btnUpdateInv;
		size = new System.Drawing.Size(156, 23);
		button28.Size = size;
		this.btnUpdateInv.TabIndex = 4;
		this.btnUpdateInv.Text = "Update Negative Inventory";
		this.btnUpdateInv.UseVisualStyleBackColor = true;
		this.btnUpdateInv.Visible = false;
		this.btnDeleteEmpRows.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button29 = this.btnDeleteEmpRows;
		location = new System.Drawing.Point(614, 7);
		button29.Location = location;
		this.btnDeleteEmpRows.Name = "btnDeleteEmpRows";
		System.Windows.Forms.Button button30 = this.btnDeleteEmpRows;
		size = new System.Drawing.Size(110, 23);
		button30.Size = size;
		this.btnDeleteEmpRows.TabIndex = 3;
		this.btnDeleteEmpRows.Text = "Delete Empty Rows";
		this.btnDeleteEmpRows.UseVisualStyleBackColor = true;
		this.chkIgnore.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkIgnore.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.CheckBox checkBox = this.chkIgnore;
		location = new System.Drawing.Point(12, 6);
		checkBox.Location = location;
		this.chkIgnore.Name = "chkIgnore";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIgnore;
		size = new System.Drawing.Size(223, 24);
		checkBox2.Size = size;
		this.chkIgnore.TabIndex = 2;
		this.chkIgnore.Text = "Ignore for -ve Source Qty";
		this.chkIgnore.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.FrozenColumns = 11;
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 67);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 186);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 36);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.txtMasterSTRRef);
		this.GroupBox1.Controls.Add(this.txtSourceShop);
		this.GroupBox1.Controls.Add(this.dtpSTR);
		this.GroupBox1.Controls.Add(this.lblPaymentAmt);
		this.GroupBox1.Controls.Add(this.lblPayment);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(468, 83);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox7 = this.txtMasterSTRRef;
		location = new System.Drawing.Point(154, 59);
		textBox7.Location = location;
		this.txtMasterSTRRef.MaxLength = 50;
		this.txtMasterSTRRef.Name = "txtMasterSTRRef";
		System.Windows.Forms.TextBox textBox8 = this.txtMasterSTRRef;
		size = new System.Drawing.Size(255, 20);
		textBox8.Size = size;
		this.txtMasterSTRRef.TabIndex = 1;
		this.txtSourceShop.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtSourceShop;
		location = new System.Drawing.Point(154, 36);
		textBox9.Location = location;
		this.txtSourceShop.Name = "txtSourceShop";
		System.Windows.Forms.TextBox textBox10 = this.txtSourceShop;
		size = new System.Drawing.Size(255, 20);
		textBox10.Size = size;
		this.txtSourceShop.TabIndex = 30;
		this.dtpSTR.CustomFormat = "dd/MMM/yyyy";
		this.dtpSTR.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSTR;
		location = new System.Drawing.Point(154, 13);
		dateTimePicker.Location = location;
		this.dtpSTR.Name = "dtpSTR";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSTR;
		size = new System.Drawing.Size(149, 20);
		dateTimePicker2.Size = size;
		this.dtpSTR.TabIndex = 0;
		System.Windows.Forms.Label label11 = this.lblPaymentAmt;
		location = new System.Drawing.Point(9, 62);
		label11.Location = location;
		this.lblPaymentAmt.Name = "lblPaymentAmt";
		System.Windows.Forms.Label label12 = this.lblPaymentAmt;
		size = new System.Drawing.Size(112, 15);
		label12.Size = size;
		this.lblPaymentAmt.TabIndex = 4;
		this.lblPaymentAmt.Text = "Master STR Ref No.";
		System.Windows.Forms.Label label13 = this.lblPayment;
		location = new System.Drawing.Point(9, 36);
		label13.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label14 = this.lblPayment;
		size = new System.Drawing.Size(126, 18);
		label14.Size = size;
		this.lblPayment.TabIndex = 2;
		this.lblPayment.Text = "Source Shop";
		System.Windows.Forms.Label label15 = this.lblName;
		location = new System.Drawing.Point(9, 15);
		label15.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label16 = this.lblName;
		size = new System.Drawing.Size(77, 15);
		label16.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Dated";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 668);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabCustomerPayment);
		this.Cursor = System.Windows.Forms.Cursors.Default;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmSTRBeforeGeneration";
		this.Text = "STR View Before Generation";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerPayment.ResumeLayout(false);
		this.TabPgCustomerPayment.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDelivery).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	public frmSTRBeforeGeneration()
	{
		base.Load += frmSTRBeforeGeneration_Load;
		base.Resize += frmSTRBeforeGeneration_Resize;
		base.KeyDown += frmSTRBeforeGeneration_KeyDown;
		__ENCAddToList(this);
		objdall = new SMSConfigurationDAL();
		_StrReqId = 0;
		_StrReqShopID = 0;
		_CRID = 0;
		_CRShopID = 0;
		varisTalkTimeSTR = false;
		InitializeComponent();
	}

	public frmSTRBeforeGeneration(DataTable dtProduct, DataTable dtShop, Shop SourceShop, int StrReqID = 0, int strReqShopID = 0, int cr_id = 0, int CR_Shop_id = 0, string RQList = "", STROneToOne objModel = null)
		: this()
	{
		dtPrd = dtProduct;
		dtDestShop = dtShop;
		ShopID = SourceShop.ShopID;
		txtSourceShop.Text = SourceShop.ShopName;
		strIncludeSrcQty = Conversions.ToString(SourceShop.IncludeSourceQty);
		STRMode = SourceShop.STRMode;
		varBatchNo = SourceShop.Comments;
		_StrReqId = StrReqID;
		_StrReqShopID = strReqShopID;
		_CRID = cr_id;
		_CRShopID = CR_Shop_id;
		if (objModel != null)
		{
			objSTRModel = objModel;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		}
	}

	private void frmSTRBeforeGeneration_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	public void frmSTRBeforeGeneration_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				try
				{
					ToolTip toolTip = new ToolTip();
					DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()];
					DataRow[] array = dataTable.Select("[Control Name]='gMsgPackQtyButton'");
					toolTip.InitialDelay = 300;
					toolTip.ReshowDelay = 100;
					toolTip.SetToolTip(btnPackQty, Conversions.ToString(array[0][global::Utility.Utility.gstrSystemLanguage]));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Interaction.MsgBox(ex2.Message);
					ProjectData.ClearProjectError();
				}
				DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
				Application.DoEvents();
				Application.DoEvents();
				btnPackQty.Visible = true;
				dtPrd_ForSave = strBeforeGeneration2.SetZeroToBlockProduct(dtPrd, dtDestShop);
				bool flag = false;
				int num = dtPrd_ForSave.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Strings.Len(dtPrd_ForSave.Rows[num2]["Product_Pic"].ToString()) > 0)
					{
						flag = true;
						break;
					}
					num2++;
				}
				if (flag)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Some items are blocked at received shop, therefore quantity of such items has been set to zero. ");
				}
				grdAllRecords.DataSource = dtPrd_ForSave;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				FillStrShopGird();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) == 0)
				{
					chkIgnore.Checked = true;
					chkIgnore.Enabled = false;
					lblPayment.Text = "Destination Shop";
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.AllowEdit = InheritableBoolean.True;
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				grdAllRecords.RootTable.Columns[num].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[num].Selectable = false;
				num++;
				num2 = num;
				num3 = 11;
			}
			while (num2 <= num3);
			int num4 = grdAllRecords.RootTable.Columns.Count - 3;
			int num5 = 13;
			while (true)
			{
				int num6 = num5;
				num3 = num4;
				if (num6 > num3)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num5].EditType = EditType.NoEdit;
				num5 += 2;
			}
			grdAllRecords.RootTable.Columns["Total Order Qty"].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns["Src.Bal Qty"].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns["Total Order Qty"].Selectable = false;
			grdAllRecords.RootTable.Columns["Src.Bal Qty"].Selectable = false;
			grdAllRecords.RootTable.Columns["PrdItemID"].Visible = false;
			grdAllRecords.RootTable.Columns["Product_Pic"].Visible = false;
			grdAllRecords.RootTable.Columns["ColorID"].Visible = false;
			grdAllRecords.RootTable.Columns["ColorCode"].Visible = false;
			grdAllRecords.RootTable.Columns["SizeID"].Visible = false;
			grdAllRecords.RootTable.Columns["SizeCode"].Visible = false;
			grdAllRecords.RootTable.Columns["SizeName"].Caption = "Size";
			grdAllRecords.RootTable.Columns["ColorName"].Caption = "Combination";
			grdAllRecords.RootTable.Columns["PrdCode"].Caption = "Code";
			grdAllRecords.RootTable.Columns["PrdName"].Caption = "Product Name";
			int num7 = Screen.PrimaryScreen.Bounds.Width;
			int num8 = Screen.PrimaryScreen.Bounds.Height;
			if (num7 > 1024)
			{
				grdAllRecords.RootTable.Columns["PrdName"].Width = 200;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns["ColorName"].Visible = false;
				grdAllRecords.RootTable.Columns["SizeName"].Visible = false;
				lblSize.Visible = false;
				lblComb.Visible = false;
				txtSize.Visible = false;
				txtComb.Visible = false;
			}
			grdAllRecords.ShowErrors = false;
			int num9 = grdAllRecords.RootTable.Columns.Count - 1;
			int num10 = 11;
			while (true)
			{
				int num11 = num10;
				num3 = num9;
				if (num11 > num3)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[num10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[num10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[num10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				num10++;
			}
			int num12 = grdAllRecords.RootTable.Columns.Count - 3;
			int num13 = 12;
			while (true)
			{
				int num14 = num13;
				num3 = num12;
				if (num14 > num3)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num13].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				num13++;
				grdAllRecords.RootTable.Columns[num13].CellStyle.BackColor = Color.LightGray;
				grdAllRecords.RootTable.Columns[num13].Selectable = false;
				num13++;
			}
			grdAllRecords.RootTable.Columns["Total Order Qty"].CellStyle.BackColor = Color.DarkGray;
			grdAllRecords.RootTable.Columns["Src.Bal Qty"].CellStyle.BackColor = Color.DarkGray;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdDelivery", grdDelivery);
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns["Source Qty"].Caption = "Destination Qty";
				grdAllRecords.RootTable.Columns["Src.Bal Qty"].Caption = "Dest Bal Qty";
			}
			string text = string.Empty;
			int num15 = grdAllRecords.RootTable.Columns.Count - 3;
			int num16 = 12;
			while (true)
			{
				int num17 = num16;
				num3 = num15;
				if (num17 > num3)
				{
					break;
				}
				text = ((text.Length != 0) ? (text + " + isnull([" + grdAllRecords.RootTable.Columns[num16].Key + "] , 0)") : ("isnull([" + grdAllRecords.RootTable.Columns[num16].Key + "] , 0)"));
				num16 += 2;
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.Columns["Total Order Qty"].Expression = text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) == 0)
			{
				dataTable.Columns["Src.Bal Qty"].Expression = "isnull([Total Order Qty],0) + isnull([Source Qty],0) ";
			}
			else
			{
				dataTable.Columns["Src.Bal Qty"].Expression = " isnull([Source Qty],0) - isnull([Total Order Qty],0) ";
			}
			grdAllRecords.Refetch();
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").Trim().ToUpper(), "PHARMACY", TextCompare: false) == 0)
				{
					grdAllRecords.FilterMode = FilterMode.Automatic;
					grdAllRecords.RootTable.Columns["PrdCode"].Selectable = true;
					grdAllRecords.RootTable.Columns["PrdName"].Selectable = true;
					grdAllRecords.RootTable.Columns["PrdCode"].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns["PrdName"].EditType = EditType.NoEdit;
				}
				else
				{
					grdAllRecords.FilterMode = FilterMode.None;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		if (mobjControlList["chkIgnore"] == null)
		{
			chkIgnore.Enabled = false;
		}
		else
		{
			chkIgnore.Enabled = true;
		}
		if (mobjControlList["btnExport"] == null)
		{
		}
		if (mobjControlList["Disable Date"] != null)
		{
			dtpSTR.Enabled = false;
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
		mobjModel = new Model.strBeforeGeneration();
		mobjModel.Inc_SourceQty = Conversions.ToBoolean(strIncludeSrcQty);
		mobjModel.STR_RefNo = txtMasterSTRRef.Text.Trim().Replace("'", "''");
		mobjModel.STRDate = dtpSTR.Value;
		mobjModel.STR_Products = (DataTable)grdAllRecords.DataSource;
		mobjModel.Destination_Shop = dtDestShop;
		mobjModel.Delivery_Media = dtMedia;
		mobjModel.Source_ShopID = ShopID;
		mobjModel.STR_Mode = STRMode;
		mobjModel.RefNo = varBatchNo;
		if (global::Utility.Utility.gblnMultiCurrencyON)
		{
			mobjModel.SourceShopExchRate = new DAL.strBeforeGeneration().GetSourceShopExchRate(ShopID);
			mobjModel.DestShopExchRate = new DAL.strBeforeGeneration().GetDestShopExchRate(ref dtDestShop);
		}
		mobjModel.ActivityLog.ShopID = -1;
		mobjModel.ActivityLog.ScreenTitle = "STR Generation";
		mobjModel.ActivityLog.LogGroup = "Inventory Mgmt -> Build STR";
		mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "OneToOne", TextCompare: false) == 0)
		{
			mobjModel.ActivityLog.Source = "Generate STR 1 To 1";
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "OneToMany", TextCompare: false) == 0)
		{
			mobjModel.ActivityLog.Source = "Generate STR 1 To M";
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) == 0)
		{
			mobjModel.ActivityLog.Source = "Generate STR M To 1";
		}
		mobjModel.STRRequestID = _StrReqId;
		mobjModel.STRRequestShopID = _StrReqShopID;
		if (objSTRModel != null)
		{
			mobjModel.PO_ID = objSTRModel.PO_ID;
			mobjModel.GRN_BatchNo = objSTRModel.GRN_BatchNo;
			mobjModel.MRPOID = objSTRModel.MRPOID;
		}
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
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").Trim().ToUpper(), "PHARMACY", TextCompare: false) == 0)
		{
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSaveDetailValidation"));
			return false;
		}
		if (!chkIgnore.Checked)
		{
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Conversion.Val(gridEXRow.Cells["Src.Bal Qty"].Text + "") < 0.0)
				{
					if ((Conversion.Val(gridEXRow.Cells["Source Qty"].Text + "") < 0.0) & (Conversion.Val(gridEXRow.Cells["Total Order Qty"].Text + "") > 0.0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNegativeSourceShopValidation"));
						return false;
					}
					if ((Conversion.Val(gridEXRow.Cells["Source Qty"].Text + "") >= 0.0) & (Conversion.Val(gridEXRow.Cells["Src.Bal Qty"].Text + "") < 0.0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCntGenerateNegInv"));
						return false;
					}
				}
			}
		}
		GridEXRow[] rows2 = grdDelivery.GetRows();
		foreach (GridEXRow gridEXRow2 in rows2)
		{
			if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow2.Cells["Media"].Value, "")) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRGenerateFailedDelivMedia"));
				return false;
			}
		}
		return true;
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
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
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

	private void FillStrShopGird()
	{
		DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
		grdDelivery.AllowEdit = InheritableBoolean.True;
		grdDelivery.RootTable.Columns[2].EditType = EditType.DropDownList;
		grdDelivery.RootTable.Columns[2].HasValueList = true;
		grdDelivery.RootTable.Columns[2].ValueList.PopulateValueList(new DAL.strBeforeGeneration().FillSTRDeliveryMedia().DefaultView, "MediaID", "Media");
		grdDelivery.RootTable.Columns[0].EditType = EditType.NoEdit;
		dtMedia = strBeforeGeneration2.FillSTRShopGrid(dtDestShop);
		if (_StrReqId > 0)
		{
			string strSql = "Select STR_req_comments as Comments from tblSTRrequest where STR_ID = " + Conversions.ToString(_StrReqId) + " and Str_shop_ID = " + Conversions.ToString(_StrReqShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && dtMedia.Rows.Count > 0)
			{
				dtMedia.Rows[0]["Comments"] = dataRow[0].ToString();
			}
		}
		grdDelivery.DataSource = dtMedia;
		grdDelivery.RootTable.Columns["Media"].Width = 200;
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount > 0)
		{
			txtCode.Text = grdAllRecords.GetRow().Cells["PrdCode"].Text;
			txtComb.Text = grdAllRecords.GetRow().Cells["ColorName"].Text;
			txtSize.Text = grdAllRecords.GetRow().Cells["SizeName"].Text;
			lblItemName.Text = grdAllRecords.GetRow().Cells["PrdName"].Text;
		}
		else
		{
			txtCode.Text = "";
			txtComb.Text = "";
			txtSize.Text = "";
			lblItemName.Text = "";
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			double.Parse(Conversions.ToString(e.Value));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			e.Cancel = true;
			ProjectData.ClearProjectError();
		}
		DataRow dataRow = dtDestShop.Rows.Find(e.Column.Caption);
		grdAllRecords.GetRow().Cells[e.Column.Index].Value = RuntimeHelpers.GetObjectValue(e.Value);
		DAL.strBeforeGeneration strBeforeGeneration2 = new DAL.strBeforeGeneration();
		if (dataRow == null)
		{
			return;
		}
		int shopID = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) != 0) ? Conversions.ToInteger(dataRow[0]) : ShopID);
		checked
		{
			if (strBeforeGeneration2.IsBlockedProduct(shopID, (long)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells["PrdItemID"].Value)))))
			{
				Interaction.MsgBox("This product is blocked for selected shop.", MsgBoxStyle.Critical, "Block Product");
				e.Value = 0;
				return;
			}
			int num = grdAllRecords.RootTable.Columns.Count - 3;
			int num2 = 12;
			double num5 = default(double);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				num5 += Conversion.Val(grdAllRecords.GetRow().Cells[num2].Text);
				ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true);
				num2 += 2;
			}
			if (!chkIgnore.Checked && ((num5 > 0.0) & (num5 > Conversion.Val(grdAllRecords.GetRow().Cells["Source Qty"].Value.ToString()))))
			{
				Interaction.MsgBox("Required quantity not available. ", MsgBoxStyle.Critical, "Database result.");
				e.Value = 0;
				num5 = 0.0;
			}
		}
	}

	private void grdDelivery_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		int index = e.Column.Index;
		if (index != 2)
		{
			return;
		}
		GridEXRow[] rows = grdDelivery.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			gridEXRow.BeginEdit();
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(e.Value, 0, TextCompare: false))
			{
				gridEXRow.Cells[e.Column.Index].Value = RuntimeHelpers.GetObjectValue(e.Value);
			}
			gridEXRow.EndEdit();
		}
	}

	private void btnDeleteEmpRows_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceDeleteEmptyRows"), MessageBoxDefaultButton.Button1);
				frmProgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Deleting Empty Rows");
				frmProgBar.lblStatus.Text = "Deleting Empty Rows";
				Application.DoEvents();
				if (dialogResult == DialogResult.Yes)
				{
					Application.DoEvents();
					frmProgBar.lblStatus.Text = "Finding rows to delete";
					Application.DoEvents();
					DataTable dataTable = ((DataTable)grdAllRecords.DataSource).Copy();
					DataRow[] array = dataTable.Select("[Total Order Qty] = 0");
					frmProgBar.PB.Maximum = array.Length;
					DataRow[] array2 = array;
					foreach (DataRow row in array2)
					{
						frmProgBar.PB.Value++;
						Application.DoEvents();
						frmProgBar.lblStatus.Text = "Deleting Empty Rows " + Conversions.ToString(frmProgBar.PB.Value) + " of " + Conversions.ToString(array.Length);
						Application.DoEvents();
						dataTable.Rows.Remove(row);
					}
					Application.DoEvents();
					frmProgBar.lblStatus.Text = "Refreshing data...";
					Application.DoEvents();
					dataTable.AcceptChanges();
					DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
					dataTable2 = dataTable;
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
					dtPrd_ForSave.AcceptChanges();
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
				if (frmProgBar != null)
				{
					frmProgBar.Close();
				}
			}
		}
	}

	private void btnUpdateInv_Click(object sender, EventArgs e)
	{
	}

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			FillModel();
			StringBuilder stringBuilder = new StringBuilder();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time"), "cGrate", TextCompare: false) == 0)
			{
				Tuple<int, int> tuple = new DAL.strBeforeGeneration().isTalkTimeSTR(mobjModel);
				if ((tuple.Item1 > 0 && tuple.Item2 > 0) ? true : false)
				{
					throw new Exception("This STR contains talktime products, so non-talktime products are not allowed.");
				}
				if ((tuple.Item1 > 0 && tuple.Item2 == 0) ? true : false)
				{
					varisTalkTimeSTR = true;
				}
				else
				{
					varisTalkTimeSTR = false;
				}
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			if (new DAL.strBeforeGeneration().Add(mobjModel, _CRID, _CRShopID, varisTalkTimeSTR))
			{
				try
				{
					string text = "";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SendSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						string[] array = txtSourceShop.Text.Trim().Split(']');
						string text2 = array[0].ToString().Replace("[", "");
						foreach (DataRow row in mobjModel.Destination_Shop.Rows)
						{
							text = row["ShopCode"].ToString();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(STRMode, "ManyToOne", TextCompare: false) == 0)
							{
								objdall.SendSMS("SMS-BSTR-001", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("?STRDate?=" + mobjModel.STRDate.ToString("d"), ";?ReceiveShop?="), text2), ";?DispatchShop?="), text.ToString()), ";?STRQty?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[text], AggregateFunction.Sum)), "")));
							}
							else
							{
								objdall.SendSMS("SMS-BSTR-001", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("?STRDate?=" + mobjModel.STRDate.ToString("d"), ";?ReceiveShop?="), text.ToString()), ";?DispatchShop?="), text2), ";?STRQty?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[text], AggregateFunction.Sum)), "")));
							}
						}
					}
					if ((_StrReqId > 0) & (_StrReqShopID > 0))
					{
						ShopSTRrequestDAL shopSTRrequestDAL = new ShopSTRrequestDAL();
						shopSTRrequestDAL.UpdateHOStatus(Conversions.ToBoolean("True"), _StrReqId, _StrReqShopID);
						shopSTRrequestDAL.UpdateShopStatus(Conversions.ToBoolean("True"), _StrReqId, _StrReqShopID);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				bool flag;
				try
				{
					flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("SaveSTRGenerationGrid"));
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					flag = false;
					ProjectData.ClearProjectError();
				}
				try
				{
					if (flag)
					{
						ModUtlGlobalFunctions.ExportToCSV(Conversions.ToString(mobjModel.MasterSTRRefNoForGridSave), "STRGridSave", grdAllRecords);
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Your STR has been generated successfully");
				Close();
				if (_CRID <= 0 || _CRShopID <= 0 || 1 == 0)
				{
					return;
				}
				foreach (Form openForm in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.frmConsolidate.Name, TextCompare: false) == 0)
					{
						frmprcsreq = (frmConsolidate)openForm;
						break;
					}
				}
				frmprcsreq.ConsolidatedReq();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRCannotGenerated"));
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.ShowValidationMessage(ex8.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRBeforeGeneration_Resize(object sender, EventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		DataTable dt = Create_Language_Script(this, Name);
		StreamWriter streamWriter = default(StreamWriter);
		if (!File.Exists("\\" + Name + ".txt"))
		{
			streamWriter = new StreamWriter(Application.StartupPath + "\\" + Name + ".txt");
		}
		else
		{
			streamWriter.Write("");
		}
		streamWriter.Write(ModUtlVariables.strLangSQL.ToString());
		streamWriter.AutoFlush = true;
		ModUtlVariables.strLangSQL = null;
		ExcelExport(dt);
		dtLangScript = null;
	}

	private DataTable Create_Language_Script(Control objCtrl, string frmName)
	{
		string formName = frmName;
		checked
		{
			foreach (Control control in objCtrl.Controls)
			{
				if (control is uiCtrlGridBar)
				{
					continue;
				}
				if (control is Form)
				{
					formName = control.Name;
					Write_TextFile(formName, "Form", control.Name, control.Text);
				}
				if (control.HasChildren)
				{
					if (control is TabControl)
					{
						TabControl tabControl = (TabControl)control;
						foreach (TabPage tabPage in tabControl.TabPages)
						{
							string name = tabPage.Name;
							Write_TextFile(formName, "Tab", tabControl.Name + "." + name, tabPage.Text);
						}
					}
					else if (control is uiListControl)
					{
						uiListControl uiListControl2 = (uiListControl)control;
						Write_TextFile(formName, "utlList", uiListControl2.Name + ".lblHeading", uiListControl2.lblHeading.Text);
					}
					else if (control is GroupBox && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Text, "", TextCompare: false) != 0)
					{
						Write_TextFile(formName, "GroupBox", control.Name, control.Text);
					}
					dtLangScript = Create_Language_Script(control, frmName);
				}
				if (control is Label)
				{
					Label label = (Label)control;
					Write_TextFile(formName, "Label", control.Name, control.Text);
				}
				else if (control is GridEX)
				{
					GridEX gridEX = (GridEX)control;
					int num = gridEX.RootTable.Columns.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							if (gridEX.RootTable.Columns[num2].Visible)
							{
								Write_TextFile(formName, "Grid", gridEX.Name + "." + gridEX.RootTable.Columns[num2].Key, gridEX.RootTable.Columns[num2].Caption);
							}
							num2++;
							continue;
						}
						break;
					}
				}
				else if (control is Button)
				{
					Button button = (Button)control;
					Write_TextFile(formName, "CommandButtonToolTip", button.Name, Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Text.Trim(), "", TextCompare: false) == 0, Strings.Mid(button.Name, 4, Strings.Len(button.Name)), button.Text)));
				}
				else if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					Write_TextFile(formName, "CheckBox", checkBox.Name, checkBox.Text);
				}
				else if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					Write_TextFile(formName, "RadioButton", radioButton.Name, radioButton.Text);
				}
			}
			return dtLangScript;
		}
	}

	private DataTable Create_Language_Datatable(int FormID, string ControlType, string ControlName, string Eng_US)
	{
		if (dtLangScript == null)
		{
			dtLangScript = new DataTable();
		}
		if (dtLangScript.Columns.Count <= 0)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dtLangScript.Columns.Contains("FormID"))
			{
				dataColumn.ColumnName = "FormID";
				dtLangScript.Columns.Add(dataColumn);
			}
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			if (!dtLangScript.Columns.Contains("ControlType"))
			{
				dataColumn2.ColumnName = "ControlType";
				dtLangScript.Columns.Add(dataColumn2);
			}
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = typeof(string);
			if (!dtLangScript.Columns.Contains("ControlName"))
			{
				dataColumn3.ColumnName = "ControlName";
				dtLangScript.Columns.Add(dataColumn3);
			}
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = typeof(string);
			if (!dtLangScript.Columns.Contains("Eng_US"))
			{
				dataColumn4.ColumnName = "Eng_US";
				dtLangScript.Columns.Add(dataColumn4);
			}
			DataColumn dataColumn5 = new DataColumn();
			dataColumn5.DataType = typeof(string);
			if (!dtLangScript.Columns.Contains("Urdu_PK"))
			{
				dataColumn5.ColumnName = "Urdu_PK";
				dtLangScript.Columns.Add(dataColumn5);
			}
			DataColumn dataColumn6 = new DataColumn();
			dataColumn6.DataType = typeof(string);
			if (!dtLangScript.Columns.Contains("Arabic_UAE"))
			{
				dataColumn6.ColumnName = "Arabic_UAE";
				dtLangScript.Columns.Add(dataColumn6);
			}
		}
		DataRow dataRow = dtLangScript.NewRow();
		dataRow["FormID"] = FormID;
		dataRow["ControlType"] = ControlType;
		dataRow["ControlName"] = ControlName;
		dataRow["Eng_US"] = Eng_US;
		dtLangScript.Rows.Add(dataRow);
		return dtLangScript;
	}

	private void ExcelExport(DataTable dt)
	{
	}

	private void Write_TextFile(string FormName, string ControlType, string ControlName, string ControlValue)
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ControlName, "Menu", TextCompare: false) != 0) ? ("dbo.GetFormID('" + FormName + "')") : "9999");
		ModUtlVariables.strLangSQL.AppendLine("If not Exists(SELECT * FROM tblLanguageBasedControls WHERE FormID = dbo.GetFormID('" + FormName + "') AND ControlType='" + ControlType + "' and ControlName='" + ControlName + "' ) \r\n  Begin \r\n  INSERT INTO [dbo].[tblLanguageBasedControls] ([FormID],[ControlType],[ControlName],[ENGL_US],[Urdu_PK],[Arabic_UAE]) \r\n  VALUES (" + text + ",'" + ControlType + "','" + ControlName + "','" + ControlValue + "','', '')");
		ModUtlVariables.strLangSQL.AppendLine("\r\n");
	}

	private void btnPackQty_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				double num = 0.0;
				double num2 = 0.0;
				frmProgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Applying Pack Quantity");
				frmProgBar.PB.Maximum = grdAllRecords.RowCount;
				frmProgBar.lblStatus.Text = "Applying Pack Quantity";
				Application.DoEvents();
				DataTable purchConvFactor = new DAL.strBeforeGeneration().GetPurchConvFactor();
				DataTable dataTable = ((DataTable)grdAllRecords.DataSource).Copy();
				foreach (DataRow row in dataTable.Rows)
				{
					num = 1.0;
					DataRow[] array = purchConvFactor.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID = ", row["PrdItemID"])));
					if (array.Length > 0)
					{
						num = Conversions.ToDouble(array[0]["Pur_Con_factor"]);
					}
					if (num == 1.0)
					{
						frmProgBar.PB.Value++;
						Application.DoEvents();
						frmProgBar.lblStatus.Text = "Applying Pack Quantity " + Conversions.ToString(dataTable.Rows.IndexOf(row)) + " of " + Conversions.ToString(grdAllRecords.RecordCount);
						Application.DoEvents();
						continue;
					}
					row.BeginEdit();
					int num3 = dataTable.Columns.Count - 3;
					int num4 = 12;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						double num7 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row[num4], ""));
						if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Source Qty"], "")) > 0.0)
						{
							num2 = Math.Ceiling(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row[num4], "")) / num) * num;
							row[num4] = num2;
							dataTable.AcceptChanges();
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Total Order Qty"], "")) > Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Source Qty"], "")) && !chkIgnore.Checked)
							{
								num2 = Math.Floor(Conversion.Val(Conversions.ToString(num7) + "") / num) * num;
								row[num4] = num2;
								dataTable.AcceptChanges();
								if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Total Order Qty"], "")) > Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Source Qty"], "")))
								{
									ModUtlGlobalFunctions.ShowInformationMessage("'Source Qty' is less than 'Total Ordered Qty', so this STR cannot be processed. Kindly re-generate STR");
									return;
								}
							}
						}
						num4 += 2;
					}
					row.EndEdit();
					frmProgBar.PB.Value++;
					Application.DoEvents();
					frmProgBar.lblStatus.Text = "Applying Pack Quantity " + Conversions.ToString(dataTable.Rows.IndexOf(row)) + " of " + Conversions.ToString(grdAllRecords.RecordCount);
					Application.DoEvents();
				}
				Application.DoEvents();
				frmProgBar.lblStatus.Text = "Refreshing data...";
				Application.DoEvents();
				dataTable.AcceptChanges();
				dtPrd_ForSave.AcceptChanges();
				DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
				dataTable2 = dataTable;
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				if (frmProgBar != null)
				{
					frmProgBar.Close();
				}
			}
		}
	}

	public void AddConsolidateDetail()
	{
		try
		{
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
