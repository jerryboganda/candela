using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerType : Form, IGeneral
{
	private enum EnumGridCustomerType
	{
		CustomerTypeID,
		CustomerTypeName,
		CustomerTypeCode,
		DiscountPercentage,
		PercentageCode,
		Comments,
		ISReadOnly,
		SortOrder,
		DefaultValue,
		Points,
		IsActive,
		TypeCategoryID,
		isVisibleOnAllShops,
		isSecurityOn,
		IsRedCardLineItem,
		IsAutoActivate,
		IsEmployee,
		PurchaseLimit,
		DiscountDuration,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		QtyLimit,
		DurationMonths,
		WholeSale
	}

	private enum EnumGridDiscount
	{
		LineItemId,
		LineitemName,
		Discount
	}

	private enum EnumGridLoadCustomers
	{
		MemberID,
		ShopID,
		MemberNo,
		ShopCode,
		MemberName,
		StartDate,
		ExpireDate
	}

	private enum EnumCategoryType
	{
		General,
		Campaign
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblDiscountPercentage")]
	private Label _lblDiscountPercentage;

	[AccessedThroughProperty("TabPgCustomerType")]
	private TabPage _TabPgCustomerType;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtDiscountPercentage")]
	private TextBox _txtDiscountPercentage;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("TabCustomerType")]
	private TabControl _TabCustomerType;

	[AccessedThroughProperty("chkIsDefault")]
	private CheckBox _chkIsDefault;

	[AccessedThroughProperty("grdDiscount")]
	private GridEX _grdDiscount;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("GrpGiveDiscount")]
	private GroupBox _GrpGiveDiscount;

	[AccessedThroughProperty("rdoVisibleOnShop")]
	private RadioButton _rdoVisibleOnShop;

	[AccessedThroughProperty("rdoVisibleONAllShop")]
	private RadioButton _rdoVisibleONAllShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblIsSecurityOn")]
	private Label _lblIsSecurityOn;

	[AccessedThroughProperty("chkIsSecurityOn")]
	private CheckBox _chkIsSecurityOn;

	[AccessedThroughProperty("chkActive")]
	private CheckBox _chkActive;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("GBShops")]
	private GroupBox _GBShops;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("FlowLayoutPanel2")]
	private FlowLayoutPanel _FlowLayoutPanel2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblRedCard")]
	private Label _lblRedCard;

	[AccessedThroughProperty("chkRedCard")]
	private CheckBox _chkRedCard;

	[AccessedThroughProperty("chkAutoActive")]
	private CheckBox _chkAutoActive;

	[AccessedThroughProperty("lblAutoActive")]
	private Label _lblAutoActive;

	[AccessedThroughProperty("GrpDiscount")]
	private GroupBox _GrpDiscount;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("lblDuration")]
	private Label _lblDuration;

	[AccessedThroughProperty("lblPurchaseLimit")]
	private Label _lblPurchaseLimit;

	[AccessedThroughProperty("txtPurchaseLimit")]
	private TextBox _txtPurchaseLimit;

	[AccessedThroughProperty("lblDisc")]
	private Label _lblDisc;

	[AccessedThroughProperty("txtDiscP")]
	private TextBox _txtDiscP;

	[AccessedThroughProperty("txtDuration")]
	private TextBox _txtDuration;

	[AccessedThroughProperty("ltdDisc")]
	private GroupBox _ltdDisc;

	[AccessedThroughProperty("chkDisclmt")]
	private CheckBox _chkDisclmt;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("LblDiscltd")]
	private Label _LblDiscltd;

	[AccessedThroughProperty("cmbDurationMonth")]
	private ComboBox _cmbDurationMonth;

	[AccessedThroughProperty("cmbDurationMonths")]
	private ComboBox _cmbDurationMonths;

	[AccessedThroughProperty("lblDiscountInfo")]
	private Label _lblDiscountInfo;

	[AccessedThroughProperty("CachedcrptJewelleryCertificate1")]
	private CachedcrptJewelleryCertificate _CachedcrptJewelleryCertificate1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkWholeSale")]
	private CheckBox _chkWholeSale;

	[AccessedThroughProperty("lblWholesale")]
	private Label _lblWholesale;

	private NameValueCollection mobjControlList;

	private CustomerType mobjModel;

	private int intPkId;

	private string ds;

	public DataTable dt;

	public DataTable dtappend;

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

	internal virtual Label lblDiscountPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscountPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscountPercentage = value;
		}
	}

	internal virtual TabPage TabPgCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerType = value;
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

	internal virtual TextBox txtDiscountPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscountPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscountPercentage = value;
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

	internal virtual TabControl TabCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerType = value;
		}
	}

	internal virtual CheckBox chkIsDefault
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsDefault = value;
		}
	}

	internal virtual GridEX grdDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDiscount = value;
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

	internal virtual GroupBox GrpGiveDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpGiveDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpGiveDiscount = value;
		}
	}

	internal virtual RadioButton rdoVisibleOnShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoVisibleOnShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoVisibleOnOwnShop_MouseHover;
			if (_rdoVisibleOnShop != null)
			{
				_rdoVisibleOnShop.MouseHover -= value2;
			}
			_rdoVisibleOnShop = value;
			if (_rdoVisibleOnShop != null)
			{
				_rdoVisibleOnShop.MouseHover += value2;
			}
		}
	}

	internal virtual RadioButton rdoVisibleONAllShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoVisibleONAllShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoVisibleONAllShops_MouseHover;
			if (_rdoVisibleONAllShop != null)
			{
				_rdoVisibleONAllShop.MouseHover -= value2;
			}
			_rdoVisibleONAllShop = value;
			if (_rdoVisibleONAllShop != null)
			{
				_rdoVisibleONAllShop.MouseHover += value2;
			}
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

	internal virtual Label lblIsSecurityOn
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIsSecurityOn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIsSecurityOn = value;
		}
	}

	internal virtual CheckBox chkIsSecurityOn
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsSecurityOn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsSecurityOn_MouseHover;
			if (_chkIsSecurityOn != null)
			{
				_chkIsSecurityOn.MouseHover -= value2;
			}
			_chkIsSecurityOn = value;
			if (_chkIsSecurityOn != null)
			{
				_chkIsSecurityOn.MouseHover += value2;
			}
		}
	}

	internal virtual CheckBox chkActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActive = value;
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

	internal virtual GroupBox GBShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBShops = value;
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

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel2 = value;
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

	internal virtual Label lblRedCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRedCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRedCard = value;
		}
	}

	internal virtual CheckBox chkRedCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRedCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRedCard = value;
		}
	}

	internal virtual CheckBox chkAutoActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAutoActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAutoActive_MouseHover;
			if (_chkAutoActive != null)
			{
				_chkAutoActive.MouseHover -= value2;
			}
			_chkAutoActive = value;
			if (_chkAutoActive != null)
			{
				_chkAutoActive.MouseHover += value2;
			}
		}
	}

	internal virtual Label lblAutoActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAutoActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAutoActive = value;
		}
	}

	internal virtual GroupBox GrpDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDiscount = value;
		}
	}

	internal virtual CheckBox chkDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDiscount_CheckedChanged;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged -= value2;
			}
			_chkDiscount = value;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblDuration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDuration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDuration = value;
		}
	}

	internal virtual Label lblPurchaseLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchaseLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchaseLimit = value;
		}
	}

	internal virtual TextBox txtPurchaseLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchaseLimit = value;
		}
	}

	internal virtual Label lblDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDisc = value;
		}
	}

	internal virtual TextBox txtDiscP
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscP = value;
		}
	}

	internal virtual TextBox txtDuration
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDuration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDuration = value;
		}
	}

	internal virtual GroupBox ltdDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _ltdDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ltdDisc = value;
		}
	}

	internal virtual CheckBox chkDisclmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDisclmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDisclmt_CheckedChanged;
			if (_chkDisclmt != null)
			{
				_chkDisclmt.CheckedChanged -= value2;
			}
			_chkDisclmt = value;
			if (_chkDisclmt != null)
			{
				_chkDisclmt.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label LblDiscltd
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblDiscltd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblDiscltd = value;
		}
	}

	internal virtual ComboBox cmbDurationMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDurationMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDurationMonth = value;
		}
	}

	internal virtual ComboBox cmbDurationMonths
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDurationMonths;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDurationMonths = value;
		}
	}

	internal virtual Label lblDiscountInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscountInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscountInfo = value;
		}
	}

	internal virtual CachedcrptJewelleryCertificate CachedcrptJewelleryCertificate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedcrptJewelleryCertificate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedcrptJewelleryCertificate1 = value;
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

	internal virtual CheckBox chkWholeSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWholeSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWholeSale = value;
		}
	}

	internal virtual Label lblWholesale
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWholesale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWholesale = value;
		}
	}

	[DebuggerNonUserCode]
	public frmCustomerType()
	{
		base.Load += frmCustomerType_Load;
		base.KeyDown += frmCustomerType_KeyDown;
		base.Resize += frmCustomerType_Resize;
		base.Activated += frmCustomerType_Activated;
		base.FormClosing += frmCustomerType_FormClosing;
		base.Leave += frmCustomerType_Leave;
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
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblName = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblDiscountPercentage = new System.Windows.Forms.Label();
		this.TabPgCustomerType = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GrpDiscount = new System.Windows.Forms.GroupBox();
		this.lblDiscountInfo = new System.Windows.Forms.Label();
		this.cmbDurationMonths = new System.Windows.Forms.ComboBox();
		this.txtDuration = new System.Windows.Forms.TextBox();
		this.lblDuration = new System.Windows.Forms.Label();
		this.lblPurchaseLimit = new System.Windows.Forms.Label();
		this.txtPurchaseLimit = new System.Windows.Forms.TextBox();
		this.lblDisc = new System.Windows.Forms.Label();
		this.txtDiscP = new System.Windows.Forms.TextBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
		this.GBShops = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblRedCard = new System.Windows.Forms.Label();
		this.rdoVisibleONAllShop = new System.Windows.Forms.RadioButton();
		this.chkRedCard = new System.Windows.Forms.CheckBox();
		this.rdoVisibleOnShop = new System.Windows.Forms.RadioButton();
		this.lblAutoActive = new System.Windows.Forms.Label();
		this.chkAutoActive = new System.Windows.Forms.CheckBox();
		this.lblIsSecurityOn = new System.Windows.Forms.Label();
		this.chkIsDefault = new System.Windows.Forms.CheckBox();
		this.chkIsSecurityOn = new System.Windows.Forms.CheckBox();
		this.chkActive = new System.Windows.Forms.CheckBox();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.txtDiscountPercentage = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.ltdDisc = new System.Windows.Forms.GroupBox();
		this.cmbDurationMonth = new System.Windows.Forms.ComboBox();
		this.LblDiscltd = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.chkDisclmt = new System.Windows.Forms.CheckBox();
		this.GrpGiveDiscount = new System.Windows.Forms.GroupBox();
		this.grdDiscount = new Janus.Windows.GridEX.GridEX();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.TabCustomerType = new System.Windows.Forms.TabControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.CachedcrptJewelleryCertificate1 = new Candela.CachedcrptJewelleryCertificate();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkWholeSale = new System.Windows.Forms.CheckBox();
		this.lblWholesale = new System.Windows.Forms.Label();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabPgCustomerType.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GrpDiscount.SuspendLayout();
		this.FlowLayoutPanel2.SuspendLayout();
		this.GBShops.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.ltdDisc.SuspendLayout();
		this.GrpGiveDiscount.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDiscount).BeginInit();
		this.TabCustomerType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnDelete;
		System.Drawing.Point location = new System.Drawing.Point(511, 0);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblName;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label2 = this.lblName;
		size = new System.Drawing.Size(111, 15);
		label2.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Customer Type Name";
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(125, 14);
		textBox.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(245, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 0;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblComments;
		location = new System.Drawing.Point(3, 26);
		label3.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label4 = this.lblComments;
		size = new System.Drawing.Size(112, 15);
		label4.Size = size;
		this.lblComments.TabIndex = 2;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label5 = this.lblDiscountPercentage;
		location = new System.Drawing.Point(3, 0);
		label5.Location = location;
		this.lblDiscountPercentage.Name = "lblDiscountPercentage";
		System.Windows.Forms.Label label6 = this.lblDiscountPercentage;
		size = new System.Drawing.Size(112, 15);
		label6.Size = size;
		this.lblDiscountPercentage.TabIndex = 0;
		this.lblDiscountPercentage.Text = "Discount%";
		this.TabPgCustomerType.Controls.Add(this.GroupBox2);
		this.TabPgCustomerType.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerType = this.TabPgCustomerType;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerType.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerType2 = this.TabPgCustomerType;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerType2.Margin = margin;
		this.TabPgCustomerType.Name = "TabPgCustomerType";
		System.Windows.Forms.TabPage tabPgCustomerType3 = this.TabPgCustomerType;
		size = new System.Drawing.Size(1020, 535);
		tabPgCustomerType3.Size = size;
		this.TabPgCustomerType.TabIndex = 0;
		this.TabPgCustomerType.Text = "Customer Type";
		this.TabPgCustomerType.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 239);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 290);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.GroupBox1.Controls.Add(this.GrpDiscount);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel2);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel1);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.ltdDisc);
		this.GroupBox1.Controls.Add(this.GrpGiveDiscount);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 232);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GrpDiscount.Controls.Add(this.lblDiscountInfo);
		this.GrpDiscount.Controls.Add(this.cmbDurationMonths);
		this.GrpDiscount.Controls.Add(this.txtDuration);
		this.GrpDiscount.Controls.Add(this.lblDuration);
		this.GrpDiscount.Controls.Add(this.lblPurchaseLimit);
		this.GrpDiscount.Controls.Add(this.txtPurchaseLimit);
		this.GrpDiscount.Controls.Add(this.lblDisc);
		this.GrpDiscount.Controls.Add(this.txtDiscP);
		this.GrpDiscount.Controls.Add(this.chkDiscount);
		System.Windows.Forms.GroupBox grpDiscount = this.GrpDiscount;
		location = new System.Drawing.Point(735, 14);
		grpDiscount.Location = location;
		this.GrpDiscount.Name = "GrpDiscount";
		System.Windows.Forms.GroupBox grpDiscount2 = this.GrpDiscount;
		size = new System.Drawing.Size(260, 161);
		grpDiscount2.Size = size;
		this.GrpDiscount.TabIndex = 4;
		this.GrpDiscount.TabStop = false;
		this.lblDiscountInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblDiscountInfo;
		location = new System.Drawing.Point(6, 75);
		label7.Location = location;
		this.lblDiscountInfo.Name = "lblDiscountInfo";
		System.Windows.Forms.Label label8 = this.lblDiscountInfo;
		size = new System.Drawing.Size(236, 41);
		label8.Size = size;
		this.lblDiscountInfo.TabIndex = 12;
		this.lblDiscountInfo.Text = "Label5";
		this.cmbDurationMonths.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDurationMonths.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDurationMonths;
		location = new System.Drawing.Point(130, 95);
		comboBox.Location = location;
		this.cmbDurationMonths.Name = "cmbDurationMonths";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDurationMonths;
		size = new System.Drawing.Size(111, 21);
		comboBox2.Size = size;
		this.cmbDurationMonths.TabIndex = 11;
		this.cmbDurationMonths.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtDuration;
		location = new System.Drawing.Point(130, 134);
		textBox3.Location = location;
		this.txtDuration.MaxLength = 8;
		this.txtDuration.Name = "txtDuration";
		System.Windows.Forms.TextBox textBox4 = this.txtDuration;
		size = new System.Drawing.Size(111, 20);
		textBox4.Size = size;
		this.txtDuration.TabIndex = 10;
		this.txtDuration.Tag = "";
		this.txtDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDuration.Visible = false;
		System.Windows.Forms.Label label9 = this.lblDuration;
		location = new System.Drawing.Point(5, 101);
		label9.Location = location;
		this.lblDuration.Name = "lblDuration";
		System.Windows.Forms.Label label10 = this.lblDuration;
		size = new System.Drawing.Size(120, 15);
		label10.Size = size;
		this.lblDuration.TabIndex = 9;
		this.lblDuration.Text = "Duration Month(s)";
		this.lblDuration.Visible = false;
		System.Windows.Forms.Label label11 = this.lblPurchaseLimit;
		location = new System.Drawing.Point(5, 54);
		label11.Location = location;
		this.lblPurchaseLimit.Name = "lblPurchaseLimit";
		System.Windows.Forms.Label label12 = this.lblPurchaseLimit;
		size = new System.Drawing.Size(80, 15);
		label12.Size = size;
		this.lblPurchaseLimit.TabIndex = 7;
		this.lblPurchaseLimit.Text = "Purchase Limit";
		System.Windows.Forms.TextBox textBox5 = this.txtPurchaseLimit;
		location = new System.Drawing.Point(130, 48);
		textBox5.Location = location;
		this.txtPurchaseLimit.MaxLength = 8;
		this.txtPurchaseLimit.Name = "txtPurchaseLimit";
		System.Windows.Forms.TextBox textBox6 = this.txtPurchaseLimit;
		size = new System.Drawing.Size(111, 20);
		textBox6.Size = size;
		this.txtPurchaseLimit.TabIndex = 8;
		this.txtPurchaseLimit.Tag = "";
		this.txtPurchaseLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label13 = this.lblDisc;
		location = new System.Drawing.Point(5, 24);
		label13.Location = location;
		this.lblDisc.Name = "lblDisc";
		System.Windows.Forms.Label label14 = this.lblDisc;
		size = new System.Drawing.Size(59, 15);
		label14.Size = size;
		this.lblDisc.TabIndex = 5;
		this.lblDisc.Text = "Discount%";
		System.Windows.Forms.TextBox textBox7 = this.txtDiscP;
		location = new System.Drawing.Point(130, 19);
		textBox7.Location = location;
		this.txtDiscP.MaxLength = 8;
		this.txtDiscP.Name = "txtDiscP";
		System.Windows.Forms.TextBox textBox8 = this.txtDiscP;
		size = new System.Drawing.Size(111, 20);
		textBox8.Size = size;
		this.txtDiscP.TabIndex = 6;
		this.txtDiscP.Tag = "";
		this.txtDiscP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkDiscount.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDiscount;
		location = new System.Drawing.Point(6, 0);
		checkBox.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDiscount;
		size = new System.Drawing.Size(92, 17);
		checkBox2.Size = size;
		this.chkDiscount.TabIndex = 3;
		this.chkDiscount.Text = "Discount Limit";
		this.chkDiscount.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel2.Controls.Add(this.GBShops);
		this.FlowLayoutPanel2.Controls.Add(this.chkActive);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel2;
		location = new System.Drawing.Point(385, 14);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel2;
		size = new System.Drawing.Size(220, 203);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel2.TabIndex = 14;
		this.GBShops.Controls.Add(this.chkWholeSale);
		this.GBShops.Controls.Add(this.lblWholesale);
		this.GBShops.Controls.Add(this.Label4);
		this.GBShops.Controls.Add(this.Label3);
		this.GBShops.Controls.Add(this.Label2);
		this.GBShops.Controls.Add(this.lblRedCard);
		this.GBShops.Controls.Add(this.rdoVisibleONAllShop);
		this.GBShops.Controls.Add(this.chkRedCard);
		this.GBShops.Controls.Add(this.rdoVisibleOnShop);
		this.GBShops.Controls.Add(this.lblAutoActive);
		this.GBShops.Controls.Add(this.chkAutoActive);
		this.GBShops.Controls.Add(this.lblIsSecurityOn);
		this.GBShops.Controls.Add(this.chkIsDefault);
		this.GBShops.Controls.Add(this.chkIsSecurityOn);
		System.Windows.Forms.GroupBox gBShops = this.GBShops;
		location = new System.Drawing.Point(3, 3);
		gBShops.Location = location;
		this.GBShops.Name = "GBShops";
		System.Windows.Forms.GroupBox gBShops2 = this.GBShops;
		size = new System.Drawing.Size(213, 161);
		gBShops2.Size = size;
		this.GBShops.TabIndex = 0;
		this.GBShops.TabStop = false;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(5, 67);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(128, 15);
		label16.Size = size;
		this.Label4.TabIndex = 22;
		this.Label4.Text = "Default Customer Type";
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(5, 42);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(129, 15);
		label18.Size = size;
		this.Label3.TabIndex = 21;
		this.Label3.Text = "Visible On Own Shop";
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(5, 16);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(129, 15);
		label20.Size = size;
		this.Label2.TabIndex = 20;
		this.Label2.Text = "Visible On All Shops";
		System.Windows.Forms.Label label21 = this.lblRedCard;
		location = new System.Drawing.Point(6, 142);
		label21.Location = location;
		this.lblRedCard.Name = "lblRedCard";
		System.Windows.Forms.Label label22 = this.lblRedCard;
		size = new System.Drawing.Size(65, 15);
		label22.Size = size;
		this.lblRedCard.TabIndex = 24;
		this.lblRedCard.Text = "Red Card ";
		this.rdoVisibleONAllShop.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoVisibleONAllShop;
		location = new System.Drawing.Point(160, 19);
		radioButton.Location = location;
		this.rdoVisibleONAllShop.Name = "rdoVisibleONAllShop";
		this.rdoVisibleONAllShop.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.RadioButton radioButton2 = this.rdoVisibleONAllShop;
		size = new System.Drawing.Size(14, 13);
		radioButton2.Size = size;
		this.rdoVisibleONAllShop.TabIndex = 0;
		this.rdoVisibleONAllShop.UseVisualStyleBackColor = true;
		this.chkRedCard.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkRedCard;
		location = new System.Drawing.Point(115, 143);
		checkBox3.Location = location;
		this.chkRedCard.Name = "chkRedCard";
		this.chkRedCard.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox4 = this.chkRedCard;
		size = new System.Drawing.Size(59, 17);
		checkBox4.Size = size;
		this.chkRedCard.TabIndex = 23;
		this.chkRedCard.Text = "           ";
		this.chkRedCard.UseVisualStyleBackColor = true;
		this.rdoVisibleOnShop.AutoSize = true;
		this.rdoVisibleOnShop.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoVisibleOnShop;
		location = new System.Drawing.Point(159, 42);
		radioButton3.Location = location;
		this.rdoVisibleOnShop.Name = "rdoVisibleOnShop";
		this.rdoVisibleOnShop.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.RadioButton radioButton4 = this.rdoVisibleOnShop;
		size = new System.Drawing.Size(14, 13);
		radioButton4.Size = size;
		this.rdoVisibleOnShop.TabIndex = 1;
		this.rdoVisibleOnShop.TabStop = true;
		this.rdoVisibleOnShop.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label23 = this.lblAutoActive;
		location = new System.Drawing.Point(5, 123);
		label23.Location = location;
		this.lblAutoActive.Name = "lblAutoActive";
		System.Windows.Forms.Label label24 = this.lblAutoActive;
		size = new System.Drawing.Size(65, 15);
		label24.Size = size;
		this.lblAutoActive.TabIndex = 25;
		this.lblAutoActive.Text = "Auto Active";
		this.chkAutoActive.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAutoActive;
		location = new System.Drawing.Point(115, 123);
		checkBox5.Location = location;
		this.chkAutoActive.Name = "chkAutoActive";
		this.chkAutoActive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox6 = this.chkAutoActive;
		size = new System.Drawing.Size(59, 17);
		checkBox6.Size = size;
		this.chkAutoActive.TabIndex = 25;
		this.chkAutoActive.Text = "           ";
		this.chkAutoActive.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label25 = this.lblIsSecurityOn;
		location = new System.Drawing.Point(5, 86);
		label25.Location = location;
		this.lblIsSecurityOn.Name = "lblIsSecurityOn";
		System.Windows.Forms.Label label26 = this.lblIsSecurityOn;
		size = new System.Drawing.Size(65, 15);
		label26.Size = size;
		this.lblIsSecurityOn.TabIndex = 19;
		this.lblIsSecurityOn.Text = "Security On";
		this.chkIsDefault.AutoSize = true;
		this.chkIsDefault.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkIsDefault;
		location = new System.Drawing.Point(159, 67);
		checkBox7.Location = location;
		this.chkIsDefault.Name = "chkIsDefault";
		System.Windows.Forms.CheckBox checkBox8 = this.chkIsDefault;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkIsDefault.TabIndex = 2;
		this.chkIsDefault.UseVisualStyleBackColor = true;
		this.chkIsSecurityOn.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkIsSecurityOn;
		location = new System.Drawing.Point(115, 85);
		checkBox9.Location = location;
		this.chkIsSecurityOn.Name = "chkIsSecurityOn";
		this.chkIsSecurityOn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox10 = this.chkIsSecurityOn;
		size = new System.Drawing.Size(59, 17);
		checkBox10.Size = size;
		this.chkIsSecurityOn.TabIndex = 3;
		this.chkIsSecurityOn.Text = "           ";
		this.chkIsSecurityOn.UseVisualStyleBackColor = true;
		this.chkActive.AutoSize = true;
		this.chkActive.Checked = true;
		this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkActive;
		location = new System.Drawing.Point(3, 170);
		checkBox11.Location = location;
		this.chkActive.Name = "chkActive";
		System.Windows.Forms.CheckBox checkBox12 = this.chkActive;
		size = new System.Drawing.Size(56, 17);
		checkBox12.Size = size;
		this.chkActive.TabIndex = 1;
		this.chkActive.Text = "Active";
		this.chkActive.UseVisualStyleBackColor = true;
		this.chkActive.Visible = false;
		this.FlowLayoutPanel1.Controls.Add(this.lblDiscountPercentage);
		this.FlowLayoutPanel1.Controls.Add(this.txtDiscountPercentage);
		this.FlowLayoutPanel1.Controls.Add(this.lblComments);
		this.FlowLayoutPanel1.Controls.Add(this.txtComments);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(3, 99);
		flowLayoutPanel3.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(376, 118);
		flowLayoutPanel4.Size = size;
		this.FlowLayoutPanel1.TabIndex = 13;
		System.Windows.Forms.TextBox textBox9 = this.txtDiscountPercentage;
		location = new System.Drawing.Point(121, 3);
		textBox9.Location = location;
		this.txtDiscountPercentage.MaxLength = 8;
		this.txtDiscountPercentage.Name = "txtDiscountPercentage";
		System.Windows.Forms.TextBox textBox10 = this.txtDiscountPercentage;
		size = new System.Drawing.Size(245, 20);
		textBox10.Size = size;
		this.txtDiscountPercentage.TabIndex = 0;
		this.txtDiscountPercentage.Tag = "";
		this.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtComments;
		location = new System.Drawing.Point(121, 29);
		textBox11.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox12 = this.txtComments;
		size = new System.Drawing.Size(245, 86);
		textBox12.Size = size;
		this.txtComments.TabIndex = 1;
		this.Panel2.Controls.Add(this.lblSortOrder);
		this.Panel2.Controls.Add(this.txtSortOrder);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(3, 62);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(367, 29);
		panel5.Size = size;
		this.Panel2.TabIndex = 2;
		System.Windows.Forms.Label label27 = this.lblSortOrder;
		location = new System.Drawing.Point(2, 2);
		label27.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label28 = this.lblSortOrder;
		size = new System.Drawing.Size(61, 18);
		label28.Size = size;
		this.lblSortOrder.TabIndex = 0;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.TextBox textBox13 = this.txtSortOrder;
		location = new System.Drawing.Point(122, 4);
		textBox13.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox14 = this.txtSortOrder;
		size = new System.Drawing.Size(245, 20);
		textBox14.Size = size;
		this.txtSortOrder.TabIndex = 1;
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.ltdDisc.Controls.Add(this.cmbDurationMonth);
		this.ltdDisc.Controls.Add(this.LblDiscltd);
		this.ltdDisc.Controls.Add(this.Label7);
		this.ltdDisc.Controls.Add(this.Label6);
		this.ltdDisc.Controls.Add(this.TextBox2);
		this.ltdDisc.Controls.Add(this.TextBox1);
		this.ltdDisc.Controls.Add(this.chkDisclmt);
		System.Windows.Forms.GroupBox groupBox5 = this.ltdDisc;
		location = new System.Drawing.Point(611, 17);
		groupBox5.Location = location;
		this.ltdDisc.Name = "ltdDisc";
		System.Windows.Forms.GroupBox groupBox6 = this.ltdDisc;
		size = new System.Drawing.Size(241, 161);
		groupBox6.Size = size;
		this.ltdDisc.TabIndex = 10;
		this.ltdDisc.TabStop = false;
		this.cmbDurationMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDurationMonth.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDurationMonth;
		location = new System.Drawing.Point(121, 85);
		comboBox3.Location = location;
		this.cmbDurationMonth.Name = "cmbDurationMonth";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDurationMonth;
		size = new System.Drawing.Size(100, 21);
		comboBox4.Size = size;
		this.cmbDurationMonth.TabIndex = 8;
		System.Windows.Forms.Label lblDiscltd = this.LblDiscltd;
		location = new System.Drawing.Point(7, 28);
		lblDiscltd.Location = location;
		this.LblDiscltd.Name = "LblDiscltd";
		System.Windows.Forms.Label lblDiscltd2 = this.LblDiscltd;
		size = new System.Drawing.Size(78, 17);
		lblDiscltd2.Size = size;
		this.LblDiscltd.TabIndex = 7;
		this.LblDiscltd.Text = "Discount(%)";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label7;
		location = new System.Drawing.Point(7, 85);
		label29.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label30 = this.Label7;
		size = new System.Drawing.Size(91, 13);
		label30.Size = size;
		this.Label7.TabIndex = 6;
		this.Label7.Text = "Duration Month(s)";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label6;
		location = new System.Drawing.Point(7, 57);
		label31.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label32 = this.Label6;
		size = new System.Drawing.Size(75, 13);
		label32.Size = size;
		this.Label6.TabIndex = 5;
		this.Label6.Text = "Up to Quantity";
		System.Windows.Forms.TextBox textBox15 = this.TextBox2;
		location = new System.Drawing.Point(121, 54);
		textBox15.Location = location;
		this.TextBox2.MaxLength = 8;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox16 = this.TextBox2;
		size = new System.Drawing.Size(100, 20);
		textBox16.Size = size;
		this.TextBox2.TabIndex = 3;
		this.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.TextBox1;
		location = new System.Drawing.Point(121, 25);
		textBox17.Location = location;
		this.TextBox1.MaxLength = 8;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox18 = this.TextBox1;
		size = new System.Drawing.Size(100, 20);
		textBox18.Size = size;
		this.TextBox1.TabIndex = 2;
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkDisclmt.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkDisclmt;
		location = new System.Drawing.Point(8, 0);
		checkBox13.Location = location;
		this.chkDisclmt.Name = "chkDisclmt";
		System.Windows.Forms.CheckBox checkBox14 = this.chkDisclmt;
		size = new System.Drawing.Size(92, 17);
		checkBox14.Size = size;
		this.chkDisclmt.TabIndex = 0;
		this.chkDisclmt.Text = "Discount Limit";
		this.chkDisclmt.UseVisualStyleBackColor = true;
		this.GrpGiveDiscount.Controls.Add(this.grdDiscount);
		System.Windows.Forms.GroupBox grpGiveDiscount = this.GrpGiveDiscount;
		location = new System.Drawing.Point(612, 11);
		grpGiveDiscount.Location = location;
		this.GrpGiveDiscount.Name = "GrpGiveDiscount";
		System.Windows.Forms.GroupBox grpGiveDiscount2 = this.GrpGiveDiscount;
		size = new System.Drawing.Size(371, 214);
		grpGiveDiscount2.Size = size;
		this.GrpGiveDiscount.TabIndex = 2;
		this.GrpGiveDiscount.TabStop = false;
		this.GrpGiveDiscount.Text = "Give Discount ";
		this.grdDiscount.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDiscount.EmptyRows = true;
		this.grdDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDiscount.GroupByBoxVisible = false;
		this.grdDiscount.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDiscount;
		location = new System.Drawing.Point(7, 18);
		gridEX.Location = location;
		this.grdDiscount.Name = "grdDiscount";
		this.grdDiscount.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDiscount;
		size = new System.Drawing.Size(357, 187);
		gridEX2.Size = size;
		this.grdDiscount.TabIndex = 9;
		this.grdDiscount.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDiscount.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Label label33 = this.lblCode;
		location = new System.Drawing.Point(6, 42);
		label33.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label34 = this.lblCode;
		size = new System.Drawing.Size(111, 18);
		label34.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Customer Type Code";
		System.Windows.Forms.TextBox textBox19 = this.txtCode;
		location = new System.Drawing.Point(125, 40);
		textBox19.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox20 = this.txtCode;
		size = new System.Drawing.Size(245, 20);
		textBox20.Size = size;
		this.txtCode.TabIndex = 1;
		this.txtCode.Tag = "IsRequired";
		this.TabCustomerType.Controls.Add(this.TabPgCustomerType);
		System.Windows.Forms.TabControl tabCustomerType = this.TabCustomerType;
		location = new System.Drawing.Point(0, -1);
		tabCustomerType.Location = location;
		System.Windows.Forms.TabControl tabCustomerType2 = this.TabCustomerType;
		margin = new System.Windows.Forms.Padding(0);
		tabCustomerType2.Margin = margin;
		this.TabCustomerType.Name = "TabCustomerType";
		System.Windows.Forms.TabControl tabCustomerType3 = this.TabCustomerType;
		location = new System.Drawing.Point(0, 0);
		tabCustomerType3.Padding = location;
		this.TabCustomerType.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerType4 = this.TabCustomerType;
		size = new System.Drawing.Size(1028, 561);
		tabCustomerType4.Size = size;
		this.TabCustomerType.TabIndex = 0;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 244);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TabStop = false;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.chkWholeSale.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkWholeSale;
		location = new System.Drawing.Point(115, 103);
		checkBox15.Location = location;
		this.chkWholeSale.Name = "chkWholeSale";
		this.chkWholeSale.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox16 = this.chkWholeSale;
		size = new System.Drawing.Size(59, 17);
		checkBox16.Size = size;
		this.chkWholeSale.TabIndex = 29;
		this.chkWholeSale.Text = "           ";
		this.chkWholeSale.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label35 = this.lblWholesale;
		location = new System.Drawing.Point(5, 104);
		label35.Location = location;
		this.lblWholesale.Name = "lblWholesale";
		System.Windows.Forms.Label label36 = this.lblWholesale;
		size = new System.Drawing.Size(65, 15);
		label36.Size = size;
		this.lblWholesale.TabIndex = 28;
		this.lblWholesale.Text = "Wholesale";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(983, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		this.UiCtrlGridBar2.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerType);
		this.KeyPreview = true;
		this.Name = "frmCustomerType";
		this.Text = "Customer Types";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgCustomerType.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GrpDiscount.ResumeLayout(false);
		this.GrpDiscount.PerformLayout();
		this.FlowLayoutPanel2.ResumeLayout(false);
		this.FlowLayoutPanel2.PerformLayout();
		this.GBShops.ResumeLayout(false);
		this.GBShops.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ltdDisc.ResumeLayout(false);
		this.ltdDisc.PerformLayout();
		this.GrpGiveDiscount.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDiscount).EndInit();
		this.TabCustomerType.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			cmbDurationMonth.Items.Add("1");
			cmbDurationMonths.Items.Add("1");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error while populating drop down:" + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				try
				{
					DataTable all = new CustomerTypeDAL().GetAll();
					grdAllRecords.DataSource = all;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings("grdAllRecords");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdDiscount", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
				{
					try
					{
						LineItemDAL lineItemDAL = new LineItemDAL();
						DataTable dataSource = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"))) ? new DAL.DALReports().GetDataTable("Select line_item_id,field_name As [Line Item Name],0 as [Discount %] from dbo.tblDefLineItems") : new DAL.DALReports().GetDataTable("Select line_item_id,field_name As [Line Item Name],0.00 as [Discount %] from dbo.tblDefLineItems"));
						grdDiscount.DataSource = dataSource;
						grdDiscount.RetrieveStructure();
						ApplyGridSettings("grdDiscount");
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					grdDiscount.Visible = false;
				}
			}
			ModUtlGlobalFunctions.AddCustomerTypeListToHashTable();
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[25].Caption = "Wholesale";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdAllRecords", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 175;
				grdAllRecords.RootTable.Columns[2].Width = 125;
				grdAllRecords.RootTable.Columns[4].Width = 60;
				grdAllRecords.RootTable.Columns[7].Width = 60;
				grdAllRecords.RootTable.Columns[7].FormatString = "";
				grdAllRecords.RootTable.Columns[8].Width = 50;
				grdAllRecords.RootTable.Columns[9].Width = 100;
				grdAllRecords.RootTable.Columns[9].FormatString = "";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[23].FormatString = "";
					grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[24].FormatString = "";
					grdAllRecords.RootTable.Columns[16].Visible = true;
					grdAllRecords.RootTable.Columns[24].Visible = true;
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[10].Width = 100;
					grdAllRecords.RootTable.Columns[11].Width = 100;
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[17].FormatString = Strings.Format(Math.Round(Conversion.Val(grdAllRecords.GetValue(17).ToString()), 0), Conversions.ToString(0));
					grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = false;
				}
				else if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					grdAllRecords.RootTable.Columns[10].Width = 100;
					grdAllRecords.RootTable.Columns[11].Width = 100;
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[17].FormatString = Strings.Format(Math.Round(Conversion.Val(grdAllRecords.GetValue(17).ToString()), 0), Conversions.ToString(0));
					grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[18].FormatString = "";
					grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[16].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = false;
				}
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("config_red_card");
				GridEXColumn gridEXColumn = grdAllRecords.RootTable.Columns[14];
				bool result = gridEXColumn.Visible;
				bool.TryParse(systemConfigurationValue, out result);
				gridEXColumn.Visible = result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdDiscount", TextCompare: false) == 0)
			{
				grdDiscount.RootTable.Columns[0].FormatString = "";
				grdDiscount.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdDiscount.RootTable.Columns[1].Width = 175;
				grdDiscount.RootTable.Columns[1].Selectable = false;
				grdDiscount.RootTable.Columns[2].Width = 80;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint")))
				{
					grdDiscount.RootTable.Columns[2].FormatString = Strings.Format(Math.Round(Conversion.Val(grdDiscount.GetValue(2).ToString()), 4), "###,###,##0." + new string('0', 4));
					grdDiscount.RootTable.Columns[2].MaxLength = 8;
				}
				else
				{
					grdDiscount.RootTable.Columns[2].FormatString = "";
					grdDiscount.RootTable.Columns[2].MaxLength = 8;
				}
			}
			else
			{
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].Width = 60;
				grdAllRecords.RootTable.Columns[3].FormatString = "";
			}
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmDefMembershipTypes.ToString() + "' AND [Control Name] like 'grdAllRecords%'");
			grdAllRecords.RootTable.Columns[19].FormatString = "";
			grdAllRecords.RootTable.Columns[21].FormatString = "";
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtName.Text = string.Empty;
			txtCode.Text = string.Empty;
			txtSortOrder.Text = Conversions.ToString(0);
			txtComments.Text = string.Empty;
			txtDiscountPercentage.Text = string.Empty;
			chkIsDefault.Checked = false;
			rdoVisibleOnShop.Checked = true;
			grdDiscount.Refresh();
			ActiveControl = txtName;
			chkIsSecurityOn.Checked = false;
			rdoVisibleONAllShop.Checked = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
			{
				GetAllRecords("grdDiscount");
			}
			chkRedCard.Checked = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				chkRedCard.Visible = false;
			}
			lblRedCard.Visible = chkRedCard.Visible;
			chkAutoActive.Checked = false;
			chkWholeSale.Checked = false;
			txtDiscP.Enabled = false;
			txtDuration.Enabled = false;
			txtPurchaseLimit.Enabled = false;
			chkDiscount.Checked = false;
			txtDiscP.Text = string.Empty;
			txtPurchaseLimit.Text = string.Empty;
			txtDuration.Text = string.Empty;
			cmbDurationMonths.Enabled = false;
			TextBox1.Enabled = false;
			TextBox2.Enabled = false;
			cmbDurationMonth.Enabled = false;
			chkDisclmt.Checked = false;
			TextBox1.Text = string.Empty;
			TextBox2.Text = string.Empty;
			cmbDurationMonth.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				txtSortOrder.Text = Conversions.ToString(0);
			}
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
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtSortOrder.Text.Trim()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					txtSortOrder.Focus();
					return false;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscountPercentage.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtDiscountPercentage.Text.Trim())) | (checked((int)Math.Round(Conversion.Val(txtDiscountPercentage.Text.Trim()))) < 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					txtDiscountPercentage.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
				{
					ds = GetData().ToString();
					if (ds.Length > 250)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageFiledLength"));
						return false;
					}
				}
				if ((chkIsSecurityOn.Checked && rdoVisibleONAllShop.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0) ? true : false)
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ((Mode != global::Utility.Utility.EnumDataMode.New) ? ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGiftVoucherWithAllShopUpdatePrompt"), MessageBoxDefaultButton.Button1) : ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGiftVoucherWithAllShopSavePrompt"), MessageBoxDefaultButton.Button1));
					if (dialogResult == DialogResult.No)
					{
						return false;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType"), "1", TextCompare: false) == 0)
				{
					if (chkDisclmt.Checked)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox1.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox1.Text.Trim(), "0", TextCompare: false) == 0))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateCTypeDiscP"));
							TextBox1.Focus();
							return false;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text.Trim(), "0", TextCompare: false) == 0))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("Enter Quantity Limit"));
							TextBox2.Focus();
							return false;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDurationMonth.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDurationMonth.Text.Trim(), "0", TextCompare: false) == 0))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateCTypeDuration"));
							cmbDurationMonth.Focus();
							return false;
						}
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox1.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(TextBox1.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						TextBox1.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(TextBox2.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						TextBox2.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDurationMonth.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(cmbDurationMonth.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						cmbDurationMonth.Focus();
						return false;
					}
				}
				else if ((global::Utility.Utility.blnIsLoyaltyClubOn | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType"), "3", TextCompare: false) == 0)) && chkDiscount.Checked)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscP.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscP.Text.Trim(), "0", TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateCTypeDiscP"));
						txtDiscP.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text.Trim(), "0", TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateCTypePL"));
						txtPurchaseLimit.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscP.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtDiscP.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtDiscP.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtPurchaseLimit.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtPurchaseLimit.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDuration.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtDuration.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtDuration.Focus();
						return false;
					}
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && chkRedCard.Checked && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new CustomerTypeDAL().IsValidRedCardType(mobjModel), false, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRedCardType"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new CustomerTypeDAL().IsValidateForDelete(mobjModel);
			}
			new CustomerTypeDAL().IsValidateForSave(mobjModel);
			if (chkIsDefault.Checked)
			{
				new CustomerTypeDAL().IsValidateForUpdate(mobjModel);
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
			{
				ds = GetData().ToString();
			}
			mobjModel = new CustomerType();
			CustomerType customerType = mobjModel;
			customerType.customer_type_id = intPkId;
			customerType.customer_type_name = txtName.Text.Trim();
			customerType.customer_type_code = txtCode.Text.Trim();
			customerType.discount_percentage = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscountPercentage.Text.Trim(), "", TextCompare: false) == 0, 0, txtDiscountPercentage.Text.Trim()));
			customerType.percentage_code = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
			{
				customerType.comments = ds;
			}
			else
			{
				customerType.comments = txtComments.Text.Trim();
			}
			customerType.IsVisibleONAllShops = Conversions.ToBoolean(Interaction.IIf(rdoVisibleOnShop.Checked, false, true));
			customerType.sort_order = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), "", TextCompare: false) == 0, 0, txtSortOrder.Text.Trim()));
			customerType.default_type = Conversions.ToInteger(Interaction.IIf(chkIsDefault.Checked, 1, 0));
			customerType.IsRedCardType = Conversions.ToBoolean(Interaction.IIf(chkRedCard.Checked, 1, 0));
			customerType.IsWholeSale = Conversions.ToBoolean(Interaction.IIf(chkWholeSale.Checked, 1, 0));
			customerType.IsAutoActivate = Conversions.ToBoolean(Interaction.IIf(chkAutoActive.Checked, 1, 0));
			customerType.IsSecurityOn = 0 - (chkIsSecurityOn.Checked ? 1 : 0);
			customerType.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			customerType.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			customerType.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			customerType.EditedDate = CBOCollectionDAL.GetServerDateTime();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: false) == 0)
			{
				customerType.IsEmployeeDisc = chkDisclmt.Checked;
				customerType.QtyLimit = Conversions.ToDecimal(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text.Trim(), "", TextCompare: false) == 0) | !chkDisclmt.Checked, 0, TextBox2.Text.Trim()));
				customerType.DurationMonths = Conversions.ToInteger(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDurationMonth.Text.Trim(), "", TextCompare: false) == 0) | !chkDisclmt.Checked, 0, cmbDurationMonth.Text.Trim()));
				customerType.discount_percentage = Conversions.ToDouble(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox1.Text.Trim(), "", TextCompare: false) == 0) | !chkDisclmt.Checked, 0, TextBox1.Text.Trim()));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: false) == 0)
			{
				customerType.IsEmployeeDisc = chkDiscount.Checked;
				customerType.PurchaseLimit = Conversions.ToDecimal(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text.Trim(), "", TextCompare: false) == 0) | !chkDiscount.Checked, 0, txtPurchaseLimit.Text.Trim()));
				customerType.DiscountDuration = 12;
				customerType.discount_percentage = Conversions.ToDouble(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscP.Text.Trim(), "", TextCompare: false) == 0) | !chkDiscount.Checked, 0, txtDiscP.Text.Trim()));
			}
			else if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				customerType.IsEmployeeDisc = chkDiscount.Checked;
				customerType.PurchaseLimit = Conversions.ToDecimal(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text.Trim(), "", TextCompare: false) == 0) | !chkDiscount.Checked, 0, txtPurchaseLimit.Text.Trim()));
				customerType.DiscountDuration = 1;
				customerType.discount_percentage = Conversions.ToDouble(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscP.Text.Trim(), "", TextCompare: false) == 0) | !chkDiscount.Checked, 0, txtDiscP.Text.Trim()));
			}
			customerType.ActivityLog.ShopID = -1;
			customerType.ActivityLog.ScreenTitle = TabPgCustomerType.Text;
			customerType.ActivityLog.LogGroup = "Definition";
			customerType.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerType = null;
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
					if (dialogResult == DialogResult.Yes && new CustomerTypeDAL().Add(mobjModel, dt))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.customer_type_id, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						ReSetControls();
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
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDefaultType"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					chkIsDefault.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Code Already Exists", TextCompare: false) == 0)
					{
						txtCode.Focus();
					}
					else
					{
						txtName.Focus();
					}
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
					if (dialogResult == DialogResult.Yes && new CustomerTypeDAL().Update(mobjModel, dt))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.customer_type_id, TextCompare: false))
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
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDefaultType"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					chkIsDefault.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Code Already Exists", TextCompare: false) == 0)
					{
						txtCode.Focus();
					}
					else
					{
						txtName.Focus();
					}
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new CustomerTypeDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						GetAllRecords("grdDiscount");
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
						grdAllRecords_SelectionChanged(null, null);
					}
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmCustomerType_Activated(object sender, EventArgs e)
	{
	}

	private void frmCustomerType_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCustomerType_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Type");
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

	private void frmCustomerType_Leave(object sender, EventArgs e)
	{
	}

	private void frmCustomerType_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: false) != 0) ? true : false)
			{
				lblDiscountPercentage.Visible = false;
				txtDiscountPercentage.Visible = false;
				txtComments.Visible = false;
				lblComments.Visible = false;
				GetAllRecords("grdDiscount");
			}
			else
			{
				GrpGiveDiscount.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: false) == 0)
			{
				GrpGiveDiscount.Visible = false;
				GrpDiscount.Visible = false;
				ltdDisc.Visible = true;
				lblDiscountPercentage.Visible = false;
				txtDiscountPercentage.Visible = false;
				lblAutoActive.Visible = false;
				chkAutoActive.Visible = false;
				txtComments.Visible = false;
				lblComments.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: false) == 0)
			{
				lblDiscountPercentage.Visible = false;
				txtDiscountPercentage.Visible = false;
				GrpGiveDiscount.Visible = false;
				GrpDiscount.Location = GrpGiveDiscount.Location;
				lblAutoActive.Visible = true;
				chkAutoActive.Visible = true;
				ltdDisc.Visible = false;
				lblDiscountInfo.Text = "Financial Year (1st Jul to 30 Jun) Limit on Sales Amount";
				lblDiscountInfo.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			}
			else
			{
				ltdDisc.Visible = false;
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					lblDiscountPercentage.Visible = false;
					txtDiscountPercentage.Visible = false;
					GrpGiveDiscount.Visible = false;
					GrpDiscount.Location = GrpGiveDiscount.Location;
					lblAutoActive.Visible = true;
					chkAutoActive.Visible = true;
					ltdDisc.Visible = false;
					lblDiscountInfo.Text = "Monthly Sale Amount (From 1st to end of current month)";
					lblDiscountInfo.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
				}
				else
				{
					lblAutoActive.Visible = false;
					chkAutoActive.Visible = false;
					GrpDiscount.Visible = false;
					ltdDisc.Visible = false;
				}
			}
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

	private void frmCustomerType_Resize(object sender, EventArgs e)
	{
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
						txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
						txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
						txtDiscountPercentage.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
						txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(7).ToString())));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: false) == 0)
						{
							GetAllRecords("grdDiscount");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(5).ToString(), "", TextCompare: false) != 0)
							{
								string text = grdAllRecords.GetValue(5).ToString();
								string[] array = text.Split('|');
								for (int i = 0; i < array.Length - 1; i++)
								{
									string[] array2 = array[i].Split(',');
									GridEXRow[] rows = grdDiscount.GetRows();
									foreach (GridEXRow gridEXRow in rows)
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[0].Text, array2[0], TextCompare: false) == 0)
										{
											gridEXRow.BeginEdit();
											if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint")))
											{
												gridEXRow.Cells[2].Value = array2[1];
											}
											else
											{
												gridEXRow.Cells[2].Value = Math.Round(Conversion.Val(array2[1]));
											}
											gridEXRow.EndEdit();
										}
									}
								}
							}
							else
							{
								GetAllRecords("grdDiscount");
							}
						}
						else
						{
							txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
						}
						if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(EnumGridCustomerType.isVisibleOnAllShops.ToString()).ToString()), " ", grdAllRecords.GetValue(EnumGridCustomerType.isVisibleOnAllShops.ToString()).ToString())))
						{
							rdoVisibleONAllShop.Checked = true;
						}
						else
						{
							rdoVisibleOnShop.Checked = true;
						}
						chkIsDefault.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(6).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
						}
						else
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						}
						chkIsSecurityOn.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), " ", grdAllRecords.GetValue(13).ToString()));
						chkRedCard.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))), "False", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))));
						chkAutoActive.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))), "False", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))));
						chkDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))), "False", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))));
						txtDiscP.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(3).ToString()), 0)));
						txtPurchaseLimit.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(17).ToString()), " ", Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(17).ToString()), 0)));
						txtDuration.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), "1", grdAllRecords.GetValue(18).ToString()));
						cmbDurationMonths.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), " ", grdAllRecords.GetValue(18).ToString()));
						chkDisclmt.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))), "False", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))));
						TextBox1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(3).ToString()), 0)));
						TextBox2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(23).ToString()), " ", Math.Round(Conversions.ToDouble(grdAllRecords.GetValue(23).ToString()), 0)));
						cmbDurationMonth.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(24).ToString()), " ", grdAllRecords.GetValue(24).ToString()));
						chkWholeSale.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(25))), "False", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(25))));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPurchaseLimit.Text, "0", TextCompare: false) == 0)
						{
							chkDiscount.Checked = false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text, "0", TextCompare: false) == 0)
						{
							chkDisclmt.Checked = false;
							cmbDurationMonth.SelectedIndex = 0;
						}
						if (global::Utility.Utility.blnIsLoyaltyClubOn && new CustomerTypeDAL().IsValidatetoShowCampaignMembers(intPkId))
						{
							DataTable allLoadCustomers = new CustomerTypeDAL().GetAllLoadCustomers(intPkId);
							ApplyGridSettings("grdLoadCustomers");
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
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"";
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("LoadCustomers");
				oleDbDataAdapter.Fill(dataTable);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[0].Caption, "Member ID", TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidFileFormat"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSourceFileFormat"));
			btnSave_Click(null, null);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	private string GetData()
	{
		DataTable dataTable = (DataTable)grdDiscount.DataSource;
		dataTable.AcceptChanges();
		string text = string.Empty;
		foreach (DataRow row in dataTable.Rows)
		{
			if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Discount %"])), 0, RuntimeHelpers.GetObjectValue(row["Discount %"]))))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row["line_item_id"]));
				text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"))) ? (text + "," + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["Discount %"]))))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row["Discount %"])));
				text += "|";
			}
		}
		return text;
	}

	private string ClearLoadCustomerGrid()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("");
			ProjectData.ClearProjectError();
		}
		string result = default(string);
		return result;
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void rdoVisibleONAllShops_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = ModUtlGlobalFunctions.GetMessageString("gMsgrdoVisibleONAllShopsTitle");
			toolTip2.UseFading = true;
			toolTip2.UseAnimation = true;
			toolTip2.IsBalloon = true;
			toolTip2.ShowAlways = true;
			toolTip2.AutoPopDelay = 5000;
			toolTip2.InitialDelay = 1000;
			toolTip2.ToolTipIcon = ToolTipIcon.Info;
			toolTip2.ReshowDelay = 500;
			toolTip2.BackColor = Color.WhiteSmoke;
			toolTip2.IsBalloon = true;
			toolTip2.SetToolTip(rdoVisibleONAllShop, ModUtlGlobalFunctions.GetMessageString("gMsgrdoVisibleONAllShops"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdoVisibleOnOwnShop_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = ModUtlGlobalFunctions.GetMessageString("gMsgrdoVisibleOnOwnShopTitle");
			toolTip2.UseFading = true;
			toolTip2.UseAnimation = true;
			toolTip2.IsBalloon = true;
			toolTip2.ShowAlways = true;
			toolTip2.AutoPopDelay = 5000;
			toolTip2.InitialDelay = 1000;
			toolTip2.ToolTipIcon = ToolTipIcon.Info;
			toolTip2.ReshowDelay = 500;
			toolTip2.BackColor = Color.WhiteSmoke;
			toolTip2.IsBalloon = true;
			toolTip2.SetToolTip(rdoVisibleOnShop, ModUtlGlobalFunctions.GetMessageString("gMsgrdoVisibleOnOwnShop"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkIsSecurityOn_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = ModUtlGlobalFunctions.GetMessageString("gMsgchkIsSecurityOnTitle");
			toolTip2.UseFading = true;
			toolTip2.UseAnimation = true;
			toolTip2.IsBalloon = true;
			toolTip2.ShowAlways = true;
			toolTip2.AutoPopDelay = 5000;
			toolTip2.InitialDelay = 1000;
			toolTip2.ToolTipIcon = ToolTipIcon.Info;
			toolTip2.ReshowDelay = 500;
			toolTip2.BackColor = Color.WhiteSmoke;
			toolTip2.IsBalloon = true;
			toolTip2.SetToolTip(chkIsSecurityOn, ModUtlGlobalFunctions.GetMessageString("gMsgchkIsSecurityOnToolTip"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAutoActive_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = ModUtlGlobalFunctions.GetMessageString("gMsgChkIsAutoativateOnTitle");
			toolTip2.UseFading = true;
			toolTip2.UseAnimation = true;
			toolTip2.IsBalloon = true;
			toolTip2.ShowAlways = true;
			toolTip2.AutoPopDelay = 5000;
			toolTip2.InitialDelay = 1000;
			toolTip2.ToolTipIcon = ToolTipIcon.Info;
			toolTip2.ReshowDelay = 500;
			toolTip2.BackColor = Color.WhiteSmoke;
			toolTip2.IsBalloon = true;
			toolTip2.SetToolTip(chkAutoActive, ModUtlGlobalFunctions.GetMessageString("gMsgChkIsAutoativateOnToolTip"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDiscount.Checked)
			{
				txtDiscP.Enabled = true;
				txtDuration.Enabled = true;
				txtPurchaseLimit.Enabled = true;
				cmbDurationMonths.Enabled = true;
			}
			else
			{
				txtDiscP.Enabled = false;
				txtDuration.Enabled = false;
				txtPurchaseLimit.Enabled = false;
				cmbDurationMonths.Enabled = false;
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

	private void chkDisclmt_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDisclmt.Checked)
			{
				TextBox1.Enabled = true;
				TextBox2.Enabled = true;
				cmbDurationMonth.Enabled = true;
			}
			else
			{
				TextBox1.Enabled = false;
				TextBox2.Enabled = false;
				cmbDurationMonth.Enabled = false;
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
