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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMembershipLetters : Form, IGeneral
{
	private enum EnumGrdMembersLetters
	{
		Selected,
		MemberId,
		MemberNo,
		MemberNoString,
		MemberName,
		MobileNo,
		CustomerAddress,
		CityArea,
		City,
		Exsisting_Card_no,
		Pin_Code
	}

	private enum EnumReportToPrint
	{
		SimpleReport,
		DiscCoupansReport
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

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

	[AccessedThroughProperty("TabMemberLettersPrinting")]
	private TabControl _TabMemberLettersPrinting;

	[AccessedThroughProperty("TabPgCustomerCardPrint")]
	private TabPage _TabPgCustomerCardPrint;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("grpCitiies1")]
	private GroupBox _grpCitiies1;

	[AccessedThroughProperty("grpShops")]
	private GroupBox _grpShops;

	[AccessedThroughProperty("grpAreas")]
	private GroupBox _grpAreas;

	[AccessedThroughProperty("grpAddressLabels")]
	private GroupBox _grpAddressLabels;

	[AccessedThroughProperty("grpTerExp")]
	private GroupBox _grpTerExp;

	[AccessedThroughProperty("optExpired")]
	private RadioButton _optExpired;

	[AccessedThroughProperty("optTerminated")]
	private RadioButton _optTerminated;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("lstCities")]
	private uiListControl _lstCities;

	[AccessedThroughProperty("lstAreas")]
	private uiListControl _lstAreas;

	[AccessedThroughProperty("btnCoupansPrint")]
	private Button _btnCoupansPrint;

	[AccessedThroughProperty("optMailingLabels")]
	private RadioButton _optMailingLabels;

	[AccessedThroughProperty("optLetter")]
	private RadioButton _optLetter;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("optActive")]
	private RadioButton _optActive;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private string strListOfSelectedCities;

	private string strListOfSelectedAreas;

	private string strListOfSelectedShops;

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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	internal virtual TabControl TabMemberLettersPrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemberLettersPrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMemberLettersPrinting = value;
		}
	}

	internal virtual TabPage TabPgCustomerCardPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerCardPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerCardPrint = value;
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual GroupBox grpCitiies1
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCitiies1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCitiies1 = value;
		}
	}

	internal virtual GroupBox grpShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShops = value;
		}
	}

	internal virtual GroupBox grpAreas
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAreas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAreas = value;
		}
	}

	internal virtual GroupBox grpAddressLabels
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAddressLabels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAddressLabels = value;
		}
	}

	internal virtual GroupBox grpTerExp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTerExp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTerExp = value;
		}
	}

	internal virtual RadioButton optExpired
	{
		[DebuggerNonUserCode]
		get
		{
			return _optExpired;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optExpired_CheckedChanged;
			if (_optExpired != null)
			{
				_optExpired.CheckedChanged -= value2;
			}
			_optExpired = value;
			if (_optExpired != null)
			{
				_optExpired.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optTerminated
	{
		[DebuggerNonUserCode]
		get
		{
			return _optTerminated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optTerminated_CheckedChanged;
			if (_optTerminated != null)
			{
				_optTerminated.CheckedChanged -= value2;
			}
			_optTerminated = value;
			if (_optTerminated != null)
			{
				_optTerminated.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAll_CheckedChanged;
			if (_optAll != null)
			{
				_optAll.CheckedChanged -= value2;
			}
			_optAll = value;
			if (_optAll != null)
			{
				_optAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiListControl lstCities
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCities;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCities_SelectedIndexChaned;
			if (_lstCities != null)
			{
				_lstCities.SelectedIndexChaned -= obj;
			}
			_lstCities = value;
			if (_lstCities != null)
			{
				_lstCities.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstAreas
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAreas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstAreas_SelectedIndexChaned;
			if (_lstAreas != null)
			{
				_lstAreas.SelectedIndexChaned -= obj;
			}
			_lstAreas = value;
			if (_lstAreas != null)
			{
				_lstAreas.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual Button btnCoupansPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCoupansPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCoupansPrint_Click;
			if (_btnCoupansPrint != null)
			{
				_btnCoupansPrint.Click -= value2;
			}
			_btnCoupansPrint = value;
			if (_btnCoupansPrint != null)
			{
				_btnCoupansPrint.Click += value2;
			}
		}
	}

	internal virtual RadioButton optMailingLabels
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMailingLabels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMailingLabels = value;
		}
	}

	internal virtual RadioButton optLetter
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLetter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optLetter = value;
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

	internal virtual RadioButton optActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _optActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optActive_CheckedChanged;
			if (_optActive != null)
			{
				_optActive.CheckedChanged -= value2;
			}
			_optActive = value;
			if (_optActive != null)
			{
				_optActive.CheckedChanged += value2;
			}
		}
	}

	public frmMembershipLetters()
	{
		base.Resize += frmEmployeeType_Resize;
		base.Load += frmCustomerReceipt_Load;
		base.KeyDown += frmCustomerReceipt_KeyDown;
		base.FormClosing += frmMembershipLetters_FormClosing;
		__ENCAddToList(this);
		strListOfSelectedCities = string.Empty;
		strListOfSelectedAreas = string.Empty;
		strListOfSelectedShops = string.Empty;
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
		this.components = new System.ComponentModel.Container();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnCoupansPrint = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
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
		this.TabMemberLettersPrinting = new System.Windows.Forms.TabControl();
		this.TabPgCustomerCardPrint = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpShops = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.grpAreas = new System.Windows.Forms.GroupBox();
		this.lstAreas = new Candela.uiListControl();
		this.grpCitiies1 = new System.Windows.Forms.GroupBox();
		this.lstCities = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpAddressLabels = new System.Windows.Forms.GroupBox();
		this.optMailingLabels = new System.Windows.Forms.RadioButton();
		this.optLetter = new System.Windows.Forms.RadioButton();
		this.grpTerExp = new System.Windows.Forms.GroupBox();
		this.optActive = new System.Windows.Forms.RadioButton();
		this.optExpired = new System.Windows.Forms.RadioButton();
		this.optTerminated = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel1.SuspendLayout();
		this.TabMemberLettersPrinting.SuspendLayout();
		this.TabPgCustomerCardPrint.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpShops.SuspendLayout();
		this.grpAreas.SuspendLayout();
		this.grpCitiies1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpAddressLabels.SuspendLayout();
		this.grpTerExp.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnCoupansPrint);
		this.Panel1.Controls.Add(this.btnPrint);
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1023, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 2;
		System.Windows.Forms.Button button = this.btnCoupansPrint;
		location = new System.Drawing.Point(702, 0);
		button.Location = location;
		this.btnCoupansPrint.Name = "btnCoupansPrint";
		System.Windows.Forms.Button button2 = this.btnCoupansPrint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCoupansPrint.TabIndex = 0;
		this.btnCoupansPrint.Tag = "HideText";
		this.ToolTip1.SetToolTip(this.btnCoupansPrint, "Discount Coupans Printing");
		this.btnCoupansPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(619, 0);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrint.TabIndex = 1;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 2;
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
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 4;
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
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 0;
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
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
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
		this.TabMemberLettersPrinting.Controls.Add(this.TabPgCustomerCardPrint);
		System.Windows.Forms.TabControl tabMemberLettersPrinting = this.TabMemberLettersPrinting;
		location = new System.Drawing.Point(2, 1);
		tabMemberLettersPrinting.Location = location;
		System.Windows.Forms.TabControl tabMemberLettersPrinting2 = this.TabMemberLettersPrinting;
		margin = new System.Windows.Forms.Padding(0);
		tabMemberLettersPrinting2.Margin = margin;
		this.TabMemberLettersPrinting.Name = "TabMemberLettersPrinting";
		System.Windows.Forms.TabControl tabMemberLettersPrinting3 = this.TabMemberLettersPrinting;
		location = new System.Drawing.Point(0, 0);
		tabMemberLettersPrinting3.Padding = location;
		this.TabMemberLettersPrinting.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberLettersPrinting4 = this.TabMemberLettersPrinting;
		size = new System.Drawing.Size(1021, 555);
		tabMemberLettersPrinting4.Size = size;
		this.TabMemberLettersPrinting.TabIndex = 0;
		this.TabPgCustomerCardPrint.Controls.Add(this.GroupBox3);
		this.TabPgCustomerCardPrint.Controls.Add(this.GroupBox2);
		this.TabPgCustomerCardPrint.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerCardPrint = this.TabPgCustomerCardPrint;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerCardPrint.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerCardPrint2 = this.TabPgCustomerCardPrint;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerCardPrint2.Margin = margin;
		this.TabPgCustomerCardPrint.Name = "TabPgCustomerCardPrint";
		System.Windows.Forms.TabPage tabPgCustomerCardPrint3 = this.TabPgCustomerCardPrint;
		size = new System.Drawing.Size(1013, 529);
		tabPgCustomerCardPrint3.Size = size;
		this.TabPgCustomerCardPrint.TabIndex = 0;
		this.TabPgCustomerCardPrint.Text = "Customer Letter Printing";
		this.TabPgCustomerCardPrint.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grpShops);
		this.GroupBox3.Controls.Add(this.grpAreas);
		this.GroupBox3.Controls.Add(this.grpCitiies1);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(754, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(254, 518);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 8;
		this.GroupBox3.TabStop = false;
		this.grpShops.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShops;
		location = new System.Drawing.Point(6, 9);
		groupBox3.Location = location;
		this.grpShops.Name = "grpShops";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShops;
		size = new System.Drawing.Size(244, 182);
		groupBox4.Size = size;
		this.grpShops.TabIndex = 0;
		this.grpShops.TabStop = false;
		this.grpShops.Text = "Shops";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(9, 13);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(230, 166);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpAreas.Controls.Add(this.lstAreas);
		System.Windows.Forms.GroupBox groupBox5 = this.grpAreas;
		location = new System.Drawing.Point(6, 355);
		groupBox5.Location = location;
		this.grpAreas.Name = "grpAreas";
		System.Windows.Forms.GroupBox groupBox6 = this.grpAreas;
		size = new System.Drawing.Size(244, 154);
		groupBox6.Size = size;
		this.grpAreas.TabIndex = 2;
		this.grpAreas.TabStop = false;
		this.grpAreas.Text = "Areas";
		this.lstAreas.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstAreas.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstAreas.BackColor = System.Drawing.Color.Transparent;
		this.lstAreas.disableWhenChecked = false;
		this.lstAreas.HeadingLabelName = null;
		this.lstAreas.HeadingText = "Areas";
		Candela.uiListControl obj3 = this.lstAreas;
		location = new System.Drawing.Point(8, 12);
		obj3.Location = location;
		this.lstAreas.Name = "lstAreas";
		this.lstAreas.OnlyActiveShops = false;
		this.lstAreas.ShopOwnerID = null;
		this.lstAreas.ShowAddNewButton = false;
		this.lstAreas.ShowFilterButton = true;
		this.lstAreas.ShowInverse = true;
		this.lstAreas.ShowMagnifierButton = false;
		this.lstAreas.ShowNoCheck = false;
		this.lstAreas.ShowResetAllButton = false;
		this.lstAreas.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstAreas;
		size = new System.Drawing.Size(232, 137);
		obj4.Size = size;
		this.lstAreas.TabIndex = 0;
		this.lstAreas.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpCitiies1.Controls.Add(this.lstCities);
		System.Windows.Forms.GroupBox groupBox7 = this.grpCitiies1;
		location = new System.Drawing.Point(7, 191);
		groupBox7.Location = location;
		this.grpCitiies1.Name = "grpCitiies1";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCitiies1;
		size = new System.Drawing.Size(244, 159);
		groupBox8.Size = size;
		this.grpCitiies1.TabIndex = 1;
		this.grpCitiies1.TabStop = false;
		this.grpCitiies1.Text = "Cities";
		this.lstCities.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCities.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCities.BackColor = System.Drawing.Color.Transparent;
		this.lstCities.disableWhenChecked = false;
		this.lstCities.HeadingLabelName = null;
		this.lstCities.HeadingText = "Cities";
		Candela.uiListControl obj5 = this.lstCities;
		location = new System.Drawing.Point(6, 13);
		obj5.Location = location;
		this.lstCities.Name = "lstCities";
		this.lstCities.OnlyActiveShops = false;
		this.lstCities.ShopOwnerID = null;
		this.lstCities.ShowAddNewButton = false;
		this.lstCities.ShowFilterButton = true;
		this.lstCities.ShowInverse = true;
		this.lstCities.ShowMagnifierButton = false;
		this.lstCities.ShowNoCheck = false;
		this.lstCities.ShowResetAllButton = false;
		this.lstCities.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCities;
		size = new System.Drawing.Size(233, 140);
		obj6.Size = size;
		this.lstCities.TabIndex = 0;
		this.lstCities.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 55);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(750, 469);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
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
		size = new System.Drawing.Size(733, 423);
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
		size = new System.Drawing.Size(732, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.grpAddressLabels);
		this.GroupBox1.Controls.Add(this.grpTerExp);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(750, 50);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpAddressLabels.Controls.Add(this.optMailingLabels);
		this.grpAddressLabels.Controls.Add(this.optLetter);
		System.Windows.Forms.GroupBox groupBox13 = this.grpAddressLabels;
		location = new System.Drawing.Point(386, 10);
		groupBox13.Location = location;
		this.grpAddressLabels.Name = "grpAddressLabels";
		System.Windows.Forms.GroupBox groupBox14 = this.grpAddressLabels;
		size = new System.Drawing.Size(356, 34);
		groupBox14.Size = size;
		this.grpAddressLabels.TabIndex = 1;
		this.grpAddressLabels.TabStop = false;
		this.optMailingLabels.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optMailingLabels;
		location = new System.Drawing.Point(227, 12);
		radioButton.Location = location;
		this.optMailingLabels.Name = "optMailingLabels";
		System.Windows.Forms.RadioButton radioButton2 = this.optMailingLabels;
		size = new System.Drawing.Size(92, 17);
		radioButton2.Size = size;
		this.optMailingLabels.TabIndex = 1;
		this.optMailingLabels.TabStop = true;
		this.optMailingLabels.Text = "Mailing Labels";
		this.optMailingLabels.UseVisualStyleBackColor = true;
		this.optLetter.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optLetter;
		location = new System.Drawing.Point(20, 12);
		radioButton3.Location = location;
		this.optLetter.Name = "optLetter";
		System.Windows.Forms.RadioButton radioButton4 = this.optLetter;
		size = new System.Drawing.Size(93, 17);
		radioButton4.Size = size;
		this.optLetter.TabIndex = 0;
		this.optLetter.TabStop = true;
		this.optLetter.Text = "Letter Address";
		this.optLetter.UseVisualStyleBackColor = true;
		this.grpTerExp.Controls.Add(this.optActive);
		this.grpTerExp.Controls.Add(this.optExpired);
		this.grpTerExp.Controls.Add(this.optTerminated);
		this.grpTerExp.Controls.Add(this.optAll);
		System.Windows.Forms.GroupBox groupBox15 = this.grpTerExp;
		location = new System.Drawing.Point(6, 9);
		groupBox15.Location = location;
		this.grpTerExp.Name = "grpTerExp";
		System.Windows.Forms.GroupBox groupBox16 = this.grpTerExp;
		size = new System.Drawing.Size(374, 34);
		groupBox16.Size = size;
		this.grpTerExp.TabIndex = 0;
		this.grpTerExp.TabStop = false;
		this.optActive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optActive;
		location = new System.Drawing.Point(210, 13);
		radioButton5.Location = location;
		this.optActive.Name = "optActive";
		System.Windows.Forms.RadioButton radioButton6 = this.optActive;
		size = new System.Drawing.Size(55, 17);
		radioButton6.Size = size;
		this.optActive.TabIndex = 3;
		this.optActive.TabStop = true;
		this.optActive.Text = "Active";
		this.optActive.UseVisualStyleBackColor = true;
		this.optExpired.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optExpired;
		location = new System.Drawing.Point(141, 13);
		radioButton7.Location = location;
		this.optExpired.Name = "optExpired";
		System.Windows.Forms.RadioButton radioButton8 = this.optExpired;
		size = new System.Drawing.Size(60, 17);
		radioButton8.Size = size;
		this.optExpired.TabIndex = 2;
		this.optExpired.TabStop = true;
		this.optExpired.Text = "Expired";
		this.optExpired.UseVisualStyleBackColor = true;
		this.optTerminated.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optTerminated;
		location = new System.Drawing.Point(54, 13);
		radioButton9.Location = location;
		this.optTerminated.Name = "optTerminated";
		System.Windows.Forms.RadioButton radioButton10 = this.optTerminated;
		size = new System.Drawing.Size(78, 17);
		radioButton10.Size = size;
		this.optTerminated.TabIndex = 1;
		this.optTerminated.TabStop = true;
		this.optTerminated.Text = "Terminated";
		this.optTerminated.UseVisualStyleBackColor = true;
		this.optAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optAll;
		location = new System.Drawing.Point(9, 13);
		radioButton11.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton12 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton12.Size = size;
		this.optAll.TabIndex = 0;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberLettersPrinting);
		this.KeyPreview = true;
		this.Name = "frmMembershipLetters";
		this.Text = "Customer Letters Printing";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabMemberLettersPrinting.ResumeLayout(false);
		this.TabPgCustomerCardPrint.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpShops.ResumeLayout(false);
		this.grpAreas.ResumeLayout(false);
		this.grpCitiies1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpAddressLabels.ResumeLayout(false);
		this.grpAddressLabels.PerformLayout();
		this.grpTerExp.ResumeLayout(false);
		this.grpTerExp.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnPrint.ImageKey = "Print";
		btnCoupansPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCoupansPrint.ImageKey = "Print";
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[1].Visible = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsDisabledCustomerPinCode"), "True", TextCompare: false) == 0, true, false), false, TextCompare: false))
			{
				grdAllRecords.RootTable.Columns[10].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[10].Visible = false;
			}
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[3].Width = 120;
			grdAllRecords.RootTable.Columns[4].Width = 180;
			grdAllRecords.RootTable.Columns[6].Width = 250;
			grdAllRecords.RootTable.Columns[8].Width = 80;
			grdAllRecords.RootTable.Columns[7].Width = 80;
			grdAllRecords.RootTable.Columns[0].Width = 50;
			grdAllRecords.RootTable.Columns[5].Width = 100;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[0].ActAsSelector = true;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].Visible = false;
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				btnPrint.Enabled = false;
				btnCoupansPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
				btnPrint.Enabled = true;
				btnCoupansPrint.Enabled = true;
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

	private void FillLists()
	{
		try
		{
			DataRow dataRow = null;
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()]).Copy();
			lstCities.ListItem.ValueMember = "City ID";
			lstCities.ListItem.DisplayMember = "City Name";
			lstCities.ListItem.DataSource = dataSource;
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			optAll.Checked = true;
			optLetter.Checked = true;
			optAll.Focus();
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintReport(int ReportToPrint)
	{
		DALReports dALReports = new DALReports();
		try
		{
			if (grdAllRecords.RecordCount <= 0)
			{
				return;
			}
			string strSql = "Delete From tblTempSelection";
			dALReports.ExecuteQuery(strSql);
			string text = "";
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			int count = dataTable.Rows.Count;
			ArrayList arrayList = new ArrayList();
			int num = 0;
			GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				num = checked(num + 1);
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblTempSelection (SelectedNo) values('", gridEXRow.Cells[3].Value), "')"));
				dALReports.ExecuteQuery(strSql);
			}
			if (num < 1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMemberSelected"));
				return;
			}
			int num2 = ((!(((Conversion.Val(strListOfSelectedCities) != 0.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "", TextCompare: false) != 0)) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "", TextCompare: false) == 0)))) ? (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "0", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "", TextCompare: false) != 0) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "", TextCompare: false) == 0))) ? 1 : ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "0", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "", TextCompare: false) != 0) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "0", TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "", TextCompare: false) != 0)))) ? 2 : 3)) : 0);
			if ((optMailingLabels.Checked && num2 == 3) ? true : false)
			{
				num2 = 2;
			}
			if ((optMailingLabels.Checked && 0 == ReportToPrint) ? true : false)
			{
				DataTable mememberMailinglbl = new CustomerDAL().GetMememberMailinglbl(num2, strListOfSelectedCities, strListOfSelectedShops);
				if (mememberMailinglbl == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgMemberMailingLbl"));
					return;
				}
				if (mememberMailinglbl.Rows.Count < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgMemberMailingLbl"));
					return;
				}
			}
			FunAddReportPramaters(num2, ReportToPrint);
			rptViewer rptViewer2 = new rptViewer();
			switch (ReportToPrint)
			{
			case 0:
				if (optLetter.Checked)
				{
					rptViewer2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgMemLabelPrinting");
				}
				else if (optMailingLabels.Checked)
				{
					rptViewer2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgMemMailPrinting");
				}
				break;
			case 1:
				rptViewer2.Text = ModUtlGlobalFunctions.GetMessageString("gMsgMemDiscCoupons");
				break;
			}
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters(int intFlag, int ReportToPrint)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			switch (ReportToPrint)
			{
			case 0:
				if (optLetter.Checked)
				{
					hashtable.Add("ReportPath", "\\Customer Reports\\rptMemberLetters.rpt");
				}
				else if (optMailingLabels.Checked)
				{
					hashtable.Add("ReportPath", "\\Customer Reports\\rptMembershipMailingLabel.rpt");
				}
				break;
			case 1:
				hashtable.Add("ReportPath", "\\Customer Reports\\rptMemberDiscountCoupons.rpt");
				break;
			}
			hashtable.Add("@Flag", intFlag);
			hashtable.Add("@CityIds", strListOfSelectedCities);
			hashtable.Add("@ShopIds", strListOfSelectedShops);
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FilterGrid()
	{
		string empty = string.Empty;
		try
		{
			DataTable letterPrintingdata = new CustomerDAL().GetLetterPrintingdata(strListOfSelectedCities, strListOfSelectedAreas, strListOfSelectedShops, Conversions.ToBoolean(Interaction.IIf(optTerminated.Checked, true, false)), Conversions.ToBoolean(Interaction.IIf(optExpired.Checked, true, false)), Conversions.ToBoolean(Interaction.IIf(optActive.Checked, true, false)));
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Selected", typeof(int));
			dataTable.Columns.Add("Member ID", typeof(int));
			dataTable.Columns.Add("Member_NO", typeof(int));
			dataTable.Columns.Add("Member NO", typeof(string));
			dataTable.Columns.Add("Member Name", typeof(string));
			dataTable.Columns.Add("Mobile No", typeof(string));
			dataTable.Columns.Add("Customer Address", typeof(string));
			dataTable.Columns.Add("City Area", typeof(string));
			dataTable.Columns.Add("City", typeof(string));
			dataTable.Columns.Add("Exsisting Card NO", typeof(string));
			dataTable.Columns.Add("Card Pin Code", typeof(string));
			foreach (DataRow row in letterPrintingdata.Rows)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["Selected"] = RuntimeHelpers.GetObjectValue(row["Selected"]);
				dataRow2["Member ID"] = RuntimeHelpers.GetObjectValue(row["Member ID"]);
				dataRow2["Member_NO"] = RuntimeHelpers.GetObjectValue(row["Member_NO"]);
				dataRow2["Member No"] = RuntimeHelpers.GetObjectValue(row["Member NO"]);
				dataRow2["Member Name"] = RuntimeHelpers.GetObjectValue(row["Member Name"]);
				dataRow2["Customer Address"] = RuntimeHelpers.GetObjectValue(row["Customer Address"]);
				dataRow2["City Area"] = RuntimeHelpers.GetObjectValue(row["City Area"]);
				dataRow2["City"] = RuntimeHelpers.GetObjectValue(row["City"]);
				dataRow2["Exsisting Card NO"] = RuntimeHelpers.GetObjectValue(row["alternate_card_no"]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Card_Pin_Code"].ToString(), "0", TextCompare: false) == 0)
				{
					dataRow2["Card Pin Code"] = string.Empty;
				}
				else
				{
					dataRow2["Card Pin Code"] = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(row["Card_Pin_Code"]), "f");
				}
				dataRow2["Mobile No"] = RuntimeHelpers.GetObjectValue(row["Mobile No"]);
				dataTable.Rows.Add(dataRow2);
			}
			grdAllRecords.DataSource = dataTable;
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

	private void frmMembershipLetters_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmEmployeeType_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerReceipt_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillLists();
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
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

	private void frmCustomerReceipt_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				if (btnPrint.Enabled)
				{
					PrintReport(0);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Membership Mailing Labels Printing");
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

	private void BtnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			PrintReport(0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			strListOfSelectedShops = e.IDs;
			FilterGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCities_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			strListOfSelectedCities = e.IDs;
			FilterGrid();
			DataView defaultView = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()]).Copy().DefaultView;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "", TextCompare: false) != 0)
			{
				defaultView.RowFilter = "  [City ID] IN (" + strListOfSelectedCities + ") OR [Area ID]=0 ";
			}
			lstAreas.ListItem.ValueMember = "Area ID";
			lstAreas.ListItem.DisplayMember = "Area Name";
			lstAreas.ListItem.DataSource = defaultView;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstAreas_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			strListOfSelectedAreas = e.IDs;
			if (Conversion.Val(strListOfSelectedAreas) > 0.0)
			{
				FilterGrid();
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

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			FilterGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optExpired_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			FilterGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optTerminated_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			FilterGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCoupansPrint_Click(object sender, EventArgs e)
	{
		try
		{
			PrintReport(1);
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
			mobjModel = null;
		}
	}

	private void optActive_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			FilterGrid();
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
			if (grdAllRecords.RowCount != 0 && grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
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
