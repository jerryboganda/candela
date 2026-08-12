using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmGiftCardGeneration : Form, IGeneral
{
	private enum EnumGridBulkCard
	{
		SrNo,
		BatchNo,
		GiftCardNO,
		CardNo,
		CardType,
		CardTypeID,
		ShopName,
		ShopID,
		IsFixedDeno,
		Amount,
		ReferenceNo
	}

	private enum EnumGridSearch
	{
		CardNo,
		GiftCardShop,
		CardType,
		CardVal,
		CardGenDate,
		BatchNo,
		isFixedDeno,
		RefNo,
		IsActive,
		IsSelected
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

	[AccessedThroughProperty("TabMemberCardsPrinting")]
	private TabControl _TabMemberCardsPrinting;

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

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtNoOfGftCards")]
	private TextBox _txtNoOfGftCards;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("cmbDeno")]
	private ComboBox _cmbDeno;

	[AccessedThroughProperty("rdoOpen")]
	private RadioButton _rdoOpen;

	[AccessedThroughProperty("rdoDeno")]
	private RadioButton _rdoDeno;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("btnGenerateCards")]
	private Button _btnGenerateCards;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("grdSearch")]
	private GridEX _grdSearch;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("group")]
	private GroupBox _group;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("cboSDen")]
	private ComboBox _cboSDen;

	[AccessedThroughProperty("rdoSOpen")]
	private RadioButton _rdoSOpen;

	[AccessedThroughProperty("rdoSden")]
	private RadioButton _rdoSden;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtSRefNo")]
	private TextBox _txtSRefNo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("cboSCardType")]
	private ComboBox _cboSCardType;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtSBatchNo")]
	private TextBox _txtSBatchNo;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("txtCardSerialTo")]
	private TextBox _txtCardSerialTo;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtCardSerialFrom")]
	private TextBox _txtCardSerialFrom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("dtpTDate")]
	private DateTimePicker _dtpTDate;

	[AccessedThroughProperty("dtpFDate")]
	private DateTimePicker _dtpFDate;

	[AccessedThroughProperty("chkDeno")]
	private CheckBox _chkDeno;

	[AccessedThroughProperty("chkGenDate")]
	private CheckBox _chkGenDate;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("rdoDeactive")]
	private RadioButton _rdoDeactive;

	[AccessedThroughProperty("rdoActive")]
	private RadioButton _rdoActive;

	[AccessedThroughProperty("chkIsActive")]
	private CheckBox _chkIsActive;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnGiftCardType")]
	private ToolStripMenuItem _btnGiftCardType;

	[AccessedThroughProperty("btnGiftCardDistribution")]
	private ToolStripMenuItem _btnGiftCardDistribution;

	private NameValueCollection mobjControlList;

	private List<GiftCardGeneration> mobjModel;

	private int intPKID;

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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TabControl TabMemberCardsPrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemberCardsPrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabMemberCardsPrinting_SelectedIndexChanged;
			if (_TabMemberCardsPrinting != null)
			{
				_TabMemberCardsPrinting.SelectedIndexChanged -= value2;
			}
			_TabMemberCardsPrinting = value;
			if (_TabMemberCardsPrinting != null)
			{
				_TabMemberCardsPrinting.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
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

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop = value;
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

	internal virtual ComboBox cboCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCardType = value;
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

	internal virtual TextBox txtNoOfGftCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfGftCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSBatchNo_KeyPress;
			if (_txtNoOfGftCards != null)
			{
				_txtNoOfGftCards.KeyPress -= value2;
			}
			_txtNoOfGftCards = value;
			if (_txtNoOfGftCards != null)
			{
				_txtNoOfGftCards.KeyPress += value2;
			}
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

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual ComboBox cmbDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDeno = value;
		}
	}

	internal virtual RadioButton rdoOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDeno_CheckedChanged;
			if (_rdoOpen != null)
			{
				_rdoOpen.CheckedChanged -= value2;
			}
			_rdoOpen = value;
			if (_rdoOpen != null)
			{
				_rdoOpen.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDeno_CheckedChanged;
			if (_rdoDeno != null)
			{
				_rdoDeno.CheckedChanged -= value2;
			}
			_rdoDeno = value;
			if (_rdoDeno != null)
			{
				_rdoDeno.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefNo = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Button btnGenerateCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateCards_Click;
			if (_btnGenerateCards != null)
			{
				_btnGenerateCards.Click -= value2;
			}
			_btnGenerateCards = value;
			if (_btnGenerateCards != null)
			{
				_btnGenerateCards.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual GridEX grdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearch = value;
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

	internal virtual GroupBox group
	{
		[DebuggerNonUserCode]
		get
		{
			return _group;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_group = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual ComboBox cboSDen
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSDen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSDen = value;
		}
	}

	internal virtual RadioButton rdoSOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoSOpen = value;
		}
	}

	internal virtual RadioButton rdoSden
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoSden_CheckedChanged;
			if (_rdoSden != null)
			{
				_rdoSden.CheckedChanged -= value2;
			}
			_rdoSden = value;
			if (_rdoSden != null)
			{
				_rdoSden.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual TextBox txtSRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSRefNo = value;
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

	internal virtual ComboBox cboSCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSCardType = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtSBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSBatchNo_KeyPress;
			if (_txtSBatchNo != null)
			{
				_txtSBatchNo.KeyPress -= value2;
			}
			_txtSBatchNo = value;
			if (_txtSBatchNo != null)
			{
				_txtSBatchNo.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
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
			EventHandler value2 = btnPrint_Click;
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual TextBox txtCardSerialTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardSerialTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtCardSerialTo != null)
			{
				_txtCardSerialTo.MouseHover -= value2;
				_txtCardSerialTo.KeyPress -= value3;
			}
			_txtCardSerialTo = value;
			if (_txtCardSerialTo != null)
			{
				_txtCardSerialTo.MouseHover += value2;
				_txtCardSerialTo.KeyPress += value3;
			}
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

	internal virtual TextBox txtCardSerialFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardSerialFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtCardSerialFrom != null)
			{
				_txtCardSerialFrom.MouseHover -= value2;
				_txtCardSerialFrom.KeyPress -= value3;
			}
			_txtCardSerialFrom = value;
			if (_txtCardSerialFrom != null)
			{
				_txtCardSerialFrom.MouseHover += value2;
				_txtCardSerialFrom.KeyPress += value3;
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

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual DateTimePicker dtpTDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTDate = value;
		}
	}

	internal virtual DateTimePicker dtpFDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFDate = value;
		}
	}

	internal virtual CheckBox chkDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDeno_CheckedChanged;
			if (_chkDeno != null)
			{
				_chkDeno.CheckedChanged -= value2;
			}
			_chkDeno = value;
			if (_chkDeno != null)
			{
				_chkDeno.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkGenDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGenDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_chkGenDate != null)
			{
				_chkGenDate.CheckedChanged -= value2;
			}
			_chkGenDate = value;
			if (_chkGenDate != null)
			{
				_chkGenDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual RadioButton rdoDeactive
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDeactive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDeactive = value;
		}
	}

	internal virtual RadioButton rdoActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoActive = value;
		}
	}

	internal virtual CheckBox chkIsActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsActive_CheckedChanged;
			if (_chkIsActive != null)
			{
				_chkIsActive.CheckedChanged -= value2;
			}
			_chkIsActive = value;
			if (_chkIsActive != null)
			{
				_chkIsActive.CheckedChanged += value2;
			}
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

	internal virtual ToolStripMenuItem btnGiftCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGiftCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGiftCardType_Click;
			if (_btnGiftCardType != null)
			{
				_btnGiftCardType.Click -= value2;
			}
			_btnGiftCardType = value;
			if (_btnGiftCardType != null)
			{
				_btnGiftCardType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGiftCardDistribution
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGiftCardDistribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGiftCardDistribution_Click;
			if (_btnGiftCardDistribution != null)
			{
				_btnGiftCardDistribution.Click -= value2;
			}
			_btnGiftCardDistribution = value;
			if (_btnGiftCardDistribution != null)
			{
				_btnGiftCardDistribution.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmGiftCardGeneration()
	{
		base.KeyDown += frmGiftCardGeneration_KeyDown;
		base.Load += frmGiftCardGeneration_Load;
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
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnGiftCardType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGiftCardDistribution = new System.Windows.Forms.ToolStripMenuItem();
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
		this.TabMemberCardsPrinting = new System.Windows.Forms.TabControl();
		this.TabPgCustomerCardPrint = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGenerateCards = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cmbDeno = new System.Windows.Forms.ComboBox();
		this.rdoOpen = new System.Windows.Forms.RadioButton();
		this.rdoDeno = new System.Windows.Forms.RadioButton();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtNoOfGftCards = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.grdSearch = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.group = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkIsActive = new System.Windows.Forms.CheckBox();
		this.rdoDeactive = new System.Windows.Forms.RadioButton();
		this.rdoActive = new System.Windows.Forms.RadioButton();
		this.chkDeno = new System.Windows.Forms.CheckBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.txtCardSerialTo = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtCardSerialFrom = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.chkGenDate = new System.Windows.Forms.CheckBox();
		this.dtpTDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFDate = new System.Windows.Forms.DateTimePicker();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.cboSDen = new System.Windows.Forms.ComboBox();
		this.rdoSOpen = new System.Windows.Forms.RadioButton();
		this.rdoSden = new System.Windows.Forms.RadioButton();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtSRefNo = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.cboSCardType = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtSBatchNo = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.TabMemberCardsPrinting.SuspendLayout();
		this.TabPgCustomerCardPrint.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
		this.group.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.SuspendLayout();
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(737, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnGiftCardType, this.btnGiftCardDistribution });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnGiftCardType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGiftCardType.Name = "btnGiftCardType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnGiftCardType;
		size = new System.Drawing.Size(186, 22);
		toolStripMenuItem.Size = size;
		this.btnGiftCardType.Text = "Gift Card Type";
		this.btnGiftCardDistribution.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGiftCardDistribution.Name = "btnGiftCardDistribution";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnGiftCardDistribution;
		size = new System.Drawing.Size(186, 22);
		toolStripMenuItem2.Size = size;
		this.btnGiftCardDistribution.Text = "Gift Card Distribution";
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(976, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button2.Size = size;
		this.btnExit.TabIndex = 6;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 0;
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
		this.btnLast.TabIndex = 5;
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
		this.btnNew.TabIndex = 2;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabMemberCardsPrinting.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabMemberCardsPrinting.Controls.Add(this.TabPgCustomerCardPrint);
		this.TabMemberCardsPrinting.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabMemberCardsPrinting = this.TabMemberCardsPrinting;
		location = new System.Drawing.Point(0, -2);
		tabMemberCardsPrinting.Location = location;
		System.Windows.Forms.TabControl tabMemberCardsPrinting2 = this.TabMemberCardsPrinting;
		margin = new System.Windows.Forms.Padding(0);
		tabMemberCardsPrinting2.Margin = margin;
		this.TabMemberCardsPrinting.Name = "TabMemberCardsPrinting";
		System.Windows.Forms.TabControl tabMemberCardsPrinting3 = this.TabMemberCardsPrinting;
		location = new System.Drawing.Point(0, 0);
		tabMemberCardsPrinting3.Padding = location;
		this.TabMemberCardsPrinting.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberCardsPrinting4 = this.TabMemberCardsPrinting;
		size = new System.Drawing.Size(1021, 555);
		tabMemberCardsPrinting4.Size = size;
		this.TabMemberCardsPrinting.TabIndex = 2;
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
		this.TabPgCustomerCardPrint.Text = "Gift Card Generation";
		this.TabPgCustomerCardPrint.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 208);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 317);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		size = new System.Drawing.Size(999, 271);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 208);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox3.Controls.Add(this.btnGenerateCards);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.txtRefNo);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.txtNoOfGftCards);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.cboCardType);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.cboShop);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.txtBatchNo);
		this.GroupBox3.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(7, 14);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(493, 185);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnGenerateCards;
		location = new System.Drawing.Point(364, 126);
		button21.Location = location;
		this.btnGenerateCards.Name = "btnGenerateCards";
		System.Windows.Forms.Button button22 = this.btnGenerateCards;
		size = new System.Drawing.Size(126, 53);
		button22.Size = size;
		this.btnGenerateCards.TabIndex = 11;
		this.btnGenerateCards.Text = "Generate Cards";
		this.btnGenerateCards.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox4.Controls.Add(this.cmbDeno);
		this.GroupBox4.Controls.Add(this.rdoOpen);
		this.GroupBox4.Controls.Add(this.rdoDeno);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(256, 11);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(231, 106);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 10;
		this.GroupBox4.TabStop = false;
		this.cmbDeno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDeno.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDeno;
		location = new System.Drawing.Point(103, 12);
		comboBox.Location = location;
		this.cmbDeno.Name = "cmbDeno";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDeno;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbDeno.TabIndex = 2;
		this.rdoOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoOpen;
		location = new System.Drawing.Point(7, 39);
		radioButton.Location = location;
		this.rdoOpen.Name = "rdoOpen";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton2.Size = size;
		this.rdoOpen.TabIndex = 1;
		this.rdoOpen.TabStop = true;
		this.rdoOpen.Text = "Open";
		this.rdoOpen.UseVisualStyleBackColor = true;
		this.rdoDeno.AutoSize = true;
		this.rdoDeno.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDeno;
		location = new System.Drawing.Point(7, 12);
		radioButton3.Location = location;
		this.rdoDeno.Name = "rdoDeno";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDeno;
		size = new System.Drawing.Size(95, 17);
		radioButton4.Size = size;
		this.rdoDeno.TabIndex = 0;
		this.rdoDeno.TabStop = true;
		this.rdoDeno.Text = "Denominations";
		this.rdoDeno.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtRefNo;
		location = new System.Drawing.Point(95, 124);
		textBox.Location = location;
		this.txtRefNo.MaxLength = 300;
		this.txtRefNo.Multiline = true;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox2 = this.txtRefNo;
		size = new System.Drawing.Size(263, 55);
		textBox2.Size = size;
		this.txtRefNo.TabIndex = 9;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(5, 126);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(77, 13);
		label2.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Reference No.";
		System.Windows.Forms.TextBox textBox3 = this.txtNoOfGftCards;
		location = new System.Drawing.Point(95, 96);
		textBox3.Location = location;
		this.txtNoOfGftCards.MaxLength = 5;
		this.txtNoOfGftCards.Name = "txtNoOfGftCards";
		System.Windows.Forms.TextBox textBox4 = this.txtNoOfGftCards;
		size = new System.Drawing.Size(154, 20);
		textBox4.Size = size;
		this.txtNoOfGftCards.TabIndex = 7;
		this.txtNoOfGftCards.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(5, 98);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(85, 13);
		label4.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "No. of Gift Cards";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboCardType;
		location = new System.Drawing.Point(95, 69);
		comboBox3.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox4 = this.cboCardType;
		size = new System.Drawing.Size(154, 21);
		comboBox4.Size = size;
		this.cboCardType.TabIndex = 5;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(5, 73);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Card Type";
		this.cboShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboShop;
		location = new System.Drawing.Point(95, 40);
		comboBox5.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cboShop;
		size = new System.Drawing.Size(154, 21);
		comboBox6.Size = size;
		this.cboShop.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(5, 44);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label8.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Shop Name";
		System.Windows.Forms.TextBox textBox5 = this.txtBatchNo;
		location = new System.Drawing.Point(95, 14);
		textBox5.Location = location;
		this.txtBatchNo.Name = "txtBatchNo";
		this.txtBatchNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtBatchNo;
		size = new System.Drawing.Size(154, 20);
		textBox6.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(5, 16);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label10.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Batch No.";
		this.TabPage1.Controls.Add(this.GroupBox8);
		this.TabPage1.Controls.Add(this.group);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1013, 529);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Search";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.grdSearch);
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox8;
		location = new System.Drawing.Point(4, 178);
		groupBox9.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox8;
		size = new System.Drawing.Size(1006, 355);
		groupBox10.Size = size;
		this.GroupBox8.TabIndex = 2;
		this.GroupBox8.TabStop = false;
		this.grdSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSearch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearch.EmptyRows = true;
		this.grdSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearch.GroupByBoxVisible = false;
		this.grdSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSearch;
		location = new System.Drawing.Point(6, 40);
		gridEX3.Location = location;
		this.grdSearch.Name = "grdSearch";
		this.grdSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSearch;
		size = new System.Drawing.Size(999, 309);
		gridEX4.Size = size;
		this.grdSearch.TabIndex = 0;
		this.grdSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.group.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.group.Controls.Add(this.GroupBox5);
		this.group.Controls.Add(this.chkDeno);
		this.group.Controls.Add(this.btnPrint);
		this.group.Controls.Add(this.GroupBox10);
		this.group.Controls.Add(this.GroupBox9);
		this.group.Controls.Add(this.GroupBox7);
		this.group.Controls.Add(this.btnSearch);
		this.group.Controls.Add(this.GroupBox6);
		this.group.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.group;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.group.Name = "group";
		System.Windows.Forms.GroupBox groupBox12 = this.group;
		size = new System.Drawing.Size(1006, 169);
		groupBox12.Size = size;
		this.group.TabIndex = 1;
		this.group.TabStop = false;
		this.GroupBox5.Controls.Add(this.chkIsActive);
		this.GroupBox5.Controls.Add(this.rdoDeactive);
		this.GroupBox5.Controls.Add(this.rdoActive);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(750, 86);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(239, 37);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 16;
		this.GroupBox5.TabStop = false;
		this.chkIsActive.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkIsActive;
		location = new System.Drawing.Point(4, 3);
		checkBox.Location = location;
		this.chkIsActive.Name = "chkIsActive";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsActive;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkIsActive.TabIndex = 17;
		this.chkIsActive.UseVisualStyleBackColor = true;
		this.rdoDeactive.AutoSize = true;
		this.rdoDeactive.Enabled = false;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoDeactive;
		location = new System.Drawing.Point(91, 12);
		radioButton5.Location = location;
		this.rdoDeactive.Name = "rdoDeactive";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoDeactive;
		size = new System.Drawing.Size(63, 17);
		radioButton6.Size = size;
		this.rdoDeactive.TabIndex = 3;
		this.rdoDeactive.TabStop = true;
		this.rdoDeactive.Text = "Inactive";
		this.rdoDeactive.UseVisualStyleBackColor = true;
		this.rdoActive.AutoSize = true;
		this.rdoActive.Checked = true;
		this.rdoActive.Enabled = false;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoActive;
		location = new System.Drawing.Point(21, 12);
		radioButton7.Location = location;
		this.rdoActive.Name = "rdoActive";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoActive;
		size = new System.Drawing.Size(55, 17);
		radioButton8.Size = size;
		this.rdoActive.TabIndex = 2;
		this.rdoActive.TabStop = true;
		this.rdoActive.Text = "Active";
		this.rdoActive.UseVisualStyleBackColor = true;
		this.chkDeno.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDeno;
		location = new System.Drawing.Point(515, 15);
		checkBox3.Location = location;
		this.chkDeno.Name = "chkDeno";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDeno;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkDeno.TabIndex = 15;
		this.chkDeno.UseVisualStyleBackColor = true;
		this.btnPrint.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnPrint;
		location = new System.Drawing.Point(900, 127);
		button23.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button24 = this.btnPrint;
		size = new System.Drawing.Size(89, 32);
		button24.Size = size;
		this.btnPrint.TabIndex = 14;
		this.btnPrint.Text = "Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.txtCardSerialTo);
		this.GroupBox10.Controls.Add(this.Label9);
		this.GroupBox10.Controls.Add(this.txtCardSerialFrom);
		this.GroupBox10.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox10;
		location = new System.Drawing.Point(748, 14);
		groupBox15.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox10;
		size = new System.Drawing.Size(241, 72);
		groupBox16.Size = size;
		this.GroupBox10.TabIndex = 13;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Gift Card No.";
		System.Windows.Forms.TextBox textBox7 = this.txtCardSerialTo;
		location = new System.Drawing.Point(82, 44);
		textBox7.Location = location;
		this.txtCardSerialTo.MaxLength = 5;
		this.txtCardSerialTo.Name = "txtCardSerialTo";
		System.Windows.Forms.TextBox textBox8 = this.txtCardSerialTo;
		size = new System.Drawing.Size(154, 20);
		textBox8.Size = size;
		this.txtCardSerialTo.TabIndex = 5;
		this.txtCardSerialTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label9;
		location = new System.Drawing.Point(9, 46);
		label11.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label12 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label12.Size = size;
		this.Label9.TabIndex = 4;
		this.Label9.Text = "To";
		System.Windows.Forms.TextBox textBox9 = this.txtCardSerialFrom;
		location = new System.Drawing.Point(81, 19);
		textBox9.Location = location;
		this.txtCardSerialFrom.MaxLength = 5;
		this.txtCardSerialFrom.Name = "txtCardSerialFrom";
		System.Windows.Forms.TextBox textBox10 = this.txtCardSerialFrom;
		size = new System.Drawing.Size(154, 20);
		textBox10.Size = size;
		this.txtCardSerialFrom.TabIndex = 3;
		this.txtCardSerialFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(8, 21);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label14.Size = size;
		this.Label7.TabIndex = 2;
		this.Label7.Text = "From";
		this.GroupBox9.Controls.Add(this.chkGenDate);
		this.GroupBox9.Controls.Add(this.dtpTDate);
		this.GroupBox9.Controls.Add(this.dtpFDate);
		this.GroupBox9.Controls.Add(this.Label12);
		this.GroupBox9.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox9;
		location = new System.Drawing.Point(269, 14);
		groupBox17.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox9;
		size = new System.Drawing.Size(234, 106);
		groupBox18.Size = size;
		this.GroupBox9.TabIndex = 12;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "     Card Generation Date";
		this.chkGenDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkGenDate;
		location = new System.Drawing.Point(6, 0);
		checkBox5.Location = location;
		this.chkGenDate.Name = "chkGenDate";
		System.Windows.Forms.CheckBox checkBox6 = this.chkGenDate;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkGenDate.TabIndex = 16;
		this.chkGenDate.UseVisualStyleBackColor = true;
		this.dtpTDate.Enabled = false;
		this.dtpTDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTDate;
		location = new System.Drawing.Point(72, 48);
		dateTimePicker.Location = location;
		this.dtpTDate.Name = "dtpTDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker2.Size = size;
		this.dtpTDate.TabIndex = 5;
		this.dtpFDate.Enabled = false;
		this.dtpFDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFDate;
		location = new System.Drawing.Point(72, 22);
		dateTimePicker3.Location = location;
		this.dtpFDate.Name = "dtpFDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker4.Size = size;
		this.dtpFDate.TabIndex = 4;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label12;
		location = new System.Drawing.Point(6, 52);
		label15.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label16 = this.Label12;
		size = new System.Drawing.Size(20, 13);
		label16.Size = size;
		this.Label12.TabIndex = 3;
		this.Label12.Text = "To";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label11;
		location = new System.Drawing.Point(6, 24);
		label17.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label18 = this.Label11;
		size = new System.Drawing.Size(30, 13);
		label18.Size = size;
		this.Label11.TabIndex = 1;
		this.Label11.Text = "From";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox7.Controls.Add(this.cboSDen);
		this.GroupBox7.Controls.Add(this.rdoSOpen);
		this.GroupBox7.Controls.Add(this.rdoSden);
		this.GroupBox7.Enabled = false;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox7;
		location = new System.Drawing.Point(508, 19);
		groupBox19.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox7;
		size = new System.Drawing.Size(235, 103);
		groupBox20.Size = size;
		this.GroupBox7.TabIndex = 10;
		this.GroupBox7.TabStop = false;
		this.cboSDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSDen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboSDen;
		location = new System.Drawing.Point(103, 12);
		comboBox7.Location = location;
		this.cboSDen.Name = "cboSDen";
		System.Windows.Forms.ComboBox comboBox8 = this.cboSDen;
		size = new System.Drawing.Size(127, 21);
		comboBox8.Size = size;
		this.cboSDen.TabIndex = 2;
		this.rdoSOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoSOpen;
		location = new System.Drawing.Point(7, 39);
		radioButton9.Location = location;
		this.rdoSOpen.Name = "rdoSOpen";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoSOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.rdoSOpen.TabIndex = 1;
		this.rdoSOpen.TabStop = true;
		this.rdoSOpen.Text = "Open";
		this.rdoSOpen.UseVisualStyleBackColor = true;
		this.rdoSden.AutoSize = true;
		this.rdoSden.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoSden;
		location = new System.Drawing.Point(7, 12);
		radioButton11.Location = location;
		this.rdoSden.Name = "rdoSden";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoSden;
		size = new System.Drawing.Size(95, 17);
		radioButton12.Size = size;
		this.rdoSden.TabIndex = 0;
		this.rdoSden.TabStop = true;
		this.rdoSden.Text = "Denominations";
		this.rdoSden.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSearch;
		location = new System.Drawing.Point(805, 127);
		button25.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button26 = this.btnSearch;
		size = new System.Drawing.Size(89, 32);
		button26.Size = size;
		this.btnSearch.TabIndex = 11;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox6.Controls.Add(this.txtSRefNo);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.cboSCardType);
		this.GroupBox6.Controls.Add(this.Label8);
		this.GroupBox6.Controls.Add(this.txtSBatchNo);
		this.GroupBox6.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(7, 14);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(255, 106);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.TextBox textBox11 = this.txtSRefNo;
		location = new System.Drawing.Point(95, 70);
		textBox11.Location = location;
		this.txtSRefNo.MaxLength = 300;
		this.txtSRefNo.Multiline = true;
		this.txtSRefNo.Name = "txtSRefNo";
		System.Windows.Forms.TextBox textBox12 = this.txtSRefNo;
		size = new System.Drawing.Size(154, 27);
		textBox12.Size = size;
		this.txtSRefNo.TabIndex = 9;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(5, 72);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(77, 13);
		label20.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Reference No.";
		this.cboSCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboSCardType;
		location = new System.Drawing.Point(95, 41);
		comboBox9.Location = location;
		this.cboSCardType.Name = "cboSCardType";
		System.Windows.Forms.ComboBox comboBox10 = this.cboSCardType;
		size = new System.Drawing.Size(154, 21);
		comboBox10.Size = size;
		this.cboSCardType.TabIndex = 5;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(5, 45);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(59, 13);
		label22.Size = size;
		this.Label8.TabIndex = 4;
		this.Label8.Text = "Card Type:";
		System.Windows.Forms.TextBox textBox13 = this.txtSBatchNo;
		location = new System.Drawing.Point(95, 14);
		textBox13.Location = location;
		this.txtSBatchNo.MaxLength = 5;
		this.txtSBatchNo.Name = "txtSBatchNo";
		System.Windows.Forms.TextBox textBox14 = this.txtSBatchNo;
		size = new System.Drawing.Size(154, 20);
		textBox14.Size = size;
		this.txtSBatchNo.TabIndex = 1;
		this.txtSBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label10;
		location = new System.Drawing.Point(5, 16);
		label23.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label24 = this.Label10;
		size = new System.Drawing.Size(55, 13);
		label24.Size = size;
		this.Label10.TabIndex = 0;
		this.Label10.Text = "Batch No.";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberCardsPrinting);
		this.KeyPreview = true;
		this.Name = "frmGiftCardGeneration";
		this.Text = "Gift Card Generation";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.TabMemberCardsPrinting.ResumeLayout(false);
		this.TabPgCustomerCardPrint.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
		this.group.ResumeLayout(false);
		this.group.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].Caption = "Is Fixed Denomination";
			grdAllRecords.RootTable.Columns[0].Width = 50;
			grdAllRecords.RootTable.Columns[1].Width = 70;
			grdAllRecords.RootTable.Columns[2].Width = 150;
			grdAllRecords.RootTable.Columns[4].Width = 120;
			grdAllRecords.RootTable.Columns[6].Width = 120;
			grdAllRecords.RootTable.Columns[8].Width = 120;
			grdAllRecords.RootTable.Columns[9].Width = 100;
			grdAllRecords.RootTable.Columns[10].Width = 450;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				cboShop.DisplayMember = "Shop";
				cboShop.ValueMember = "Shop ID";
				cboShop.DataSource = dataSource;
			}
			DataTable cardType = new GiftCardGenerationDAL().GetCardType();
			DataTable cardType2 = new GiftCardGenerationDAL().GetCardType();
			DataRow dataRow = cardType.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType.Rows.InsertAt(dataRow, 0);
			cboCardType.DisplayMember = "Name";
			cboCardType.ValueMember = "ID";
			cboCardType.DataSource = cardType;
			DataRow dataRow2 = cardType2.NewRow();
			dataRow2["ID"] = 0;
			dataRow2["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType2.Rows.InsertAt(dataRow2, 0);
			cboSCardType.DisplayMember = "Name";
			cboSCardType.ValueMember = "ID";
			cboSCardType.DataSource = cardType2;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable.Columns.Add("Denomination");
			dataTable2.Columns.Add("Denomination");
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Denominations");
			string[] array = systemConfigurationValue.Split('|');
			string[] array2 = array;
			foreach (string value in array2)
			{
				DataRow dataRow3 = dataTable.NewRow();
				DataRow dataRow4 = dataTable2.NewRow();
				dataRow3[0] = value;
				dataRow4[0] = value;
				dataTable.Rows.Add(dataRow3);
				dataTable2.Rows.Add(dataRow4);
			}
			DataRow dataRow5 = dataTable.NewRow();
			dataRow5["Denomination"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow5, 0);
			cmbDeno.DisplayMember = "Denomination";
			cmbDeno.ValueMember = "Denomination";
			cmbDeno.DataSource = dataTable;
			DataRow dataRow6 = dataTable2.NewRow();
			dataRow6["Denomination"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow6, 0);
			cboSDen.DisplayMember = "Denomination";
			cboSDen.ValueMember = "Denomination";
			cboSDen.DataSource = dataTable2;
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
			mobjModel = new List<GiftCardGeneration>();
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable == null || dataTable.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				GiftCardGeneration giftCardGeneration = new GiftCardGeneration();
				giftCardGeneration.Batch_No = Conversions.ToInteger(txtBatchNo.Text);
				giftCardGeneration.CardNo = Conversions.ToInteger(row["CardNo."]);
				giftCardGeneration.Shop_Id = Conversions.ToString(cboShop.SelectedValue);
				giftCardGeneration.Curr_Loc = Conversions.ToString(cboShop.SelectedValue);
				giftCardGeneration.Card_Type_id = Conversions.ToInteger(cboCardType.SelectedValue);
				giftCardGeneration.No_of_gift_card = Conversions.ToInteger(txtNoOfGftCards.Text);
				giftCardGeneration.is_Fixed_den = Conversions.ToBoolean(row["IsFixedDeno"]);
				giftCardGeneration.Amount = Conversions.ToDecimal(row["Amount"]);
				giftCardGeneration.Ref_no = txtRefNo.Text;
				giftCardGeneration.created_by = ModUtlVariables.gObjUserInfo.UserID;
				mobjModel.Add(giftCardGeneration);
			}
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
			if (cboShop.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGiftCardShop"));
				cboShop.Focus();
				result = false;
				return result;
			}
			if (cboCardType.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGftCardType"));
				cboCardType.Focus();
				result = false;
				return result;
			}
			if ((rdoDeno.Checked && cmbDeno.SelectedIndex == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGiftCardDeno"));
				rdoDeno.Focus();
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfGftCards.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidValInNoOfGiftCard"));
				txtNoOfGftCards.Text = string.Empty;
				txtNoOfGftCards.Focus();
				result = false;
				return result;
			}
			if (!Versioned.IsNumeric(txtNoOfGftCards.Text))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidValInNoOfGiftCard"));
				txtNoOfGftCards.Text = string.Empty;
				txtNoOfGftCards.Focus();
				result = false;
				return result;
			}
			if (Conversions.ToInteger(txtNoOfGftCards.Text) <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidValInNoOfGiftCard"));
				txtNoOfGftCards.Text = string.Empty;
				txtNoOfGftCards.Focus();
				result = false;
				return result;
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
			txtBatchNo.Text = Conversions.ToString(new GiftCardGenerationDAL().GetBatchNo());
			cboShop.SelectedValue = 0;
			cboCardType.SelectedValue = 0;
			txtRefNo.Text = string.Empty;
			txtNoOfGftCards.Text = string.Empty;
			cmbDeno.SelectedValue = ModUtlVariables.gstrComboZeroIndexString;
			rdoDeno.Checked = true;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if (grdAllRecords.RecordCount < 1)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gmsgNoGiftCard"));
			}
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				FillModel();
				if (new GiftCardGenerationDAL().AddBulkCardInfo(mobjModel))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGiftCardGenerated"));
					ReSetControls();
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

	private void frmGiftCardGeneration_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmGiftCardGeneration_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			txtBatchNo.Text = Conversions.ToString(new GiftCardGenerationDAL().GetBatchNo());
			FillCombos();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Fixed_denominations").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				rdoOpen.Enabled = false;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnSearch_Click(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateCards_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				GenerateBulkInfo();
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

	private void GenerateBulkInfo()
	{
		string text = "";
		string text2 = "";
		checked
		{
			try
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] = ", cboShop.SelectedValue)));
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = filterDataFromDataTable[0][23].ToString();
				}
				DataTable cardType = new GiftCardGenerationDAL().GetCardType();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(cardType, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ID=", cboCardType.SelectedValue), "")));
				if (filterDataFromDataTable2 != null && filterDataFromDataTable2.Count != 0)
				{
					text2 = filterDataFromDataTable2[0][2].ToString();
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("SrNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("BatchNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("GiftCardNo.", typeof(string)));
				dataTable.Columns.Add(new DataColumn("CardNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("CardType", typeof(string)));
				dataTable.Columns.Add(new DataColumn("CardTypeID", typeof(int)));
				dataTable.Columns.Add(new DataColumn("ShopName", typeof(string)));
				dataTable.Columns.Add(new DataColumn("ShopID", typeof(int)));
				dataTable.Columns.Add(new DataColumn("IsFixedDeno", typeof(bool)));
				dataTable.Columns.Add(new DataColumn("Amount", typeof(decimal)));
				dataTable.Columns.Add(new DataColumn("ReferenceNo.", typeof(string)));
				int num = (int)Math.Round(Conversion.Val(txtNoOfGftCards.Text) - 1.0);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int nextCardNo;
					try
					{
						nextCardNo = new GiftCardGenerationDAL().GetNextCardNo(Conversions.ToInteger(cboShop.SelectedValue));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["SrNo."] = num2 + 1;
					dataRow["BatchNo."] = txtBatchNo.Text;
					string text3 = Conversions.ToString(nextCardNo + num2);
					text3 = text3.PadLeft(6, '0');
					dataRow["GiftCardNO."] = text + "-" + text3 + "-" + text2;
					dataRow["CardNo."] = nextCardNo + num2;
					dataRow["CardType"] = cboCardType.Text;
					dataRow["CardTypeID"] = RuntimeHelpers.GetObjectValue(cboCardType.SelectedValue);
					dataRow["ShopName"] = cboShop.Text;
					dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(cboShop.SelectedValue);
					if (rdoDeno.Checked)
					{
						dataRow["IsFixedDeno"] = true;
						dataRow["Amount"] = cmbDeno.Text;
					}
					else
					{
						dataRow["IsFixedDeno"] = false;
						dataRow["Amount"] = 0;
					}
					dataRow["ReferenceNo."] = txtRefNo.Text;
					dataTable.Rows.Add(dataRow);
					num2++;
				}
				if (dataTable.Rows.Count > 0)
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFDate.Value.Date, dtpTDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				return;
			}
			string text = default(string);
			if (chkGenDate.Checked)
			{
				text = " And Card_Gen_Date between '" + dtpFDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and  '" + dtpTDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSBatchNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and Batch_no=" + txtSBatchNo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSCardType.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tbldefcards.card_type_id=", cboSCardType.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSRefNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and ref_no='" + txtSRefNo.Text + "' ";
			}
			if (chkDeno.Checked)
			{
				text = ((!rdoSden.Checked) ? (text + " and is_fixed_den=0 ") : (text + " and is_fixed_den=1 "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(cboSDen.SelectedValue, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and Amount = ", cboSDen.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCardSerialFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no >=" + txtCardSerialFrom.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCardSerialTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no <=" + txtCardSerialTo.Text + " ";
			}
			if (chkIsActive.Checked)
			{
				text = ((!rdoDeactive.Checked) ? (text + " and isnull(IsActive,0) =0 ") : (text + " and IsActive =1 "));
			}
			DataTable all = new GiftCardGenerationDAL().GetAll(text);
			if (all != null)
			{
				if (all.Rows.Count > 0)
				{
					btnPrint.Enabled = true;
				}
				else
				{
					btnPrint.Enabled = false;
				}
			}
			else
			{
				btnPrint.Enabled = false;
			}
			grdSearch.DataSource = all;
			grdSearch.RetrieveStructure();
			ApplySearchGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplySearchGridSettings(string Condition = "")
	{
		try
		{
			grdSearch.RootTable.Columns[0].Width = 150;
			grdSearch.RootTable.Columns[1].Width = 150;
			grdSearch.RootTable.Columns[2].Width = 150;
			grdSearch.RootTable.Columns[3].Width = 100;
			grdSearch.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSearch.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[4].Width = 150;
			grdSearch.RootTable.Columns[5].Width = 60;
			grdSearch.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[6].Width = 100;
			grdSearch.RootTable.Columns[7].Width = 250;
			grdSearch.RootTable.Columns[8].Width = 100;
			grdSearch.RootTable.Columns[8].EditType = EditType.CheckBox;
			grdSearch.RootTable.Columns[9].FilterEditType = FilterEditType.CheckBox;
			grdSearch.RootTable.Columns[9].EditType = EditType.CheckBox;
			grdSearch.RootTable.Columns[9].ActAsSelector = true;
			grdSearch.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdSearch.RootTable.Columns[7].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSearch", grdSearch);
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

	private void TabMemberCardsPrinting_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabMemberCardsPrinting.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				btnNew.Enabled = true;
			}
			else
			{
				btnSave.Enabled = false;
				btnNew.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtSBatchNo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-'))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		try
		{
			grdSearch.Refresh();
			grdSearch.Update();
			grdSearch.UpdateData();
			GridEXRow[] checkedRows = grdSearch.GetCheckedRows();
			if (checkedRows.Length > 0)
			{
				DataTable dataTable = new DataTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "CouponNo";
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(double);
				dataColumn2.ColumnName = "Disc_Per";
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(SqlBinary);
				dataColumn3.ColumnName = "Barcode";
				dataTable.Columns.Add(dataColumn);
				dataTable.Columns.Add(dataColumn2);
				dataTable.Columns.Add(dataColumn3);
				BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
				barcodeProfessional.Symbology = Symbology.Code128;
				barcodeProfessional.Extended = true;
				barcodeProfessional.AddChecksum = false;
				barcodeProfessional.BarHeight = 0.4000000059604645;
				GridEXRow[] checkedRows2 = grdSearch.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows2)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["CouponNo"] = gridEXRow.Cells[0].Text;
					dataRow["Disc_Per"] = gridEXRow.Cells[3].Text;
					barcodeProfessional.Code = gridEXRow.Cells[0].Text;
					barcodeProfessional.DisplayCode = false;
					byte[] barcodeImage = barcodeProfessional.GetBarcodeImage(ImageFormat.Png);
					dataRow["Barcode"] = barcodeImage;
					dataTable.Rows.Add(dataRow);
				}
				Hashtable hashtable = new Hashtable();
				hashtable.Add("ReportPath", "\\Customer Reports\\rptGiftCoupons.rpt");
				hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				try
				{
					SqlCommand sqlCommand = new SqlCommand();
					sqlCommand.CommandText = "Delete from tblRptGiftCards ";
					sqlCommand.CommandType = CommandType.Text;
					sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					sqlCommand.CommandTimeout = 30000;
					sqlCommand.Connection = sqlConnection;
					sqlCommand.ExecuteNonQuery();
					sqlCommand = new SqlCommand();
					sqlCommand.CommandText = "spGiftCardsCoupons";
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add("@Barcode", SqlDbType.VarBinary);
					sqlCommand.Parameters.Add("@CouponNo", SqlDbType.NVarChar, 200);
					sqlCommand.Parameters.Add("@Disc_Per", SqlDbType.Decimal);
					foreach (DataRow row in dataTable.Rows)
					{
						sqlCommand.Parameters["@Barcode"].Value = RuntimeHelpers.GetObjectValue(row["Barcode"]);
						sqlCommand.Parameters["@CouponNo"].Value = RuntimeHelpers.GetObjectValue(row["CouponNo"]);
						sqlCommand.Parameters["@Disc_Per"].Value = RuntimeHelpers.GetObjectValue(row["Disc_Per"]);
						sqlConnection = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection.Open();
						sqlCommand.CommandTimeout = 30000;
						sqlCommand.Connection = sqlConnection;
						sqlCommand.ExecuteNonQuery();
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
				}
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
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				GiftCardGenerationDAL giftCardGenerationDAL = new GiftCardGenerationDAL();
				giftCardGenerationDAL.ProPrintGiftCards((DataTable)grdSearch.DataSource, ModUtlVariables.gObjUserInfo.POSCode);
				Hashtable hashtable2 = new Hashtable();
				hashtable2.Add("ReportPath", "\\Gift Card Reports\\rptPrintGiftCards.rpt");
				hashtable2.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable2.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
				{
					hashtable2.Add("ShowHeader", true);
				}
				else
				{
					hashtable2.Add("ShowHeader", false);
				}
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
				{
					hashtable2.Add("ShowAddress", true);
				}
				else
				{
					hashtable2.Add("ShowAddress", false);
				}
				hashtable2.Add("@FromDate", dtpFDate.Value.ToString("yyyy-MM-dd"));
				hashtable2.Add("@ToDate", dtpTDate.Value.ToString("yyyy-MM-dd"));
				hashtable2.Add("@POS", ModUtlVariables.gObjUserInfo.POSCode);
				if (mobjControlList["btnPrint"] == null)
				{
					hashtable2.Add("PrintRights", "False");
				}
				else
				{
					hashtable2.Add("PrintRights", "True");
				}
				if (mobjControlList["btnExport"] == null)
				{
					hashtable2.Add("ExportRights", "False");
				}
				else
				{
					hashtable2.Add("ExportRights", "True");
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable2);
				rptViewer rptViewer3 = new rptViewer();
				rptViewer3.Text = Text;
				rptViewer3.Show();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection != null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void rdoDeno_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoDeno.Checked)
			{
				cmbDeno.Enabled = true;
				return;
			}
			cmbDeno.Enabled = false;
			cmbDeno.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdoSden_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoSden.Checked)
			{
				cboSDen.Enabled = true;
				return;
			}
			cboSDen.Enabled = false;
			cboSDen.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDeno_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDeno.Checked)
			{
				GroupBox7.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Fixed_denominations").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					rdoSOpen.Enabled = false;
				}
			}
			else
			{
				GroupBox7.Enabled = false;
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

	private void txtCardSerialFrom_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = "For Gift Card No.";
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
			toolTip2.SetToolTip(txtCardSerialFrom, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2.SetToolTip(txtCardSerialFrom, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkGenDate.Checked)
			{
				dtpFDate.Enabled = true;
				dtpTDate.Enabled = true;
			}
			else
			{
				dtpFDate.Enabled = false;
				dtpTDate.Enabled = false;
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

	private void chkIsActive_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsActive.Checked)
			{
				rdoActive.Enabled = true;
				rdoDeactive.Enabled = true;
			}
			else
			{
				rdoActive.Enabled = false;
				rdoDeactive.Enabled = false;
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

	private void btnGiftCardType_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCardType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGiftCardDistribution_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGiftCardDistribution);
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
