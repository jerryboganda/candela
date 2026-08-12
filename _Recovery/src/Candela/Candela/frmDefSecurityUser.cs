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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefSecurityUser : Form, IGeneral
{
	private enum EnumGrid
	{
		UserID,
		GroupID,
		UserName,
		UserLogID,
		UserLogPassword,
		UserEmail,
		UserComments,
		ShopID,
		Shop,
		EndDate,
		ViewCostPirce,
		SystemLanguage,
		IsRightToLeft,
		IsWebUser,
		ApplyAdjustment,
		ApplyOpenAdjustment,
		RestrictPOSCustomerEntry,
		RestrictPOSProductEntry,
		AllowPOSDiscountEditing,
		AllowPOSPriceEditing,
		ShowSecondaryCost,
		ByPassBudgetLimit,
		ByPassRFIDRestriction,
		IsReplecatedShop,
		IsGlobalUser
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSecurityUser")]
	private TabControl _TabSecurityUser;

	[AccessedThroughProperty("TabPgSecurityUser")]
	private TabPage _TabPgSecurityUser;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cboGroup")]
	private ComboBox _cboGroup;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblUserName")]
	private Label _lblUserName;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("lblGroup")]
	private Label _lblGroup;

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

	[AccessedThroughProperty("lblEmail")]
	private Label _lblEmail;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("cboShopCode")]
	private ComboBox _cboShopCode;

	[AccessedThroughProperty("lblShopCode")]
	private Label _lblShopCode;

	[AccessedThroughProperty("lblEndDate")]
	private Label _lblEndDate;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("cboLanguage")]
	private ComboBox _cboLanguage;

	[AccessedThroughProperty("lblLanguage")]
	private Label _lblLanguage;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblConfirmPassword")]
	private Label _lblConfirmPassword;

	[AccessedThroughProperty("txtConfirmPassword")]
	private TextBox _txtConfirmPassword;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("chkIsRightToLeft")]
	private CheckBox _chkIsRightToLeft;

	[AccessedThroughProperty("chkEnableViewCostPrice")]
	private CheckBox _chkEnableViewCostPrice;

	[AccessedThroughProperty("chkIsWebUser")]
	private CheckBox _chkIsWebUser;

	[AccessedThroughProperty("chkApplyOpenAdjustment")]
	private CheckBox _chkApplyOpenAdjustment;

	[AccessedThroughProperty("chkApplyAdjustment")]
	private CheckBox _chkApplyAdjustment;

	[AccessedThroughProperty("chkAllowReleaseDownload")]
	private CheckBox _chkAllowReleaseDownload;

	[AccessedThroughProperty("chkHideStockInHelpWindow")]
	private CheckBox _chkHideStockInHelpWindow;

	[AccessedThroughProperty("chkAllowPOSPriceEditing")]
	private CheckBox _chkAllowPOSPriceEditing;

	[AccessedThroughProperty("chkAllowPOSDiscountEditing")]
	private CheckBox _chkAllowPOSDiscountEditing;

	[AccessedThroughProperty("ChkShowSecondaryCost")]
	private CheckBox _ChkShowSecondaryCost;

	[AccessedThroughProperty("ChkByPassPOLimit")]
	private CheckBox _ChkByPassPOLimit;

	[AccessedThroughProperty("chkByPassRFIDRestriction")]
	private CheckBox _chkByPassRFIDRestriction;

	[AccessedThroughProperty("chkglobaluser")]
	private CheckBox _chkglobaluser;

	private NameValueCollection mobjControlList;

	private SecurityUser mobjModel;

	private int intPkId;

	private global::Utility.Utility.EnumDataMode ModeStatus;

	internal virtual TabControl TabSecurityUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSecurityUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSecurityUser = value;
		}
	}

	internal virtual TabPage TabPgSecurityUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSecurityUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSecurityUser = value;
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

	internal virtual ComboBox cboGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboGroup_SelectedIndexChanged;
			if (_cboGroup != null)
			{
				_cboGroup.SelectedIndexChanged -= value2;
			}
			_cboGroup = value;
			if (_cboGroup != null)
			{
				_cboGroup.SelectedIndexChanged += value2;
			}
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

	internal virtual Label lblUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserName = value;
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

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserName = value;
		}
	}

	internal virtual Label lblGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroup = value;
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

	internal virtual Label lblEmail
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
			_lblEmail = value;
		}
	}

	internal virtual TextBox txtEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmail = value;
		}
	}

	internal virtual ComboBox cboShopCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShopCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShopCode = value;
		}
	}

	internal virtual Label lblShopCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopCode = value;
		}
	}

	internal virtual Label lblEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual ComboBox cboLanguage
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLanguage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboLanguage = value;
		}
	}

	internal virtual Label lblLanguage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLanguage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLanguage = value;
		}
	}

	internal virtual Label lblLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLoginID = value;
		}
	}

	internal virtual TextBox txtLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginID = value;
		}
	}

	internal virtual Label lblConfirmPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConfirmPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblConfirmPassword = value;
		}
	}

	internal virtual TextBox txtConfirmPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtConfirmPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtConfirmPassword = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual CheckBox chkIsRightToLeft
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsRightToLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsRightToLeft = value;
		}
	}

	internal virtual CheckBox chkEnableViewCostPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableViewCostPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnableViewCostPrice = value;
		}
	}

	internal virtual CheckBox chkIsWebUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsWebUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsWebUser = value;
		}
	}

	internal virtual CheckBox chkApplyOpenAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplyOpenAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkApplyOpenAdjustment = value;
		}
	}

	internal virtual CheckBox chkApplyAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplyAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkApplyAdjustment = value;
		}
	}

	internal virtual CheckBox chkAllowReleaseDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowReleaseDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowReleaseDownload = value;
		}
	}

	internal virtual CheckBox chkHideStockInHelpWindow
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideStockInHelpWindow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHideStockInHelpWindow = value;
		}
	}

	internal virtual CheckBox chkAllowPOSPriceEditing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowPOSPriceEditing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowPOSPriceEditing = value;
		}
	}

	internal virtual CheckBox chkAllowPOSDiscountEditing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowPOSDiscountEditing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowPOSDiscountEditing = value;
		}
	}

	internal virtual CheckBox ChkShowSecondaryCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkShowSecondaryCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkShowSecondaryCost = value;
		}
	}

	internal virtual CheckBox ChkByPassPOLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkByPassPOLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkByPassPOLimit = value;
		}
	}

	internal virtual CheckBox chkByPassRFIDRestriction
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkByPassRFIDRestriction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkByPassRFIDRestriction = value;
		}
	}

	internal virtual CheckBox chkglobaluser
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkglobaluser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkglobaluser_CheckedChanged;
			if (_chkglobaluser != null)
			{
				_chkglobaluser.CheckedChanged -= value2;
			}
			_chkglobaluser = value;
			if (_chkglobaluser != null)
			{
				_chkglobaluser.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDefSecurityUser()
	{
		base.FormClosed += frmDefSecurityUser_FormClosed;
		base.Resize += frmDefCity_Resize;
		base.Load += frmDefSecurityUser_Load;
		base.Activated += frmDefCity_Activated;
		base.KeyDown += frmDefSecurityGroup_KeyDown;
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
		this.TabSecurityUser = new System.Windows.Forms.TabControl();
		this.TabPgSecurityUser = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkglobaluser = new System.Windows.Forms.CheckBox();
		this.chkByPassRFIDRestriction = new System.Windows.Forms.CheckBox();
		this.ChkByPassPOLimit = new System.Windows.Forms.CheckBox();
		this.ChkShowSecondaryCost = new System.Windows.Forms.CheckBox();
		this.chkAllowPOSPriceEditing = new System.Windows.Forms.CheckBox();
		this.chkAllowPOSDiscountEditing = new System.Windows.Forms.CheckBox();
		this.chkAllowReleaseDownload = new System.Windows.Forms.CheckBox();
		this.chkHideStockInHelpWindow = new System.Windows.Forms.CheckBox();
		this.chkApplyOpenAdjustment = new System.Windows.Forms.CheckBox();
		this.chkApplyAdjustment = new System.Windows.Forms.CheckBox();
		this.chkIsWebUser = new System.Windows.Forms.CheckBox();
		this.chkIsRightToLeft = new System.Windows.Forms.CheckBox();
		this.chkEnableViewCostPrice = new System.Windows.Forms.CheckBox();
		this.lblConfirmPassword = new System.Windows.Forms.Label();
		this.txtConfirmPassword = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.cboLanguage = new System.Windows.Forms.ComboBox();
		this.lblLanguage = new System.Windows.Forms.Label();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.cboShopCode = new System.Windows.Forms.ComboBox();
		this.lblShopCode = new System.Windows.Forms.Label();
		this.lblEmail = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.cboGroup = new System.Windows.Forms.ComboBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblUserName = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.lblGroup = new System.Windows.Forms.Label();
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
		this.TabSecurityUser.SuspendLayout();
		this.TabPgSecurityUser.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSecurityUser.Controls.Add(this.TabPgSecurityUser);
		System.Windows.Forms.TabControl tabSecurityUser = this.TabSecurityUser;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSecurityUser.Location = location;
		System.Windows.Forms.TabControl tabSecurityUser2 = this.TabSecurityUser;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSecurityUser2.Margin = margin;
		this.TabSecurityUser.Name = "TabSecurityUser";
		System.Windows.Forms.TabControl tabSecurityUser3 = this.TabSecurityUser;
		location = new System.Drawing.Point(0, 0);
		tabSecurityUser3.Padding = location;
		this.TabSecurityUser.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSecurityUser4 = this.TabSecurityUser;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabSecurityUser4.Size = size;
		this.TabSecurityUser.TabIndex = 1;
		this.TabPgSecurityUser.Controls.Add(this.GroupBox2);
		this.TabPgSecurityUser.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSecurityUser = this.TabPgSecurityUser;
		location = new System.Drawing.Point(4, 22);
		tabPgSecurityUser.Location = location;
		System.Windows.Forms.TabPage tabPgSecurityUser2 = this.TabPgSecurityUser;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSecurityUser2.Margin = margin;
		this.TabPgSecurityUser.Name = "TabPgSecurityUser";
		System.Windows.Forms.TabPage tabPgSecurityUser3 = this.TabPgSecurityUser;
		size = new System.Drawing.Size(1020, 535);
		tabPgSecurityUser3.Size = size;
		this.TabPgSecurityUser.TabIndex = 0;
		this.TabPgSecurityUser.Text = "Users";
		this.TabPgSecurityUser.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 288);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 245);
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
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.chkglobaluser);
		this.GroupBox1.Controls.Add(this.chkByPassRFIDRestriction);
		this.GroupBox1.Controls.Add(this.ChkByPassPOLimit);
		this.GroupBox1.Controls.Add(this.ChkShowSecondaryCost);
		this.GroupBox1.Controls.Add(this.chkAllowPOSPriceEditing);
		this.GroupBox1.Controls.Add(this.chkAllowPOSDiscountEditing);
		this.GroupBox1.Controls.Add(this.chkAllowReleaseDownload);
		this.GroupBox1.Controls.Add(this.chkHideStockInHelpWindow);
		this.GroupBox1.Controls.Add(this.chkApplyOpenAdjustment);
		this.GroupBox1.Controls.Add(this.chkApplyAdjustment);
		this.GroupBox1.Controls.Add(this.chkIsWebUser);
		this.GroupBox1.Controls.Add(this.chkIsRightToLeft);
		this.GroupBox1.Controls.Add(this.chkEnableViewCostPrice);
		this.GroupBox1.Controls.Add(this.lblConfirmPassword);
		this.GroupBox1.Controls.Add(this.txtConfirmPassword);
		this.GroupBox1.Controls.Add(this.lblPassword);
		this.GroupBox1.Controls.Add(this.txtPassword);
		this.GroupBox1.Controls.Add(this.lblLoginID);
		this.GroupBox1.Controls.Add(this.txtLoginID);
		this.GroupBox1.Controls.Add(this.cboLanguage);
		this.GroupBox1.Controls.Add(this.lblLanguage);
		this.GroupBox1.Controls.Add(this.lblEndDate);
		this.GroupBox1.Controls.Add(this.dtpEndDate);
		this.GroupBox1.Controls.Add(this.cboShopCode);
		this.GroupBox1.Controls.Add(this.lblShopCode);
		this.GroupBox1.Controls.Add(this.lblEmail);
		this.GroupBox1.Controls.Add(this.txtEmail);
		this.GroupBox1.Controls.Add(this.cboGroup);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblUserName);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtUserName);
		this.GroupBox1.Controls.Add(this.lblGroup);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 234);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkglobaluser;
		location = new System.Drawing.Point(776, 83);
		checkBox.Location = location;
		this.chkglobaluser.Name = "chkglobaluser";
		System.Windows.Forms.CheckBox checkBox2 = this.chkglobaluser;
		size = new System.Drawing.Size(207, 17);
		checkBox2.Size = size;
		this.chkglobaluser.TabIndex = 32;
		this.chkglobaluser.Text = "Global User";
		this.chkglobaluser.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkByPassRFIDRestriction;
		location = new System.Drawing.Point(776, 60);
		checkBox3.Location = location;
		this.chkByPassRFIDRestriction.Name = "chkByPassRFIDRestriction";
		System.Windows.Forms.CheckBox checkBox4 = this.chkByPassRFIDRestriction;
		size = new System.Drawing.Size(207, 17);
		checkBox4.Size = size;
		this.chkByPassRFIDRestriction.TabIndex = 31;
		this.chkByPassRFIDRestriction.Text = "Bypass RFID Restriction";
		this.chkByPassRFIDRestriction.UseVisualStyleBackColor = true;
		this.chkByPassRFIDRestriction.Visible = false;
		System.Windows.Forms.CheckBox chkByPassPOLimit = this.ChkByPassPOLimit;
		location = new System.Drawing.Point(776, 106);
		chkByPassPOLimit.Location = location;
		this.ChkByPassPOLimit.Name = "ChkByPassPOLimit";
		System.Windows.Forms.CheckBox chkByPassPOLimit2 = this.ChkByPassPOLimit;
		size = new System.Drawing.Size(207, 17);
		chkByPassPOLimit2.Size = size;
		this.ChkByPassPOLimit.TabIndex = 30;
		this.ChkByPassPOLimit.Text = "Bypass PO Budget Limit";
		this.ChkByPassPOLimit.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox chkShowSecondaryCost = this.ChkShowSecondaryCost;
		location = new System.Drawing.Point(582, 201);
		chkShowSecondaryCost.Location = location;
		this.ChkShowSecondaryCost.Name = "ChkShowSecondaryCost";
		System.Windows.Forms.CheckBox chkShowSecondaryCost2 = this.ChkShowSecondaryCost;
		size = new System.Drawing.Size(156, 17);
		chkShowSecondaryCost2.Size = size;
		this.ChkShowSecondaryCost.TabIndex = 29;
		this.ChkShowSecondaryCost.Text = "Show Secondary Cost";
		this.ChkShowSecondaryCost.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAllowPOSPriceEditing;
		location = new System.Drawing.Point(776, 201);
		checkBox5.Location = location;
		this.chkAllowPOSPriceEditing.Name = "chkAllowPOSPriceEditing";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAllowPOSPriceEditing;
		size = new System.Drawing.Size(195, 17);
		checkBox6.Size = size;
		this.chkAllowPOSPriceEditing.TabIndex = 28;
		this.chkAllowPOSPriceEditing.Text = "Allow POS Price Editing";
		this.chkAllowPOSPriceEditing.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkAllowPOSDiscountEditing;
		location = new System.Drawing.Point(776, 177);
		checkBox7.Location = location;
		this.chkAllowPOSDiscountEditing.Name = "chkAllowPOSDiscountEditing";
		System.Windows.Forms.CheckBox checkBox8 = this.chkAllowPOSDiscountEditing;
		size = new System.Drawing.Size(213, 17);
		checkBox8.Size = size;
		this.chkAllowPOSDiscountEditing.TabIndex = 27;
		this.chkAllowPOSDiscountEditing.Text = "Allow POS Discount Editing";
		this.chkAllowPOSDiscountEditing.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkAllowReleaseDownload;
		location = new System.Drawing.Point(776, 153);
		checkBox9.Location = location;
		this.chkAllowReleaseDownload.Name = "chkAllowReleaseDownload";
		System.Windows.Forms.CheckBox checkBox10 = this.chkAllowReleaseDownload;
		size = new System.Drawing.Size(211, 17);
		checkBox10.Size = size;
		this.chkAllowReleaseDownload.TabIndex = 26;
		this.chkAllowReleaseDownload.Text = "Allow Release Download";
		this.chkAllowReleaseDownload.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkHideStockInHelpWindow;
		location = new System.Drawing.Point(776, 129);
		checkBox11.Location = location;
		this.chkHideStockInHelpWindow.Name = "chkHideStockInHelpWindow";
		System.Windows.Forms.CheckBox checkBox12 = this.chkHideStockInHelpWindow;
		size = new System.Drawing.Size(207, 17);
		checkBox12.Size = size;
		this.chkHideStockInHelpWindow.TabIndex = 25;
		this.chkHideStockInHelpWindow.Text = "Hide stock in help window";
		this.chkHideStockInHelpWindow.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkApplyOpenAdjustment;
		location = new System.Drawing.Point(582, 178);
		checkBox13.Location = location;
		this.chkApplyOpenAdjustment.Name = "chkApplyOpenAdjustment";
		System.Windows.Forms.CheckBox checkBox14 = this.chkApplyOpenAdjustment;
		size = new System.Drawing.Size(188, 17);
		checkBox14.Size = size;
		this.chkApplyOpenAdjustment.TabIndex = 24;
		this.chkApplyOpenAdjustment.Text = "Bypass Discount/Adjustment Limit";
		this.chkApplyOpenAdjustment.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkApplyAdjustment;
		location = new System.Drawing.Point(582, 152);
		checkBox15.Location = location;
		this.chkApplyAdjustment.Name = "chkApplyAdjustment";
		System.Windows.Forms.CheckBox checkBox16 = this.chkApplyAdjustment;
		size = new System.Drawing.Size(156, 17);
		checkBox16.Size = size;
		this.chkApplyAdjustment.TabIndex = 23;
		this.chkApplyAdjustment.Text = "Apply Adjustment";
		this.chkApplyAdjustment.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkIsWebUser;
		location = new System.Drawing.Point(428, 201);
		checkBox17.Location = location;
		this.chkIsWebUser.Name = "chkIsWebUser";
		System.Windows.Forms.CheckBox checkBox18 = this.chkIsWebUser;
		size = new System.Drawing.Size(148, 17);
		checkBox18.Size = size;
		this.chkIsWebUser.TabIndex = 22;
		this.chkIsWebUser.Text = "Is Web User";
		this.chkIsWebUser.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkIsRightToLeft;
		location = new System.Drawing.Point(428, 178);
		checkBox19.Location = location;
		this.chkIsRightToLeft.Name = "chkIsRightToLeft";
		System.Windows.Forms.CheckBox checkBox20 = this.chkIsRightToLeft;
		size = new System.Drawing.Size(148, 17);
		checkBox20.Size = size;
		this.chkIsRightToLeft.TabIndex = 21;
		this.chkIsRightToLeft.Text = "Is Right To Left";
		this.chkIsRightToLeft.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkEnableViewCostPrice;
		location = new System.Drawing.Point(428, 152);
		checkBox21.Location = location;
		this.chkEnableViewCostPrice.Name = "chkEnableViewCostPrice";
		System.Windows.Forms.CheckBox checkBox22 = this.chkEnableViewCostPrice;
		size = new System.Drawing.Size(148, 17);
		checkBox22.Size = size;
		this.chkEnableViewCostPrice.TabIndex = 20;
		this.chkEnableViewCostPrice.Text = "Enable View Cost Price";
		this.chkEnableViewCostPrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblConfirmPassword;
		location = new System.Drawing.Point(420, 66);
		label.Location = location;
		this.lblConfirmPassword.Name = "lblConfirmPassword";
		System.Windows.Forms.Label label2 = this.lblConfirmPassword;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblConfirmPassword.TabIndex = 10;
		this.lblConfirmPassword.Text = "Confirm Password";
		System.Windows.Forms.TextBox textBox = this.txtConfirmPassword;
		location = new System.Drawing.Point(526, 65);
		textBox.Location = location;
		this.txtConfirmPassword.MaxLength = 50;
		this.txtConfirmPassword.Name = "txtConfirmPassword";
		this.txtConfirmPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtConfirmPassword;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtConfirmPassword.TabIndex = 11;
		this.txtConfirmPassword.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblPassword;
		location = new System.Drawing.Point(420, 42);
		label3.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label4 = this.lblPassword;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblPassword.TabIndex = 8;
		this.lblPassword.Text = "Password";
		System.Windows.Forms.TextBox textBox3 = this.txtPassword;
		location = new System.Drawing.Point(526, 39);
		textBox3.Location = location;
		this.txtPassword.MaxLength = 50;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtPassword;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtPassword.TabIndex = 9;
		this.txtPassword.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblLoginID;
		location = new System.Drawing.Point(420, 16);
		label5.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label6 = this.lblLoginID;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblLoginID.TabIndex = 6;
		this.lblLoginID.Text = "Login ID";
		System.Windows.Forms.TextBox textBox5 = this.txtLoginID;
		location = new System.Drawing.Point(526, 13);
		textBox5.Location = location;
		this.txtLoginID.MaxLength = 50;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox6 = this.txtLoginID;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtLoginID.TabIndex = 7;
		this.txtLoginID.Tag = "IsRequired";
		this.cboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLanguage.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboLanguage;
		location = new System.Drawing.Point(114, 206);
		comboBox.Location = location;
		this.cboLanguage.Name = "cboLanguage";
		System.Windows.Forms.ComboBox comboBox2 = this.cboLanguage;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboLanguage.TabIndex = 19;
		this.cboLanguage.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblLanguage;
		location = new System.Drawing.Point(8, 206);
		label7.Location = location;
		this.lblLanguage.Name = "lblLanguage";
		System.Windows.Forms.Label label8 = this.lblLanguage;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblLanguage.TabIndex = 18;
		this.lblLanguage.Text = "Language";
		System.Windows.Forms.Label label9 = this.lblEndDate;
		location = new System.Drawing.Point(8, 180);
		label9.Location = location;
		this.lblEndDate.Name = "lblEndDate";
		System.Windows.Forms.Label label10 = this.lblEndDate;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblEndDate.TabIndex = 16;
		this.lblEndDate.Text = "End Date";
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEndDate;
		location = new System.Drawing.Point(114, 180);
		dateTimePicker.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		this.dtpEndDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEndDate;
		size = new System.Drawing.Size(212, 20);
		dateTimePicker2.Size = size;
		this.dtpEndDate.TabIndex = 17;
		this.cboShopCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShopCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboShopCode;
		location = new System.Drawing.Point(114, 152);
		comboBox3.Location = location;
		this.cboShopCode.Name = "cboShopCode";
		System.Windows.Forms.ComboBox comboBox4 = this.cboShopCode;
		size = new System.Drawing.Size(212, 21);
		comboBox4.Size = size;
		this.cboShopCode.TabIndex = 5;
		this.cboShopCode.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblShopCode;
		location = new System.Drawing.Point(8, 152);
		label11.Location = location;
		this.lblShopCode.Name = "lblShopCode";
		System.Windows.Forms.Label label12 = this.lblShopCode;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblShopCode.TabIndex = 4;
		this.lblShopCode.Text = "Shop Code";
		System.Windows.Forms.Label label13 = this.lblEmail;
		location = new System.Drawing.Point(8, 65);
		label13.Location = location;
		this.lblEmail.Name = "lblEmail";
		System.Windows.Forms.Label label14 = this.lblEmail;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblEmail.TabIndex = 12;
		this.lblEmail.Text = "Email Address";
		System.Windows.Forms.TextBox textBox7 = this.txtEmail;
		location = new System.Drawing.Point(114, 65);
		textBox7.Location = location;
		this.txtEmail.MaxLength = 50;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox8 = this.txtEmail;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtEmail.TabIndex = 13;
		this.txtEmail.Tag = "";
		this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboGroup;
		location = new System.Drawing.Point(114, 12);
		comboBox5.Location = location;
		this.cboGroup.Name = "cboGroup";
		System.Windows.Forms.ComboBox comboBox6 = this.cboGroup;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.cboGroup.TabIndex = 1;
		this.cboGroup.Tag = "IsRequired";
		System.Windows.Forms.Label label15 = this.lblComments;
		location = new System.Drawing.Point(8, 91);
		label15.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label16 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblComments.TabIndex = 14;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label17 = this.lblUserName;
		location = new System.Drawing.Point(8, 39);
		label17.Location = location;
		this.lblUserName.Name = "lblUserName";
		System.Windows.Forms.Label label18 = this.lblUserName;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblUserName.TabIndex = 2;
		this.lblUserName.Text = "Name";
		System.Windows.Forms.TextBox textBox9 = this.txtComments;
		location = new System.Drawing.Point(114, 91);
		textBox9.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox10 = this.txtComments;
		size = new System.Drawing.Size(624, 55);
		textBox10.Size = size;
		this.txtComments.TabIndex = 15;
		System.Windows.Forms.TextBox textBox11 = this.txtUserName;
		location = new System.Drawing.Point(114, 39);
		textBox11.Location = location;
		this.txtUserName.MaxLength = 50;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox12 = this.txtUserName;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtUserName.TabIndex = 3;
		this.txtUserName.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblGroup;
		location = new System.Drawing.Point(8, 13);
		label19.Location = location;
		this.lblGroup.Name = "lblGroup";
		System.Windows.Forms.Label label20 = this.lblGroup;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblGroup.TabIndex = 0;
		this.lblGroup.Text = "Select a Group";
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 3;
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
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 2;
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
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 1;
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
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSecurityUser);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDefSecurityUser";
		this.Text = "Users";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSecurityUser.ResumeLayout(false);
		this.TabPgSecurityUser.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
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
			cboGroup.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()]).Copy();
			cboGroup.DisplayMember = "Group Name";
			cboGroup.ValueMember = "Group ID";
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [closing date] is null ");
			cboShopCode.DataSource = filterDataFromDataTable;
			cboShopCode.DisplayMember = "Shop Name";
			cboShopCode.ValueMember = "Shop ID";
			cboLanguage.DataSource = Enum.GetNames(typeof(global::Utility.Utility.EnumLanguagConstants));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			grdAllRecords.DataSource = null;
			DataTable all = new SecurityUserDAL().GetAll(Conversions.ToInteger(cboGroup.SelectedValue));
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[22].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[22].Visible = false;
			}
			grdAllRecords.RootTable.Columns[23].Visible = false;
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
			txtUserName.Text = string.Empty;
			txtEmail.Text = string.Empty;
			txtComments.Text = string.Empty;
			cboShopCode.SelectedIndex = 0;
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEndDate.Checked = false;
			cboLanguage.SelectedIndex = 0;
			txtLoginID.Text = string.Empty;
			txtPassword.Text = string.Empty;
			txtConfirmPassword.Text = string.Empty;
			chkEnableViewCostPrice.Checked = false;
			chkIsRightToLeft.Checked = false;
			chkIsWebUser.Checked = false;
			ChkShowSecondaryCost.Checked = false;
			txtUserName.Focus();
			ChkByPassPOLimit.Checked = false;
			chkByPassRFIDRestriction.Checked = false;
			chkglobaluser.Checked = false;
			chkglobaluser.Enabled = true;
			DataRowView dataRowView = (DataRowView)cboGroup.SelectedItem;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "Admin", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "HO", TextCompare: false) != 0) ? true : false)
			{
				cboShopCode.Enabled = true;
			}
			else
			{
				cboShopCode.Enabled = false;
			}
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
			ModeStatus = Mode;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			DataRowView dataRowView = (DataRowView)cboGroup.SelectedItem;
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cboGroup.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					cboGroup.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtUserName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtUserName.Focus();
					return false;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "Admin", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "HO", TextCompare: false) != 0) ? true : false) && cboShopCode.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					cboShopCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoginID.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtLoginID.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPassword.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtPassword.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtConfirmPassword.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtConfirmPassword.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPassword.Text.Trim(), txtConfirmPassword.Text.Trim(), TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNewandConfirmPswValidation"));
					txtPassword.Focus();
					return false;
				}
			}
			FillModel();
			new SecurityUserDAL().IsValidateForSave(mobjModel);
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
			mobjModel = new SecurityUser();
			SecurityUser securityUser = mobjModel;
			securityUser.UserID = intPkId;
			securityUser.GroupInfo.GroupID = Conversions.ToInteger(cboGroup.SelectedValue);
			securityUser.UserName = txtUserName.Text.Trim();
			securityUser.UserEmail = txtEmail.Text;
			securityUser.UserComments = txtComments.Text.Trim();
			securityUser.ShopInfo.ShopID = Conversions.ToInteger(cboShopCode.SelectedValue);
			SecurityUser securityUser2 = securityUser;
			object obj = Interaction.IIf(dtpEndDate.Checked, dtpEndDate.Value, DateTime.MinValue);
			DateTime? dateTime = default(DateTime?);
			securityUser2.UserEndDate = ((obj != null) ? ((DateTime?)obj) : dateTime);
			securityUser.SystemLanguage = cboLanguage.SelectedItem.ToString();
			securityUser.LoginID = txtLoginID.Text;
			securityUser.LoginPassword = txtPassword.Text;
			securityUser.IsCostUser = chkEnableViewCostPrice.Checked;
			securityUser.IsRightToLeft = chkIsRightToLeft.Checked;
			securityUser.IsWebUser = chkIsWebUser.Checked;
			securityUser.ShowSecondaryCost = ChkShowSecondaryCost.Checked;
			securityUser.IsByPassBudgetLimit = ChkByPassPOLimit.Checked;
			securityUser.IsByPassRFIDRestriction = chkByPassRFIDRestriction.Checked;
			securityUser.ActivityLog = new ActivityLog();
			securityUser.ActivityLog.ShopID = Conversions.ToInteger(cboShopCode.SelectedValue);
			securityUser.ActivityLog.ScreenTitle = TabPgSecurityUser.Text;
			securityUser.ActivityLog.LogGroup = "Security";
			securityUser.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			securityUser.chkglobaluser = chkglobaluser.Checked;
			securityUser.ApplyAdjustment = chkApplyAdjustment.Checked;
			securityUser.ApplyOpenAdjustment = chkApplyOpenAdjustment.Checked;
			securityUser.RestrictPOSCustomerEntry = chkHideStockInHelpWindow.Checked;
			securityUser.AllowReleaseDownload = chkAllowReleaseDownload.Checked;
			securityUser.AllowPOSDiscountEditing = chkAllowPOSDiscountEditing.Checked;
			securityUser.AllowPOSPriceEditing = chkAllowPOSPriceEditing.Checked;
			securityUser.IsReplecatedShop = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(((DataRowView)cboGroup.SelectedItem)["Type"], "Shop", TextCompare: false), RuntimeHelpers.GetObjectValue(global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy(), Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[shop ID]='", cboShopCode.SelectedValue), "' and [closing date] is null ")))[0].Row["IsReplecatedShop"]), false));
			securityUser = null;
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
					if (dialogResult == DialogResult.Yes && new SecurityUserDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.UserID, TextCompare: false))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrDuplicateUserID"), TextCompare: false) != 0)
				{
					txtUserName.Focus();
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtLoginID.Focus();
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
					if (dialogResult == DialogResult.Yes && new SecurityUserDAL().Update(mobjModel, grdAllRecords.GetValue(7).ToString(), Convert.ToBoolean(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(23)))))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.UserID, TextCompare: false))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrDuplicateUserID"), TextCompare: false) != 0)
				{
					txtUserName.Focus();
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtLoginID.Focus();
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmDefSecurityUser_FormClosed(object sender, FormClosedEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCity_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefSecurityUser_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			cboGroup.SelectedIndex = 1;
			ReSetControls();
			TabPgSecurityUser.Text = "Users";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkByPassRFIDRestriction.Visible = true;
			}
			else
			{
				chkByPassRFIDRestriction.Visible = false;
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

	private void frmDefCity_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDeleteByEndDate"));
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
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else
				{
					if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					cboGroup.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(1))), "0", grdAllRecords.GetValue(1).ToString()));
					txtUserName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtEmail.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					cboShopCode.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))), "0", grdAllRecords.GetValue(7).ToString()));
					DataRowView dataRowView = (DataRowView)cboGroup.SelectedItem;
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "Admin", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "HO", TextCompare: false) != 0) ? true : false)
					{
						cboShopCode.Enabled = true;
					}
					else
					{
						cboShopCode.Enabled = false;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9))))
					{
						dtpEndDate.Checked = true;
						dtpEndDate.Text = grdAllRecords.GetValue(9).ToString();
					}
					else
					{
						dtpEndDate.Text = Conversions.ToString(DateTime.MinValue);
						dtpEndDate.Checked = false;
					}
					cboLanguage.SelectedItem = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(11))), "0", grdAllRecords.GetValue(11).ToString()));
					txtLoginID.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
					txtPassword.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", global::Utility.Utility.SymmetricEncryption.Decrypt(grdAllRecords.GetValue(4).ToString(), "f")));
					txtConfirmPassword.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", global::Utility.Utility.SymmetricEncryption.Decrypt(grdAllRecords.GetValue(4).ToString(), "f")));
					chkEnableViewCostPrice.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))));
					chkIsRightToLeft.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))));
					ChkShowSecondaryCost.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(13))))
					{
						chkIsWebUser.Checked = false;
					}
					else
					{
						chkIsWebUser.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(13));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))))
					{
						chkglobaluser.CheckState = CheckState.Unchecked;
					}
					else
					{
						chkglobaluser.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(24));
						if (chkglobaluser.Checked)
						{
							chkglobaluser.Enabled = false;
						}
						else
						{
							chkglobaluser.Enabled = true;
						}
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))))
					{
						chkApplyAdjustment.Checked = false;
					}
					else
					{
						chkApplyAdjustment.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(14));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))))
					{
						chkApplyOpenAdjustment.Checked = false;
					}
					else
					{
						chkApplyOpenAdjustment.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(15));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))))
					{
						chkHideStockInHelpWindow.Checked = false;
					}
					else
					{
						chkHideStockInHelpWindow.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(16));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(17))))
					{
						chkAllowReleaseDownload.Checked = false;
					}
					else
					{
						chkAllowReleaseDownload.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(17));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))))
					{
						chkAllowPOSDiscountEditing.Checked = false;
					}
					else
					{
						chkAllowPOSDiscountEditing.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(18));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(19))))
					{
						chkAllowPOSPriceEditing.Checked = false;
					}
					else
					{
						chkAllowPOSPriceEditing.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(19));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(21))))
					{
						ChkByPassPOLimit.Checked = false;
					}
					else
					{
						ChkByPassPOLimit.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(21));
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(22))))
					{
						chkByPassRFIDRestriction.Checked = false;
					}
					else
					{
						chkByPassRFIDRestriction.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(22));
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmDefSecurityGroup_KeyDown(object sender, KeyEventArgs e)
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
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDeleteByEndDate"));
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Users");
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

	private void cboGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((cboGroup.SelectedIndex == 1) | (cboGroup.SelectedIndex == 2))
			{
				chkglobaluser.Visible = false;
				chkglobaluser.Checked = false;
			}
			else
			{
				chkglobaluser.Visible = true;
			}
			if (cboGroup.SelectedIndex <= 0)
			{
				return;
			}
			GetAllRecords();
			DataRowView dataRowView = (DataRowView)cboGroup.SelectedItem;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "Admin", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView["Type"].ToString(), "HO", TextCompare: false) != 0) ? true : false)
			{
				if (ModeStatus != global::Utility.Utility.EnumDataMode.New)
				{
					cboShopCode.Enabled = true;
					cboShopCode.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				else
				{
					cboShopCode.Enabled = true;
				}
			}
			else
			{
				cboShopCode.BackColor = Color.White;
				cboShopCode.Enabled = false;
				cboShopCode.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkglobaluser_CheckedChanged(object sender, EventArgs e)
	{
	}
}
