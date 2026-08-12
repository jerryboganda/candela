using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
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
public class frmGiftCardDistribution : Form, IGeneral
{
	private enum EnumGridSearch
	{
		SrNo,
		BatchNo,
		Cardid,
		GiftCardNO,
		GiftCardType,
		ShopName,
		Curr_Loc,
		CardAmt,
		CardGenDate,
		isFixedDeno,
		RefernceNo
	}

	private enum EnumGridMapCards
	{
		SrNo,
		BatchNo,
		Cardid,
		GiftCardNO,
		GiftCardType,
		ShopName,
		Curr_Loc,
		CardAmt,
		CardGenDate,
		isFixedDeno,
		RefernceNo,
		Alternate_card_No,
		IsActive
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMemberCardsPrinting")]
	private TabControl _TabMemberCardsPrinting;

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

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtpTDate")]
	private DateTimePicker _dtpTDate;

	[AccessedThroughProperty("dtpFDate")]
	private DateTimePicker _dtpFDate;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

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

	[AccessedThroughProperty("cboDisLoc")]
	private ComboBox _cboDisLoc;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtSBatchNo")]
	private TextBox _txtSBatchNo;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnDispatch")]
	private Button _btnDispatch;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtAlTo")]
	private TextBox _txtAlTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtAlFrom")]
	private TextBox _txtAlFrom;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpAlTo")]
	private DateTimePicker _dtpAlTo;

	[AccessedThroughProperty("dtpAlFrom")]
	private DateTimePicker _dtpAlFrom;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("cboAlCardType")]
	private ComboBox _cboAlCardType;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("cboAlDen")]
	private ComboBox _cboAlDen;

	[AccessedThroughProperty("rdoAlOpen")]
	private RadioButton _rdoAlOpen;

	[AccessedThroughProperty("rdoAlfixedDeno")]
	private RadioButton _rdoAlfixedDeno;

	[AccessedThroughProperty("btnAlSearch")]
	private Button _btnAlSearch;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("txtAlRefNo")]
	private TextBox _txtAlRefNo;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtAlBatchNo")]
	private TextBox _txtAlBatchNo;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("grdMapAlternateCards")]
	private GridEX _grdMapAlternateCards;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("rdoMapped")]
	private RadioButton _rdoMapped;

	[AccessedThroughProperty("rdoUnmapped")]
	private RadioButton _rdoUnmapped;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("chkDeno")]
	private CheckBox _chkDeno;

	[AccessedThroughProperty("chkDenoS")]
	private CheckBox _chkDenoS;

	[AccessedThroughProperty("chkCardGenDate")]
	private CheckBox _chkCardGenDate;

	[AccessedThroughProperty("chkSCardGenDate")]
	private CheckBox _chkSCardGenDate;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("chkdeactivateDeno")]
	private CheckBox _chkdeactivateDeno;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("txtDeactivateTo")]
	private TextBox _txtDeactivateTo;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtDeactivateFrom")]
	private TextBox _txtDeactivateFrom;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("chkDeactivateCardGenDate")]
	private CheckBox _chkDeactivateCardGenDate;

	[AccessedThroughProperty("dtpDeactivateToDate")]
	private DateTimePicker _dtpDeactivateToDate;

	[AccessedThroughProperty("dtpDeactivateFromdate")]
	private DateTimePicker _dtpDeactivateFromdate;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("cmbDeactivateDeno")]
	private ComboBox _cmbDeactivateDeno;

	[AccessedThroughProperty("rdoDeactivateOpen")]
	private RadioButton _rdoDeactivateOpen;

	[AccessedThroughProperty("rdoDeactivateDno")]
	private RadioButton _rdoDeactivateDno;

	[AccessedThroughProperty("btnDeactivateSearch")]
	private Button _btnDeactivateSearch;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("cmbDeactivateCardType")]
	private ComboBox _cmbDeactivateCardType;

	[AccessedThroughProperty("txtDeactivateRefNO")]
	private TextBox _txtDeactivateRefNO;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("txtDeactivateBatchNo")]
	private TextBox _txtDeactivateBatchNo;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("btnDeactivate")]
	private Button _btnDeactivate;

	[AccessedThroughProperty("chkSelectAll")]
	private CheckBox _chkSelectAll;

	[AccessedThroughProperty("btnLoadCard")]
	private Button _btnLoadCard;

	[AccessedThroughProperty("btnHelpCard")]
	private Button _btnHelpCard;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnGiftCardGeneration")]
	private ToolStripMenuItem _btnGiftCardGeneration;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("cmbCardStatus")]
	private ComboBox _cmbCardStatus;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private GiftCard mobjModelCard;

	private NameValueCollection mobjControlList;

	private List<GiftCardGeneration> mobjModel;

	private int intPKID;

	private string InvalidCard;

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
			ColumnActionEventHandler value2 = grdSearch_ColumnButtonClick;
			if (_grdSearch != null)
			{
				_grdSearch.ColumnButtonClick -= value2;
			}
			_grdSearch = value;
			if (_grdSearch != null)
			{
				_grdSearch.ColumnButtonClick += value2;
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
			EventHandler value2 = rdoSOpen_CheckedChanged;
			if (_rdoSOpen != null)
			{
				_rdoSOpen.CheckedChanged -= value2;
			}
			_rdoSOpen = value;
			if (_rdoSOpen != null)
			{
				_rdoSOpen.CheckedChanged += value2;
			}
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
			EventHandler value2 = rdoSOpen_CheckedChanged;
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

	internal virtual ComboBox cboDisLoc
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboDisLoc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboDisLoc_SelectedIndexChanged;
			if (_cboDisLoc != null)
			{
				_cboDisLoc.SelectedIndexChanged -= value2;
			}
			_cboDisLoc = value;
			if (_cboDisLoc != null)
			{
				_cboDisLoc.SelectedIndexChanged += value2;
			}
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
			EventHandler value2 = btnUpdate_Click;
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

	internal virtual Button btnDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDispatch_Click;
			if (_btnDispatch != null)
			{
				_btnDispatch.Click -= value2;
			}
			_btnDispatch = value;
			if (_btnDispatch != null)
			{
				_btnDispatch.Click += value2;
			}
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

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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

	internal virtual TextBox txtAlTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtAlTo != null)
			{
				_txtAlTo.MouseHover -= value2;
				_txtAlTo.KeyPress -= value3;
			}
			_txtAlTo = value;
			if (_txtAlTo != null)
			{
				_txtAlTo.MouseHover += value2;
				_txtAlTo.KeyPress += value3;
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

	internal virtual TextBox txtAlFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtAlFrom != null)
			{
				_txtAlFrom.MouseHover -= value2;
				_txtAlFrom.KeyPress -= value3;
			}
			_txtAlFrom = value;
			if (_txtAlFrom != null)
			{
				_txtAlFrom.MouseHover += value2;
				_txtAlFrom.KeyPress += value3;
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

	internal virtual DateTimePicker dtpAlTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAlTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAlTo = value;
		}
	}

	internal virtual DateTimePicker dtpAlFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAlFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAlFrom = value;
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

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual ComboBox cboAlCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboAlCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboAlCardType = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual ComboBox cboAlDen
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboAlDen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboAlDen = value;
		}
	}

	internal virtual RadioButton rdoAlOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAlOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoAlOpen_CheckedChanged;
			if (_rdoAlOpen != null)
			{
				_rdoAlOpen.CheckedChanged -= value2;
			}
			_rdoAlOpen = value;
			if (_rdoAlOpen != null)
			{
				_rdoAlOpen.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoAlfixedDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAlfixedDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoAlOpen_CheckedChanged;
			if (_rdoAlfixedDeno != null)
			{
				_rdoAlfixedDeno.CheckedChanged -= value2;
			}
			_rdoAlfixedDeno = value;
			if (_rdoAlfixedDeno != null)
			{
				_rdoAlfixedDeno.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnAlSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAlSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAlSearch_Click;
			if (_btnAlSearch != null)
			{
				_btnAlSearch.Click -= value2;
			}
			_btnAlSearch = value;
			if (_btnAlSearch != null)
			{
				_btnAlSearch.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual TextBox txtAlRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAlRefNo = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual TextBox txtAlBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSBatchNo_KeyPress;
			if (_txtAlBatchNo != null)
			{
				_txtAlBatchNo.KeyPress -= value2;
			}
			_txtAlBatchNo = value;
			if (_txtAlBatchNo != null)
			{
				_txtAlBatchNo.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual GridEX grdMapAlternateCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMapAlternateCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdMapAlternateCards = value;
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

	internal virtual RadioButton rdoMapped
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoMapped;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoMapped = value;
		}
	}

	internal virtual RadioButton rdoUnmapped
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoUnmapped;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoUnmapped = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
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

	internal virtual CheckBox chkDenoS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDenoS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDenoS_CheckedChanged;
			if (_chkDenoS != null)
			{
				_chkDenoS.CheckedChanged -= value2;
			}
			_chkDenoS = value;
			if (_chkDenoS != null)
			{
				_chkDenoS.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkCardGenDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCardGenDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCardGenDate_CheckedChanged;
			if (_chkCardGenDate != null)
			{
				_chkCardGenDate.CheckedChanged -= value2;
			}
			_chkCardGenDate = value;
			if (_chkCardGenDate != null)
			{
				_chkCardGenDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSCardGenDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSCardGenDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSCardGenDate_CheckedChanged;
			if (_chkSCardGenDate != null)
			{
				_chkSCardGenDate.CheckedChanged -= value2;
			}
			_chkSCardGenDate = value;
			if (_chkSCardGenDate != null)
			{
				_chkSCardGenDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual CheckBox chkdeactivateDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkdeactivateDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkdeactivateDeno_CheckedChanged;
			if (_chkdeactivateDeno != null)
			{
				_chkdeactivateDeno.CheckedChanged -= value2;
			}
			_chkdeactivateDeno = value;
			if (_chkdeactivateDeno != null)
			{
				_chkdeactivateDeno.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual TextBox txtDeactivateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeactivateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtDeactivateTo != null)
			{
				_txtDeactivateTo.MouseHover -= value2;
				_txtDeactivateTo.KeyPress -= value3;
			}
			_txtDeactivateTo = value;
			if (_txtDeactivateTo != null)
			{
				_txtDeactivateTo.MouseHover += value2;
				_txtDeactivateTo.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual TextBox txtDeactivateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeactivateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCardSerialFrom_MouseHover;
			KeyPressEventHandler value3 = txtSBatchNo_KeyPress;
			if (_txtDeactivateFrom != null)
			{
				_txtDeactivateFrom.MouseHover -= value2;
				_txtDeactivateFrom.KeyPress -= value3;
			}
			_txtDeactivateFrom = value;
			if (_txtDeactivateFrom != null)
			{
				_txtDeactivateFrom.MouseHover += value2;
				_txtDeactivateFrom.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
		}
	}

	internal virtual CheckBox chkDeactivateCardGenDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDeactivateCardGenDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox2_CheckedChanged;
			if (_chkDeactivateCardGenDate != null)
			{
				_chkDeactivateCardGenDate.CheckedChanged -= value2;
			}
			_chkDeactivateCardGenDate = value;
			if (_chkDeactivateCardGenDate != null)
			{
				_chkDeactivateCardGenDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDeactivateToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeactivateToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeactivateToDate = value;
		}
	}

	internal virtual DateTimePicker dtpDeactivateFromdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeactivateFromdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeactivateFromdate = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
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

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual ComboBox cmbDeactivateDeno
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeactivateDeno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDeactivateDeno = value;
		}
	}

	internal virtual RadioButton rdoDeactivateOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDeactivateOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDeactivateOpen = value;
		}
	}

	internal virtual RadioButton rdoDeactivateDno
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDeactivateDno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDeactivateDno = value;
		}
	}

	internal virtual Button btnDeactivateSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeactivateSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeactivateSearch_Click;
			if (_btnDeactivateSearch != null)
			{
				_btnDeactivateSearch.Click -= value2;
			}
			_btnDeactivateSearch = value;
			if (_btnDeactivateSearch != null)
			{
				_btnDeactivateSearch.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
		}
	}

	internal virtual ComboBox cmbDeactivateCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeactivateCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDeactivateCardType = value;
		}
	}

	internal virtual TextBox txtDeactivateRefNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeactivateRefNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDeactivateRefNO = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual TextBox txtDeactivateBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDeactivateBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDeactivateBatchNo = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual Button btnDeactivate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeactivate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeactivate_Click;
			if (_btnDeactivate != null)
			{
				_btnDeactivate.Click -= value2;
			}
			_btnDeactivate = value;
			if (_btnDeactivate != null)
			{
				_btnDeactivate.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAll_CheckedChanged;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged -= value2;
			}
			_chkSelectAll = value;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnLoadCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadCard_Click;
			if (_btnLoadCard != null)
			{
				_btnLoadCard.Click -= value2;
			}
			_btnLoadCard = value;
			if (_btnLoadCard != null)
			{
				_btnLoadCard.Click += value2;
			}
		}
	}

	internal virtual Button btnHelpCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpCard_Click;
			if (_btnHelpCard != null)
			{
				_btnHelpCard.Click -= value2;
			}
			_btnHelpCard = value;
			if (_btnHelpCard != null)
			{
				_btnHelpCard.Click += value2;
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

	internal virtual ToolStripMenuItem btnGiftCardGeneration
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGiftCardGeneration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGiftCardGeneration_Click;
			if (_btnGiftCardGeneration != null)
			{
				_btnGiftCardGeneration.Click -= value2;
			}
			_btnGiftCardGeneration = value;
			if (_btnGiftCardGeneration != null)
			{
				_btnGiftCardGeneration.Click += value2;
			}
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual ComboBox cmbCardStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCardStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCardStatus = value;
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

	[DebuggerNonUserCode]
	public frmGiftCardDistribution()
	{
		base.KeyDown += frmGiftCardDistribution_KeyDown;
		base.Load += frmGiftCardDistribution_Load;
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
		this.components = new System.ComponentModel.Container();
		this.TabMemberCardsPrinting = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnDispatch = new System.Windows.Forms.Button();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.grdSearch = new Janus.Windows.GridEX.GridEX();
		this.group = new System.Windows.Forms.GroupBox();
		this.chkDeno = new System.Windows.Forms.CheckBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.txtCardSerialTo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtCardSerialFrom = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.chkCardGenDate = new System.Windows.Forms.CheckBox();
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
		this.cboDisLoc = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtSBatchNo = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.grdMapAlternateCards = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnHelpCard = new System.Windows.Forms.Button();
		this.chkDenoS = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.rdoMapped = new System.Windows.Forms.RadioButton();
		this.rdoUnmapped = new System.Windows.Forms.RadioButton();
		this.txtAlTo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtAlFrom = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkSCardGenDate = new System.Windows.Forms.CheckBox();
		this.dtpAlTo = new System.Windows.Forms.DateTimePicker();
		this.dtpAlFrom = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.cboAlDen = new System.Windows.Forms.ComboBox();
		this.rdoAlOpen = new System.Windows.Forms.RadioButton();
		this.rdoAlfixedDeno = new System.Windows.Forms.RadioButton();
		this.btnLoadCard = new System.Windows.Forms.Button();
		this.btnAlSearch = new System.Windows.Forms.Button();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.cboAlCardType = new System.Windows.Forms.ComboBox();
		this.txtAlRefNo = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtAlBatchNo = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.chkSelectAll = new System.Windows.Forms.CheckBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.chkdeactivateDeno = new System.Windows.Forms.CheckBox();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.cmbCardStatus = new System.Windows.Forms.ComboBox();
		this.txtDeactivateTo = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtDeactivateFrom = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.chkDeactivateCardGenDate = new System.Windows.Forms.CheckBox();
		this.dtpDeactivateToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpDeactivateFromdate = new System.Windows.Forms.DateTimePicker();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.cmbDeactivateDeno = new System.Windows.Forms.ComboBox();
		this.rdoDeactivateOpen = new System.Windows.Forms.RadioButton();
		this.rdoDeactivateDno = new System.Windows.Forms.RadioButton();
		this.btnDeactivateSearch = new System.Windows.Forms.Button();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.cmbDeactivateCardType = new System.Windows.Forms.ComboBox();
		this.txtDeactivateRefNO = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.txtDeactivateBatchNo = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnGiftCardGeneration = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDeactivate = new System.Windows.Forms.Button();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.TabMemberCardsPrinting.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
		this.group.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMapAlternateCards).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabMemberCardsPrinting.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabMemberCardsPrinting.Controls.Add(this.TabPage1);
		this.TabMemberCardsPrinting.Controls.Add(this.TabPage2);
		this.TabMemberCardsPrinting.Controls.Add(this.TabPage3);
		System.Windows.Forms.TabControl tabMemberCardsPrinting = this.TabMemberCardsPrinting;
		System.Drawing.Point location = new System.Drawing.Point(3, 0);
		tabMemberCardsPrinting.Location = location;
		System.Windows.Forms.TabControl tabMemberCardsPrinting2 = this.TabMemberCardsPrinting;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMemberCardsPrinting2.Margin = margin;
		this.TabMemberCardsPrinting.Name = "TabMemberCardsPrinting";
		System.Windows.Forms.TabControl tabMemberCardsPrinting3 = this.TabMemberCardsPrinting;
		location = new System.Drawing.Point(0, 0);
		tabMemberCardsPrinting3.Padding = location;
		this.TabMemberCardsPrinting.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberCardsPrinting4 = this.TabMemberCardsPrinting;
		System.Drawing.Size size = new System.Drawing.Size(1021, 555);
		tabMemberCardsPrinting4.Size = size;
		this.TabMemberCardsPrinting.TabIndex = 3;
		this.TabPage1.Controls.Add(this.GroupBox1);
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
		this.TabPage1.Text = "Gift Card Distribution";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 136);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 59);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox3.Controls.Add(this.btnDispatch);
		this.GroupBox3.Controls.Add(this.cboShop);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(7, 12);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(351, 41);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnDispatch;
		location = new System.Drawing.Point(255, 8);
		button.Location = location;
		this.btnDispatch.Name = "btnDispatch";
		System.Windows.Forms.Button button2 = this.btnDispatch;
		size = new System.Drawing.Size(89, 24);
		button2.Size = size;
		this.btnDispatch.TabIndex = 12;
		this.btnDispatch.Text = "Dispatch";
		this.btnDispatch.UseVisualStyleBackColor = true;
		this.cboShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboShop;
		location = new System.Drawing.Point(102, 10);
		comboBox.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cboShop;
		size = new System.Drawing.Size(136, 21);
		comboBox2.Size = size;
		this.cboShop.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(5, 14);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(66, 13);
		label2.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Shop Name:";
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.grdSearch);
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox8;
		location = new System.Drawing.Point(4, 198);
		groupBox5.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox8;
		size = new System.Drawing.Size(1006, 330);
		groupBox6.Size = size;
		this.GroupBox8.TabIndex = 2;
		this.GroupBox8.TabStop = false;
		this.grdSearch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSearch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearch.GroupByBoxVisible = false;
		this.grdSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdSearch;
		location = new System.Drawing.Point(4, 40);
		gridEX.Location = location;
		this.grdSearch.Name = "grdSearch";
		this.grdSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdSearch;
		size = new System.Drawing.Size(999, 284);
		gridEX2.Size = size;
		this.grdSearch.TabIndex = 0;
		this.grdSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.group.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.group.Controls.Add(this.chkDeno);
		this.group.Controls.Add(this.GroupBox10);
		this.group.Controls.Add(this.GroupBox9);
		this.group.Controls.Add(this.GroupBox7);
		this.group.Controls.Add(this.btnSearch);
		this.group.Controls.Add(this.GroupBox6);
		this.group.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.group;
		location = new System.Drawing.Point(3, 0);
		groupBox7.Location = location;
		this.group.Name = "group";
		System.Windows.Forms.GroupBox groupBox8 = this.group;
		size = new System.Drawing.Size(1006, 141);
		groupBox8.Size = size;
		this.group.TabIndex = 1;
		this.group.TabStop = false;
		this.chkDeno.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDeno;
		location = new System.Drawing.Point(456, 19);
		checkBox.Location = location;
		this.chkDeno.Name = "chkDeno";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDeno;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkDeno.TabIndex = 16;
		this.chkDeno.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.cboCardType);
		this.GroupBox10.Controls.Add(this.txtCardSerialTo);
		this.GroupBox10.Controls.Add(this.Label1);
		this.GroupBox10.Controls.Add(this.Label9);
		this.GroupBox10.Controls.Add(this.txtCardSerialFrom);
		this.GroupBox10.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox10;
		location = new System.Drawing.Point(684, 23);
		groupBox9.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox10;
		size = new System.Drawing.Size(212, 107);
		groupBox10.Size = size;
		this.GroupBox10.TabIndex = 13;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Gift Card No.";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboCardType;
		location = new System.Drawing.Point(67, 75);
		comboBox3.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox4 = this.cboCardType;
		size = new System.Drawing.Size(140, 21);
		comboBox4.Size = size;
		this.cboCardType.TabIndex = 7;
		System.Windows.Forms.TextBox textBox = this.txtCardSerialTo;
		location = new System.Drawing.Point(68, 46);
		textBox.Location = location;
		this.txtCardSerialTo.MaxLength = 5;
		this.txtCardSerialTo.Name = "txtCardSerialTo";
		System.Windows.Forms.TextBox textBox2 = this.txtCardSerialTo;
		size = new System.Drawing.Size(141, 20);
		textBox2.Size = size;
		this.txtCardSerialTo.TabIndex = 5;
		this.txtCardSerialTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(8, 79);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(56, 13);
		label4.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "Card Type";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(9, 48);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label9.TabIndex = 4;
		this.Label9.Text = "To";
		System.Windows.Forms.TextBox textBox3 = this.txtCardSerialFrom;
		location = new System.Drawing.Point(67, 19);
		textBox3.Location = location;
		this.txtCardSerialFrom.MaxLength = 5;
		this.txtCardSerialFrom.Name = "txtCardSerialFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtCardSerialFrom;
		size = new System.Drawing.Size(141, 20);
		textBox4.Size = size;
		this.txtCardSerialFrom.TabIndex = 3;
		this.txtCardSerialFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(8, 21);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(30, 13);
		label8.Size = size;
		this.Label7.TabIndex = 2;
		this.Label7.Text = "From";
		this.GroupBox9.Controls.Add(this.chkCardGenDate);
		this.GroupBox9.Controls.Add(this.dtpTDate);
		this.GroupBox9.Controls.Add(this.dtpFDate);
		this.GroupBox9.Controls.Add(this.Label12);
		this.GroupBox9.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox9;
		location = new System.Drawing.Point(257, 23);
		groupBox11.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox9;
		size = new System.Drawing.Size(187, 106);
		groupBox12.Size = size;
		this.GroupBox9.TabIndex = 12;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "     Card Generation Date";
		this.chkCardGenDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCardGenDate;
		location = new System.Drawing.Point(2, 0);
		checkBox3.Location = location;
		this.chkCardGenDate.Name = "chkCardGenDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCardGenDate;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkCardGenDate.TabIndex = 17;
		this.chkCardGenDate.UseVisualStyleBackColor = true;
		this.dtpTDate.Enabled = false;
		this.dtpTDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTDate;
		location = new System.Drawing.Point(72, 48);
		dateTimePicker.Location = location;
		this.dtpTDate.Name = "dtpTDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpTDate.TabIndex = 5;
		this.dtpFDate.Enabled = false;
		this.dtpFDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFDate;
		location = new System.Drawing.Point(72, 22);
		dateTimePicker3.Location = location;
		this.dtpFDate.Name = "dtpFDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtpFDate.TabIndex = 4;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label12;
		location = new System.Drawing.Point(6, 52);
		label9.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label10 = this.Label12;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.Label12.TabIndex = 3;
		this.Label12.Text = "To";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label11;
		location = new System.Drawing.Point(6, 24);
		label11.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label12 = this.Label11;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label11.TabIndex = 1;
		this.Label11.Text = "From";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox7.Controls.Add(this.cboSDen);
		this.GroupBox7.Controls.Add(this.rdoSOpen);
		this.GroupBox7.Controls.Add(this.rdoSden);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(449, 23);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(228, 106);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 10;
		this.GroupBox7.TabStop = false;
		this.cboSDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSDen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSDen;
		location = new System.Drawing.Point(103, 20);
		comboBox5.Location = location;
		this.cboSDen.Name = "cboSDen";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSDen;
		size = new System.Drawing.Size(118, 21);
		comboBox6.Size = size;
		this.cboSDen.TabIndex = 2;
		this.rdoSOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoSOpen;
		location = new System.Drawing.Point(7, 47);
		radioButton.Location = location;
		this.rdoSOpen.Name = "rdoSOpen";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoSOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton2.Size = size;
		this.rdoSOpen.TabIndex = 1;
		this.rdoSOpen.TabStop = true;
		this.rdoSOpen.Text = "Open";
		this.rdoSOpen.UseVisualStyleBackColor = true;
		this.rdoSden.AutoSize = true;
		this.rdoSden.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoSden;
		location = new System.Drawing.Point(7, 20);
		radioButton3.Location = location;
		this.rdoSden.Name = "rdoSden";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoSden;
		size = new System.Drawing.Size(95, 17);
		radioButton4.Size = size;
		this.rdoSden.TabIndex = 0;
		this.rdoSden.TabStop = true;
		this.rdoSden.Text = "Denominations";
		this.rdoSden.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSearch;
		location = new System.Drawing.Point(902, 98);
		button3.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button4 = this.btnSearch;
		size = new System.Drawing.Size(89, 32);
		button4.Size = size;
		this.btnSearch.TabIndex = 11;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox6.Controls.Add(this.txtSRefNo);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.cboDisLoc);
		this.GroupBox6.Controls.Add(this.Label8);
		this.GroupBox6.Controls.Add(this.txtSBatchNo);
		this.GroupBox6.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox6;
		location = new System.Drawing.Point(7, 23);
		groupBox15.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox6;
		size = new System.Drawing.Size(246, 106);
		groupBox16.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.TextBox textBox5 = this.txtSRefNo;
		location = new System.Drawing.Point(102, 69);
		textBox5.Location = location;
		this.txtSRefNo.MaxLength = 300;
		this.txtSRefNo.Multiline = true;
		this.txtSRefNo.Name = "txtSRefNo";
		System.Windows.Forms.TextBox textBox6 = this.txtSRefNo;
		size = new System.Drawing.Size(139, 27);
		textBox6.Size = size;
		this.txtSRefNo.TabIndex = 9;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(4, 71);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(77, 13);
		label14.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Reference No.";
		this.cboDisLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDisLoc.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboDisLoc;
		location = new System.Drawing.Point(102, 13);
		comboBox7.Location = location;
		this.cboDisLoc.Name = "cboDisLoc";
		System.Windows.Forms.ComboBox comboBox8 = this.cboDisLoc;
		size = new System.Drawing.Size(139, 21);
		comboBox8.Size = size;
		this.cboDisLoc.TabIndex = 5;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(3, 17);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(93, 13);
		label16.Size = size;
		this.Label8.TabIndex = 4;
		this.Label8.Text = "Dispatch Location";
		System.Windows.Forms.TextBox textBox7 = this.txtSBatchNo;
		location = new System.Drawing.Point(102, 43);
		textBox7.Location = location;
		this.txtSBatchNo.MaxLength = 5;
		this.txtSBatchNo.Name = "txtSBatchNo";
		System.Windows.Forms.TextBox textBox8 = this.txtSBatchNo;
		size = new System.Drawing.Size(139, 20);
		textBox8.Size = size;
		this.txtSBatchNo.TabIndex = 1;
		this.txtSBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(4, 45);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(55, 13);
		label18.Size = size;
		this.Label10.TabIndex = 0;
		this.Label10.Text = "Batch No.";
		this.TabPage2.Controls.Add(this.GroupBox13);
		this.TabPage2.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage3 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage3.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage4.Padding = margin;
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1013, 529);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 2;
		this.TabPage2.Text = "Map Alternate Card No.";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox13.Controls.Add(this.grdMapAlternateCards);
		this.GroupBox13.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox13;
		location = new System.Drawing.Point(3, 152);
		groupBox17.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox13;
		size = new System.Drawing.Size(1006, 372);
		groupBox18.Size = size;
		this.GroupBox13.TabIndex = 3;
		this.GroupBox13.TabStop = false;
		this.grdMapAlternateCards.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdMapAlternateCards.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMapAlternateCards.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMapAlternateCards.GroupByBoxVisible = false;
		this.grdMapAlternateCards.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdMapAlternateCards;
		location = new System.Drawing.Point(4, 43);
		gridEX3.Location = location;
		this.grdMapAlternateCards.Name = "grdMapAlternateCards";
		this.grdMapAlternateCards.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdMapAlternateCards;
		size = new System.Drawing.Size(999, 323);
		gridEX4.Size = size;
		this.grdMapAlternateCards.TabIndex = 0;
		this.grdMapAlternateCards.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMapAlternateCards.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.btnHelpCard);
		this.GroupBox2.Controls.Add(this.chkDenoS);
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.GroupBox5);
		this.GroupBox2.Controls.Add(this.GroupBox11);
		this.GroupBox2.Controls.Add(this.btnLoadCard);
		this.GroupBox2.Controls.Add(this.btnAlSearch);
		this.GroupBox2.Controls.Add(this.GroupBox12);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox2;
		location = new System.Drawing.Point(1, 6);
		groupBox19.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 141);
		groupBox20.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.btnHelpCard.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button5 = this.btnHelpCard;
		location = new System.Drawing.Point(651, 98);
		button5.Location = location;
		this.btnHelpCard.Name = "btnHelpCard";
		System.Windows.Forms.Button button6 = this.btnHelpCard;
		size = new System.Drawing.Size(27, 23);
		button6.Size = size;
		this.btnHelpCard.TabIndex = 51;
		this.btnHelpCard.UseVisualStyleBackColor = true;
		this.chkDenoS.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkDenoS;
		location = new System.Drawing.Point(455, 14);
		checkBox5.Location = location;
		this.chkDenoS.Name = "chkDenoS";
		System.Windows.Forms.CheckBox checkBox6 = this.chkDenoS;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkDenoS.TabIndex = 17;
		this.chkDenoS.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.GroupBox14);
		this.GroupBox4.Controls.Add(this.txtAlTo);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.txtAlFrom);
		this.GroupBox4.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox4;
		location = new System.Drawing.Point(684, 17);
		groupBox21.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox4;
		size = new System.Drawing.Size(238, 118);
		groupBox22.Size = size;
		this.GroupBox4.TabIndex = 13;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Card Serial No.";
		this.GroupBox14.Controls.Add(this.rdoMapped);
		this.GroupBox14.Controls.Add(this.rdoUnmapped);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox14;
		location = new System.Drawing.Point(6, 70);
		groupBox23.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox14;
		size = new System.Drawing.Size(227, 37);
		groupBox24.Size = size;
		this.GroupBox14.TabIndex = 14;
		this.GroupBox14.TabStop = false;
		this.rdoMapped.AutoSize = true;
		this.rdoMapped.Enabled = false;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoMapped;
		location = new System.Drawing.Point(124, 12);
		radioButton5.Location = location;
		this.rdoMapped.Name = "rdoMapped";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoMapped;
		size = new System.Drawing.Size(94, 17);
		radioButton6.Size = size;
		this.rdoMapped.TabIndex = 4;
		this.rdoMapped.Text = "Mapped Cards";
		this.rdoMapped.UseVisualStyleBackColor = true;
		this.rdoUnmapped.AutoSize = true;
		this.rdoUnmapped.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoUnmapped;
		location = new System.Drawing.Point(4, 13);
		radioButton7.Location = location;
		this.rdoUnmapped.Name = "rdoUnmapped";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoUnmapped;
		size = new System.Drawing.Size(107, 17);
		radioButton8.Size = size;
		this.rdoUnmapped.TabIndex = 3;
		this.rdoUnmapped.TabStop = true;
		this.rdoUnmapped.Text = "Unmapped Cards";
		this.rdoUnmapped.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtAlTo;
		location = new System.Drawing.Point(68, 46);
		textBox9.Location = location;
		this.txtAlTo.MaxLength = 5;
		this.txtAlTo.Name = "txtAlTo";
		System.Windows.Forms.TextBox textBox10 = this.txtAlTo;
		size = new System.Drawing.Size(141, 20);
		textBox10.Size = size;
		this.txtAlTo.TabIndex = 5;
		this.txtAlTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(9, 48);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(20, 13);
		label20.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "To";
		System.Windows.Forms.TextBox textBox11 = this.txtAlFrom;
		location = new System.Drawing.Point(67, 19);
		textBox11.Location = location;
		this.txtAlFrom.MaxLength = 5;
		this.txtAlFrom.Name = "txtAlFrom";
		System.Windows.Forms.TextBox textBox12 = this.txtAlFrom;
		size = new System.Drawing.Size(141, 20);
		textBox12.Size = size;
		this.txtAlFrom.TabIndex = 3;
		this.txtAlFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(8, 21);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label22.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "From";
		this.GroupBox5.Controls.Add(this.chkSCardGenDate);
		this.GroupBox5.Controls.Add(this.dtpAlTo);
		this.GroupBox5.Controls.Add(this.dtpAlFrom);
		this.GroupBox5.Controls.Add(this.Label5);
		this.GroupBox5.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox5;
		location = new System.Drawing.Point(257, 16);
		groupBox25.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox5;
		size = new System.Drawing.Size(187, 106);
		groupBox26.Size = size;
		this.GroupBox5.TabIndex = 12;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "     Card Generation Date";
		this.chkSCardGenDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSCardGenDate;
		location = new System.Drawing.Point(3, 0);
		checkBox7.Location = location;
		this.chkSCardGenDate.Name = "chkSCardGenDate";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSCardGenDate;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkSCardGenDate.TabIndex = 18;
		this.chkSCardGenDate.UseVisualStyleBackColor = true;
		this.dtpAlTo.Enabled = false;
		this.dtpAlTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpAlTo;
		location = new System.Drawing.Point(70, 48);
		dateTimePicker5.Location = location;
		this.dtpAlTo.Name = "dtpAlTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpAlTo;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker6.Size = size;
		this.dtpAlTo.TabIndex = 5;
		this.dtpAlFrom.Enabled = false;
		this.dtpAlFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpAlFrom;
		location = new System.Drawing.Point(70, 22);
		dateTimePicker7.Location = location;
		this.dtpAlFrom.Name = "dtpAlFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpAlFrom;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker8.Size = size;
		this.dtpAlFrom.TabIndex = 4;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label5;
		location = new System.Drawing.Point(6, 52);
		label23.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label24 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label24.Size = size;
		this.Label5.TabIndex = 3;
		this.Label5.Text = "To";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(6, 24);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(30, 13);
		label26.Size = size;
		this.Label13.TabIndex = 1;
		this.Label13.Text = "From";
		this.GroupBox11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox11.Controls.Add(this.cboAlDen);
		this.GroupBox11.Controls.Add(this.rdoAlOpen);
		this.GroupBox11.Controls.Add(this.rdoAlfixedDeno);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox11;
		location = new System.Drawing.Point(449, 18);
		groupBox27.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox11;
		size = new System.Drawing.Size(228, 66);
		groupBox28.Size = size;
		this.GroupBox11.TabIndex = 10;
		this.GroupBox11.TabStop = false;
		this.cboAlDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboAlDen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboAlDen;
		location = new System.Drawing.Point(103, 22);
		comboBox9.Location = location;
		this.cboAlDen.Name = "cboAlDen";
		System.Windows.Forms.ComboBox comboBox10 = this.cboAlDen;
		size = new System.Drawing.Size(118, 21);
		comboBox10.Size = size;
		this.cboAlDen.TabIndex = 2;
		this.rdoAlOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoAlOpen;
		location = new System.Drawing.Point(7, 49);
		radioButton9.Location = location;
		this.rdoAlOpen.Name = "rdoAlOpen";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoAlOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.rdoAlOpen.TabIndex = 1;
		this.rdoAlOpen.Text = "Open";
		this.rdoAlOpen.UseVisualStyleBackColor = true;
		this.rdoAlfixedDeno.AutoSize = true;
		this.rdoAlfixedDeno.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoAlfixedDeno;
		location = new System.Drawing.Point(7, 22);
		radioButton11.Location = location;
		this.rdoAlfixedDeno.Name = "rdoAlfixedDeno";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoAlfixedDeno;
		size = new System.Drawing.Size(95, 17);
		radioButton12.Size = size;
		this.rdoAlfixedDeno.TabIndex = 0;
		this.rdoAlfixedDeno.TabStop = true;
		this.rdoAlfixedDeno.Text = "Denominations";
		this.rdoAlfixedDeno.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLoadCard;
		location = new System.Drawing.Point(552, 98);
		button7.Location = location;
		this.btnLoadCard.Name = "btnLoadCard";
		System.Windows.Forms.Button button8 = this.btnLoadCard;
		size = new System.Drawing.Size(92, 23);
		button8.Size = size;
		this.btnLoadCard.TabIndex = 50;
		this.btnLoadCard.Text = "Load File...";
		this.btnLoadCard.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnAlSearch;
		location = new System.Drawing.Point(928, 91);
		button9.Location = location;
		this.btnAlSearch.Name = "btnAlSearch";
		System.Windows.Forms.Button button10 = this.btnAlSearch;
		size = new System.Drawing.Size(70, 32);
		button10.Size = size;
		this.btnAlSearch.TabIndex = 11;
		this.btnAlSearch.Text = "Search";
		this.btnAlSearch.UseVisualStyleBackColor = true;
		this.GroupBox12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox12.Controls.Add(this.cboAlCardType);
		this.GroupBox12.Controls.Add(this.txtAlRefNo);
		this.GroupBox12.Controls.Add(this.Label14);
		this.GroupBox12.Controls.Add(this.Label15);
		this.GroupBox12.Controls.Add(this.txtAlBatchNo);
		this.GroupBox12.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox12;
		location = new System.Drawing.Point(7, 16);
		groupBox29.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox12;
		size = new System.Drawing.Size(246, 107);
		groupBox30.Size = size;
		this.GroupBox12.TabIndex = 0;
		this.GroupBox12.TabStop = false;
		this.cboAlCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboAlCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cboAlCardType;
		location = new System.Drawing.Point(99, 73);
		comboBox11.Location = location;
		this.cboAlCardType.Name = "cboAlCardType";
		System.Windows.Forms.ComboBox comboBox12 = this.cboAlCardType;
		size = new System.Drawing.Size(137, 21);
		comboBox12.Size = size;
		this.cboAlCardType.TabIndex = 7;
		System.Windows.Forms.TextBox textBox13 = this.txtAlRefNo;
		location = new System.Drawing.Point(98, 38);
		textBox13.Location = location;
		this.txtAlRefNo.MaxLength = 300;
		this.txtAlRefNo.Multiline = true;
		this.txtAlRefNo.Name = "txtAlRefNo";
		System.Windows.Forms.TextBox textBox14 = this.txtAlRefNo;
		size = new System.Drawing.Size(139, 27);
		textBox14.Size = size;
		this.txtAlRefNo.TabIndex = 9;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label14;
		location = new System.Drawing.Point(6, 73);
		label27.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label28 = this.Label14;
		size = new System.Drawing.Size(56, 13);
		label28.Size = size;
		this.Label14.TabIndex = 6;
		this.Label14.Text = "Card Type";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label15;
		location = new System.Drawing.Point(4, 43);
		label29.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label30 = this.Label15;
		size = new System.Drawing.Size(77, 13);
		label30.Size = size;
		this.Label15.TabIndex = 8;
		this.Label15.Text = "Reference No.";
		System.Windows.Forms.TextBox textBox15 = this.txtAlBatchNo;
		location = new System.Drawing.Point(98, 12);
		textBox15.Location = location;
		this.txtAlBatchNo.MaxLength = 5;
		this.txtAlBatchNo.Name = "txtAlBatchNo";
		System.Windows.Forms.TextBox textBox16 = this.txtAlBatchNo;
		size = new System.Drawing.Size(139, 20);
		textBox16.Size = size;
		this.txtAlBatchNo.TabIndex = 1;
		this.txtAlBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label17;
		location = new System.Drawing.Point(4, 11);
		label31.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label32 = this.Label17;
		size = new System.Drawing.Size(55, 13);
		label32.Size = size;
		this.Label17.TabIndex = 0;
		this.Label17.Text = "Batch No.";
		this.TabPage3.Controls.Add(this.GroupBox17);
		this.TabPage3.Controls.Add(this.GroupBox15);
		System.Windows.Forms.TabPage tabPage6 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage6.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		margin = new System.Windows.Forms.Padding(3);
		tabPage7.Padding = margin;
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		size = new System.Drawing.Size(1013, 529);
		tabPage8.Size = size;
		this.TabPage3.TabIndex = 3;
		this.TabPage3.Text = "Activate/Deactivate Cards";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.chkSelectAll);
		this.GroupBox17.Controls.Add(this.GridEX1);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox17;
		location = new System.Drawing.Point(3, 150);
		groupBox31.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 372);
		groupBox32.Size = size;
		this.GroupBox17.TabIndex = 4;
		this.GroupBox17.TabStop = false;
		this.chkSelectAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.chkSelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkSelectAll;
		location = new System.Drawing.Point(926, 19);
		checkBox9.Location = location;
		this.chkSelectAll.Name = "chkSelectAll";
		System.Windows.Forms.CheckBox checkBox10 = this.chkSelectAll;
		size = new System.Drawing.Size(70, 17);
		checkBox10.Size = size;
		this.chkSelectAll.TabIndex = 7;
		this.chkSelectAll.Text = "Select All";
		this.chkSelectAll.UseVisualStyleBackColor = true;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX1;
		location = new System.Drawing.Point(4, 43);
		gridEX5.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX1;
		size = new System.Drawing.Size(999, 323);
		gridEX6.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox15.Controls.Add(this.chkdeactivateDeno);
		this.GroupBox15.Controls.Add(this.GroupBox16);
		this.GroupBox15.Controls.Add(this.GroupBox18);
		this.GroupBox15.Controls.Add(this.GroupBox19);
		this.GroupBox15.Controls.Add(this.btnDeactivateSearch);
		this.GroupBox15.Controls.Add(this.GroupBox20);
		this.GroupBox15.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox15;
		location = new System.Drawing.Point(1, 3);
		groupBox33.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox15;
		size = new System.Drawing.Size(1006, 141);
		groupBox34.Size = size;
		this.GroupBox15.TabIndex = 3;
		this.GroupBox15.TabStop = false;
		this.chkdeactivateDeno.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkdeactivateDeno;
		location = new System.Drawing.Point(455, 14);
		checkBox11.Location = location;
		this.chkdeactivateDeno.Name = "chkdeactivateDeno";
		System.Windows.Forms.CheckBox checkBox12 = this.chkdeactivateDeno;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkdeactivateDeno.TabIndex = 17;
		this.chkdeactivateDeno.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.Label24);
		this.GroupBox16.Controls.Add(this.cmbCardStatus);
		this.GroupBox16.Controls.Add(this.txtDeactivateTo);
		this.GroupBox16.Controls.Add(this.Label16);
		this.GroupBox16.Controls.Add(this.txtDeactivateFrom);
		this.GroupBox16.Controls.Add(this.Label18);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox16;
		location = new System.Drawing.Point(684, 17);
		groupBox35.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox16;
		size = new System.Drawing.Size(238, 106);
		groupBox36.Size = size;
		this.GroupBox16.TabIndex = 13;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "Card Serial No.";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label24;
		location = new System.Drawing.Point(7, 75);
		label33.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label34 = this.Label24;
		size = new System.Drawing.Size(62, 13);
		label34.Size = size;
		this.Label24.TabIndex = 9;
		this.Label24.Text = "Card Status";
		this.cmbCardStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCardStatus.FormattingEnabled = true;
		this.cmbCardStatus.Items.AddRange(new object[2] { "Active", "Deactive" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbCardStatus;
		location = new System.Drawing.Point(69, 72);
		comboBox13.Location = location;
		this.cmbCardStatus.Name = "cmbCardStatus";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbCardStatus;
		size = new System.Drawing.Size(140, 21);
		comboBox14.Size = size;
		this.cmbCardStatus.TabIndex = 8;
		System.Windows.Forms.TextBox textBox17 = this.txtDeactivateTo;
		location = new System.Drawing.Point(68, 46);
		textBox17.Location = location;
		this.txtDeactivateTo.MaxLength = 5;
		this.txtDeactivateTo.Name = "txtDeactivateTo";
		System.Windows.Forms.TextBox textBox18 = this.txtDeactivateTo;
		size = new System.Drawing.Size(141, 20);
		textBox18.Size = size;
		this.txtDeactivateTo.TabIndex = 5;
		this.txtDeactivateTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label16;
		location = new System.Drawing.Point(9, 48);
		label35.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label36 = this.Label16;
		size = new System.Drawing.Size(20, 13);
		label36.Size = size;
		this.Label16.TabIndex = 4;
		this.Label16.Text = "To";
		System.Windows.Forms.TextBox textBox19 = this.txtDeactivateFrom;
		location = new System.Drawing.Point(67, 19);
		textBox19.Location = location;
		this.txtDeactivateFrom.MaxLength = 5;
		this.txtDeactivateFrom.Name = "txtDeactivateFrom";
		System.Windows.Forms.TextBox textBox20 = this.txtDeactivateFrom;
		size = new System.Drawing.Size(141, 20);
		textBox20.Size = size;
		this.txtDeactivateFrom.TabIndex = 3;
		this.txtDeactivateFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label18;
		location = new System.Drawing.Point(8, 21);
		label37.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label38 = this.Label18;
		size = new System.Drawing.Size(30, 13);
		label38.Size = size;
		this.Label18.TabIndex = 2;
		this.Label18.Text = "From";
		this.GroupBox18.Controls.Add(this.chkDeactivateCardGenDate);
		this.GroupBox18.Controls.Add(this.dtpDeactivateToDate);
		this.GroupBox18.Controls.Add(this.dtpDeactivateFromdate);
		this.GroupBox18.Controls.Add(this.Label19);
		this.GroupBox18.Controls.Add(this.Label20);
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox18;
		location = new System.Drawing.Point(257, 16);
		groupBox37.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox18;
		size = new System.Drawing.Size(187, 106);
		groupBox38.Size = size;
		this.GroupBox18.TabIndex = 12;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "     Card Generation Date";
		this.chkDeactivateCardGenDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkDeactivateCardGenDate;
		location = new System.Drawing.Point(3, 0);
		checkBox13.Location = location;
		this.chkDeactivateCardGenDate.Name = "chkDeactivateCardGenDate";
		System.Windows.Forms.CheckBox checkBox14 = this.chkDeactivateCardGenDate;
		size = new System.Drawing.Size(15, 14);
		checkBox14.Size = size;
		this.chkDeactivateCardGenDate.TabIndex = 18;
		this.chkDeactivateCardGenDate.UseVisualStyleBackColor = true;
		this.dtpDeactivateToDate.Enabled = false;
		this.dtpDeactivateToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpDeactivateToDate;
		location = new System.Drawing.Point(70, 48);
		dateTimePicker9.Location = location;
		this.dtpDeactivateToDate.Name = "dtpDeactivateToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpDeactivateToDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker10.Size = size;
		this.dtpDeactivateToDate.TabIndex = 5;
		this.dtpDeactivateFromdate.Enabled = false;
		this.dtpDeactivateFromdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpDeactivateFromdate;
		location = new System.Drawing.Point(70, 22);
		dateTimePicker11.Location = location;
		this.dtpDeactivateFromdate.Name = "dtpDeactivateFromdate";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpDeactivateFromdate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker12.Size = size;
		this.dtpDeactivateFromdate.TabIndex = 4;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label19;
		location = new System.Drawing.Point(6, 52);
		label39.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label40 = this.Label19;
		size = new System.Drawing.Size(20, 13);
		label40.Size = size;
		this.Label19.TabIndex = 3;
		this.Label19.Text = "To";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label20;
		location = new System.Drawing.Point(6, 24);
		label41.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label42 = this.Label20;
		size = new System.Drawing.Size(30, 13);
		label42.Size = size;
		this.Label20.TabIndex = 1;
		this.Label20.Text = "From";
		this.GroupBox19.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox19.Controls.Add(this.cmbDeactivateDeno);
		this.GroupBox19.Controls.Add(this.rdoDeactivateOpen);
		this.GroupBox19.Controls.Add(this.rdoDeactivateDno);
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox19;
		location = new System.Drawing.Point(449, 18);
		groupBox39.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox19;
		size = new System.Drawing.Size(228, 104);
		groupBox40.Size = size;
		this.GroupBox19.TabIndex = 10;
		this.GroupBox19.TabStop = false;
		this.cmbDeactivateDeno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDeactivateDeno.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.cmbDeactivateDeno;
		location = new System.Drawing.Point(103, 22);
		comboBox15.Location = location;
		this.cmbDeactivateDeno.Name = "cmbDeactivateDeno";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbDeactivateDeno;
		size = new System.Drawing.Size(118, 21);
		comboBox16.Size = size;
		this.cmbDeactivateDeno.TabIndex = 2;
		this.rdoDeactivateOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoDeactivateOpen;
		location = new System.Drawing.Point(7, 49);
		radioButton13.Location = location;
		this.rdoDeactivateOpen.Name = "rdoDeactivateOpen";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoDeactivateOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton14.Size = size;
		this.rdoDeactivateOpen.TabIndex = 1;
		this.rdoDeactivateOpen.Text = "Open";
		this.rdoDeactivateOpen.UseVisualStyleBackColor = true;
		this.rdoDeactivateDno.AutoSize = true;
		this.rdoDeactivateDno.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoDeactivateDno;
		location = new System.Drawing.Point(7, 22);
		radioButton15.Location = location;
		this.rdoDeactivateDno.Name = "rdoDeactivateDno";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoDeactivateDno;
		size = new System.Drawing.Size(95, 17);
		radioButton16.Size = size;
		this.rdoDeactivateDno.TabIndex = 0;
		this.rdoDeactivateDno.TabStop = true;
		this.rdoDeactivateDno.Text = "Denominations";
		this.rdoDeactivateDno.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDeactivateSearch;
		location = new System.Drawing.Point(928, 91);
		button11.Location = location;
		this.btnDeactivateSearch.Name = "btnDeactivateSearch";
		System.Windows.Forms.Button button12 = this.btnDeactivateSearch;
		size = new System.Drawing.Size(70, 32);
		button12.Size = size;
		this.btnDeactivateSearch.TabIndex = 11;
		this.btnDeactivateSearch.Text = "Search";
		this.btnDeactivateSearch.UseVisualStyleBackColor = true;
		this.GroupBox20.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox20.Controls.Add(this.cmbDeactivateCardType);
		this.GroupBox20.Controls.Add(this.txtDeactivateRefNO);
		this.GroupBox20.Controls.Add(this.Label21);
		this.GroupBox20.Controls.Add(this.Label22);
		this.GroupBox20.Controls.Add(this.txtDeactivateBatchNo);
		this.GroupBox20.Controls.Add(this.Label23);
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox20;
		location = new System.Drawing.Point(7, 16);
		groupBox41.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox20;
		size = new System.Drawing.Size(246, 107);
		groupBox42.Size = size;
		this.GroupBox20.TabIndex = 0;
		this.GroupBox20.TabStop = false;
		this.cmbDeactivateCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDeactivateCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.cmbDeactivateCardType;
		location = new System.Drawing.Point(99, 73);
		comboBox17.Location = location;
		this.cmbDeactivateCardType.Name = "cmbDeactivateCardType";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbDeactivateCardType;
		size = new System.Drawing.Size(137, 21);
		comboBox18.Size = size;
		this.cmbDeactivateCardType.TabIndex = 7;
		System.Windows.Forms.TextBox textBox21 = this.txtDeactivateRefNO;
		location = new System.Drawing.Point(98, 38);
		textBox21.Location = location;
		this.txtDeactivateRefNO.MaxLength = 300;
		this.txtDeactivateRefNO.Multiline = true;
		this.txtDeactivateRefNO.Name = "txtDeactivateRefNO";
		System.Windows.Forms.TextBox textBox22 = this.txtDeactivateRefNO;
		size = new System.Drawing.Size(139, 27);
		textBox22.Size = size;
		this.txtDeactivateRefNO.TabIndex = 9;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label21;
		location = new System.Drawing.Point(6, 73);
		label43.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label44 = this.Label21;
		size = new System.Drawing.Size(56, 13);
		label44.Size = size;
		this.Label21.TabIndex = 6;
		this.Label21.Text = "Card Type";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label22;
		location = new System.Drawing.Point(4, 43);
		label45.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label46 = this.Label22;
		size = new System.Drawing.Size(77, 13);
		label46.Size = size;
		this.Label22.TabIndex = 8;
		this.Label22.Text = "Reference No.";
		System.Windows.Forms.TextBox textBox23 = this.txtDeactivateBatchNo;
		location = new System.Drawing.Point(98, 12);
		textBox23.Location = location;
		this.txtDeactivateBatchNo.MaxLength = 5;
		this.txtDeactivateBatchNo.Name = "txtDeactivateBatchNo";
		System.Windows.Forms.TextBox textBox24 = this.txtDeactivateBatchNo;
		size = new System.Drawing.Size(139, 20);
		textBox24.Size = size;
		this.txtDeactivateBatchNo.TabIndex = 1;
		this.txtDeactivateBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label23;
		location = new System.Drawing.Point(4, 11);
		label47.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label48 = this.Label23;
		size = new System.Drawing.Size(55, 13);
		label48.Size = size;
		this.Label23.TabIndex = 0;
		this.Label23.Text = "Batch No.";
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnDeactivate);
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
		location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(751, 5);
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
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnGiftCardGeneration });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnGiftCardGeneration.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGiftCardGeneration.Name = "btnGiftCardGeneration";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnGiftCardGeneration;
		size = new System.Drawing.Size(182, 22);
		toolStripMenuItem.Size = size;
		this.btnGiftCardGeneration.Text = "Gift Card Generation";
		this.btnDeactivate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button13 = this.btnDeactivate;
		location = new System.Drawing.Point(619, -1);
		button13.Location = location;
		this.btnDeactivate.Name = "btnDeactivate";
		System.Windows.Forms.Button button14 = this.btnDeactivate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDeactivate.TabIndex = 12;
		this.ToolTip1.SetToolTip(this.btnDeactivate, "Deactivate Card");
		this.btnDeactivate.UseVisualStyleBackColor = true;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(976, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button16.Size = size;
		this.btnExit.TabIndex = 6;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button25.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button27.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button28 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnUpdate.TabIndex = 0;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button29 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button29.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button31.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button32 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button33 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button33.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 2;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 12);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdMapAlternateCards;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(5, 12);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.GridEX1;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(911, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberCardsPrinting);
		this.KeyPreview = true;
		this.Name = "frmGiftCardDistribution";
		this.Text = "Gift Card Distribution";
		this.TabMemberCardsPrinting.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
		this.group.ResumeLayout(false);
		this.group.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMapAlternateCards).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox14.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox17.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox18.PerformLayout();
		this.GroupBox19.ResumeLayout(false);
		this.GroupBox19.PerformLayout();
		this.GroupBox20.ResumeLayout(false);
		this.GroupBox20.PerformLayout();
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
			grdSearch.RootTable.Columns[0].FormatString = "";
			grdSearch.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[0].Width = 50;
			grdSearch.RootTable.Columns[1].FormatString = "";
			grdSearch.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[1].Width = 60;
			grdSearch.RootTable.Columns[2].FormatString = "";
			grdSearch.RootTable.Columns[2].Visible = false;
			grdSearch.RootTable.Columns[3].Width = 150;
			grdSearch.RootTable.Columns[4].Width = 150;
			grdSearch.RootTable.Columns[5].Width = 150;
			grdSearch.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSearch.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[7].Width = 100;
			grdSearch.RootTable.Columns[8].Width = 150;
			grdSearch.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[10].Width = 300;
			grdSearch.RootTable.Columns[9].Width = 150;
			grdSearch.RootTable.Columns.Add("Delete", ColumnType.Text);
			grdSearch.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
			grdSearch.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			try
			{
				grdSearch.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSearch", grdSearch);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridSettingsForMapping(string Condition = "")
	{
		try
		{
			grdMapAlternateCards.RootTable.Columns[12].FormatString = "";
			grdMapAlternateCards.RootTable.Columns[12].Visible = false;
			grdMapAlternateCards.RootTable.Columns[0].FormatString = "";
			grdMapAlternateCards.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdMapAlternateCards.RootTable.Columns[0].Width = 40;
			grdMapAlternateCards.RootTable.Columns[1].FormatString = "";
			grdMapAlternateCards.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdMapAlternateCards.RootTable.Columns[1].Width = 70;
			grdMapAlternateCards.RootTable.Columns[2].FormatString = "";
			grdMapAlternateCards.RootTable.Columns[2].Visible = false;
			grdMapAlternateCards.RootTable.Columns[3].Width = 120;
			grdMapAlternateCards.RootTable.Columns[4].Width = 100;
			grdMapAlternateCards.RootTable.Columns[5].Width = 100;
			grdMapAlternateCards.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMapAlternateCards.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdMapAlternateCards.RootTable.Columns[7].Width = 100;
			grdMapAlternateCards.RootTable.Columns[8].Width = 100;
			grdMapAlternateCards.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdMapAlternateCards.RootTable.Columns[10].Width = 250;
			grdMapAlternateCards.RootTable.Columns[9].Width = 130;
			grdMapAlternateCards.RootTable.Columns[11].Width = 130;
			grdMapAlternateCards.RootTable.Columns[11].MaxLength = 400;
			grdMapAlternateCards.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdMapAlternateCards.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdMapAlternateCards.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdMapAlternateCards.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdMapAlternateCards.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdMapAlternateCards.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdMapAlternateCards.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdMapAlternateCards.Enabled = true;
			grdMapAlternateCards.Focus();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdMapAlternateCards", grdMapAlternateCards);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettingsForDeactivate(string Condition = "")
	{
		try
		{
			GridEX1.RootTable.Columns[12].FormatString = "";
			GridEX1.RootTable.Columns[12].Visible = false;
			GridEX1.RootTable.Columns[0].FormatString = "";
			GridEX1.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			GridEX1.RootTable.Columns[0].Width = 40;
			GridEX1.RootTable.Columns[1].FormatString = "";
			GridEX1.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			GridEX1.RootTable.Columns[1].Width = 70;
			GridEX1.RootTable.Columns[2].FormatString = "";
			GridEX1.RootTable.Columns[2].Visible = false;
			GridEX1.RootTable.Columns[3].Width = 180;
			GridEX1.RootTable.Columns[4].Width = 100;
			GridEX1.RootTable.Columns[5].Width = 130;
			GridEX1.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			GridEX1.RootTable.Columns[7].Width = 100;
			GridEX1.RootTable.Columns[8].Width = 100;
			GridEX1.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			GridEX1.RootTable.Columns[10].Width = 330;
			GridEX1.RootTable.Columns[9].Width = 130;
			GridEX1.RootTable.Columns[12].Width = 50;
			GridEX1.RootTable.Columns[11].Width = 130;
			GridEX1.RootTable.Columns[11].MaxLength = 400;
			GridEX1.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			GridEX1.RootTable.Columns[11].Visible = false;
			GridEX1.RootTable.Columns[6].Visible = false;
			GridEX1.RootTable.Columns[0].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[3].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[4].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[5].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[6].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[7].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[8].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[9].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[10].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[12].EditType = EditType.CheckBox;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "GridEX1", GridEX1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
			}
			if (mobjControlList["EditAlternateCardNo"] == null)
			{
				rdoMapped.Enabled = false;
			}
			else
			{
				rdoMapped.Enabled = true;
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
			if (cmbCardStatus.Items.Count > 0)
			{
				cmbCardStatus.SelectedIndex = 0;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataTable dataSource2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				cboShop.DisplayMember = "Shop";
				cboShop.ValueMember = "Shop ID";
				cboShop.DataSource = dataSource;
				cboDisLoc.DisplayMember = "Shop";
				cboDisLoc.ValueMember = "Shop ID";
				cboDisLoc.DataSource = dataSource2;
			}
			DataTable cardType = new GiftCardGenerationDAL().GetCardType();
			DataTable cardType2 = new GiftCardGenerationDAL().GetCardType();
			DataTable cardType3 = new GiftCardGenerationDAL().GetCardType();
			DataRow dataRow = cardType.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType.Rows.InsertAt(dataRow, 0);
			DataRow dataRow2 = cardType2.NewRow();
			dataRow2["ID"] = 0;
			dataRow2["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType2.Rows.InsertAt(dataRow2, 0);
			DataRow dataRow3 = cardType3.NewRow();
			dataRow3["ID"] = 0;
			dataRow3["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType3.Rows.InsertAt(dataRow3, 0);
			cboCardType.DisplayMember = "Name";
			cboCardType.ValueMember = "ID";
			cboCardType.DataSource = cardType2;
			cboAlCardType.DisplayMember = "Name";
			cboAlCardType.ValueMember = "ID";
			cboAlCardType.DataSource = cardType;
			cmbDeactivateCardType.DisplayMember = "Name";
			cmbDeactivateCardType.ValueMember = "ID";
			cmbDeactivateCardType.DataSource = cardType3;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Denomination");
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("Denomination");
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("Denomination");
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Denominations");
			string[] array = systemConfigurationValue.Split('|');
			string[] array2 = array;
			foreach (string value in array2)
			{
				DataRow dataRow4 = dataTable.NewRow();
				DataRow dataRow5 = dataTable2.NewRow();
				DataRow dataRow6 = dataTable3.NewRow();
				dataRow4[0] = value;
				dataRow5[0] = value;
				dataRow6[0] = value;
				dataTable.Rows.Add(dataRow4);
				dataTable2.Rows.Add(dataRow5);
				dataTable3.Rows.Add(dataRow6);
			}
			DataRow dataRow7 = dataTable.NewRow();
			dataRow7["Denomination"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow7, 0);
			DataRow dataRow8 = dataTable2.NewRow();
			dataRow8["Denomination"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow8, 0);
			DataRow dataRow9 = dataTable3.NewRow();
			dataRow9["Denomination"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable3.Rows.InsertAt(dataRow9, 0);
			cboSDen.DisplayMember = "Denomination";
			cboSDen.ValueMember = "Denomination";
			cboSDen.DataSource = dataTable;
			cboAlDen.DisplayMember = "Denomination";
			cboAlDen.ValueMember = "Denomination";
			cboAlDen.DataSource = dataTable2;
			cmbDeactivateDeno.DisplayMember = "Denomination";
			cmbDeactivateDeno.ValueMember = "Denomination";
			cmbDeactivateDeno.DataSource = dataTable3;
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

	private void frmGiftCardDistribution_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate_Click(null, null);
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

	private void frmGiftCardDistribution_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Fixed_denominations").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				rdoAlOpen.Enabled = false;
				rdoSOpen.Enabled = false;
			}
			btnDeactivate.Image = Image.FromFile(Application.StartupPath + "\\Images\\Deactivate_Cards.png");
			chkDeno_CheckedChanged(null, null);
			chkDenoS_CheckedChanged(null, null);
			chkdeactivateDeno_CheckedChanged(null, null);
			TabMemberCardsPrinting_SelectedIndexChanged(null, null);
			btnDeactivate.Text = "";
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboDisLoc.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidDispatchLoc"));
				cboDisLoc.Focus();
				return;
			}
			if (DateTime.Compare(dtpFDate.Value.Date, dtpTDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				return;
			}
			string text = default(string);
			if (chkCardGenDate.Checked)
			{
				text = " And Card_Gen_Date between '" + dtpFDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and  '" + dtpTDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tbldefcards.current_Loc = ", cboDisLoc.SelectedValue), " "));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSBatchNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and Batch_no=" + txtSBatchNo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboCardType.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tbldefcards.card_type_id=", cboCardType.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSRefNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and ref_no='" + txtSRefNo.Text.Replace("'", "") + "' ";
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
			DataTable all = new GiftCardDistrDAL().GetAll(text);
			grdSearch.DataSource = all;
			grdSearch.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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

	private void btnDispatch_Click(object sender, EventArgs e)
	{
		try
		{
			grdSearch.Update();
			grdSearch.UpdateData();
			if (grdSearch.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboDisLoc.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidDispatchLoc"));
				cboDisLoc.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboShop.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidRecevLoc"));
				cboShop.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboShop.SelectedValue, cboDisLoc.SelectedValue, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgDispatchAndReceLoc"));
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCnfrmDisCards") + cboDisLoc.Text + " to " + cboShop.Text + "?", MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes && new GiftCardDistrDAL().DispatchCards(((DataTable)grdSearch.DataSource).GetChanges(DataRowState.Unchanged), Conversions.ToInteger(cboShop.SelectedValue)))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgDispatchedCards") + cboDisLoc.Text + " to " + cboShop.Text + ".");
				grdSearch.DataSource = null;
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

	private void btnAlSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpAlFrom.Value.Date, dtpAlTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				return;
			}
			string text = default(string);
			if (chkSCardGenDate.Checked)
			{
				text = " And Card_Gen_Date between '" + dtpAlFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and  '" + dtpAlTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAlBatchNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and Batch_no=" + txtAlBatchNo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboAlCardType.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tbldefcards.card_type_id=", cboAlCardType.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAlRefNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and ref_no='" + txtAlRefNo.Text.Replace("'", "") + "' ";
			}
			if (chkDenoS.Checked)
			{
				text = ((!rdoAlfixedDeno.Checked) ? (text + " and is_fixed_den=0 ") : (text + " and is_fixed_den=1 "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(cboAlDen.SelectedValue, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and Amount = ", cboAlDen.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAlFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no >=" + txtAlFrom.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAlTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no <=" + txtAlTo.Text + " ";
			}
			text = ((!rdoMapped.Checked) ? (text + " and isnull(alternate_card_no,'') = '' ") : (text + " and (isnull(alternate_card_no,'') <> '')"));
			DataTable cardsForMapping = new GiftCardDistrDAL().GetCardsForMapping(text);
			grdMapAlternateCards.DataSource = cardsForMapping;
			grdMapAlternateCards.RetrieveStructure();
			ApplyGridSettingsForMapping();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			try
			{
				grdMapAlternateCards.UpdateData();
				if (grdMapAlternateCards.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					return;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (grdMapAlternateCards.RecordCount < 1)
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataToSaveGenerateCards"));
				}
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					if (new GiftCardDistrDAL().MapalternateCardNo(((DataTable)grdMapAlternateCards.DataSource).GetChanges(), rdoMapped.Checked))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCardsUpdated"));
						btnAlSearch_Click(null, null);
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabMemberCardsPrinting_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((TabMemberCardsPrinting.SelectedIndex == 0) | (TabMemberCardsPrinting.SelectedIndex == 2))
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			if ((TabMemberCardsPrinting.SelectedIndex == 0) | (TabMemberCardsPrinting.SelectedIndex == 1))
			{
				btnDeactivate.Visible = false;
			}
			else
			{
				btnDeactivate.Visible = true;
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

	private void chkDeno_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDeno.Checked)
			{
				GroupBox7.Enabled = true;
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

	private void chkDenoS_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDenoS.Checked)
			{
				GroupBox11.Enabled = true;
			}
			else
			{
				GroupBox11.Enabled = false;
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

	private void rdoSOpen_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoSOpen.Checked)
			{
				cboSDen.Enabled = false;
			}
			else
			{
				cboSDen.Enabled = true;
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

	private void rdoAlOpen_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoAlOpen.Checked)
			{
				cboAlDen.Enabled = false;
			}
			else
			{
				cboAlDen.Enabled = true;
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
			toolTip2.SetToolTip(txtCardSerialTo, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2.SetToolTip(txtAlFrom, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2.SetToolTip(txtAlTo, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2.SetToolTip(txtDeactivateFrom, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
			toolTip2.SetToolTip(txtDeactivateTo, ModUtlGlobalFunctions.GetMessageString("gmsgCardNoToolTipText"));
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

	private void cboDisLoc_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			grdSearch.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkCardGenDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkCardGenDate.Checked)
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

	private void chkSCardGenDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkSCardGenDate.Checked)
			{
				dtpAlFrom.Enabled = true;
				dtpAlTo.Enabled = true;
			}
			else
			{
				dtpAlFrom.Enabled = false;
				dtpAlTo.Enabled = false;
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

	private void grdSearch_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdSearch.AllowDelete = InheritableBoolean.True;
			grdSearch.Delete();
			grdSearch.AllowDelete = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDeactivate_Click(object sender, EventArgs e)
	{
		int num = 0;
		try
		{
			GridEX1.UpdateData();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = (DataTable)GridEX1.DataSource;
			if (dataTable2 == null)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCardForDeactivation"));
				return;
			}
			dataTable = ((DataTable)GridEX1.DataSource).GetChanges(DataRowState.Modified);
			if (dataTable != null)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Select"].ToString(), "True", TextCompare: false) == 0)
					{
						num = checked(num + 1);
					}
				}
				if (num == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCardForDeactivation"));
					return;
				}
				ArrayList arrayList = new ArrayList();
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Select"], "True", TextCompare: false))
					{
						mobjModelCard = new GiftCard();
						GiftCard giftCard = mobjModelCard;
						giftCard.GiftCardID = Conversions.ToInteger(row2["Id"]);
						giftCard = null;
						arrayList.Add(mobjModelCard);
					}
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["IsActive"].ToString(), "True", TextCompare: false) == 0)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgActivationCardsUpdation"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						if (new GiftCardDistrDAL().ActivateCard(arrayList))
						{
						}
						btnDeactivateSearch_Click(null, null);
					}
					return;
				}
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgValidateCardsUpdation"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					if (new GiftCardDistrDAL().DeactivateCard(arrayList))
					{
					}
					btnDeactivateSearch_Click(null, null);
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCardForDeactivation"));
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

	private void btnDeactivateSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpDeactivateFromdate.Value.Date, dtpDeactivateToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				return;
			}
			string text = default(string);
			if (chkDeactivateCardGenDate.Checked)
			{
				text = " And Card_Gen_Date between '" + dtpDeactivateFromdate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and  '" + dtpDeactivateToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeactivateBatchNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and Batch_no=" + txtDeactivateBatchNo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cmbDeactivateCardType.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tbldefcards.card_type_id=", cmbDeactivateCardType.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeactivateRefNO.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and ref_no='" + txtDeactivateRefNO.Text.Replace("'", "") + "' ";
			}
			if (chkdeactivateDeno.Checked)
			{
				text = ((!rdoDeactivateDno.Checked) ? (text + " and is_fixed_den=0 ") : (text + " and is_fixed_den=1 "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(cmbDeactivateDeno.SelectedValue, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and Amount = ", cmbDeactivateDeno.SelectedValue), " "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeactivateFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no >=" + txtDeactivateFrom.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDeactivateTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " and card_no <=" + txtDeactivateTo.Text + " ";
			}
			int num = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbCardStatus.SelectedItem, "Active", TextCompare: false))
			{
				num = 1;
				btnDeactivate.Image = Image.FromFile(Application.StartupPath + "\\Images\\Deactivate_Cards.png");
				ToolTip1.SetToolTip(btnDeactivate, "Deactivate Card");
			}
			else
			{
				btnDeactivate.Image = Image.FromFile(Application.StartupPath + "\\Images\\CardActvation.jpg");
				ToolTip1.SetToolTip(btnDeactivate, "Activate Card");
				num = 2;
			}
			DataTable cardsForMapping = new GiftCardDistrDAL().GetCardsForMapping(text, num);
			GridEX1.DataSource = cardsForMapping;
			GridEX1.RetrieveStructure();
			ApplyGridSettingsForDeactivate();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkdeactivateDeno_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkdeactivateDeno.Checked)
			{
				cmbDeactivateDeno.Enabled = true;
				rdoDeactivateDno.Enabled = true;
				rdoDeactivateOpen.Enabled = true;
			}
			else
			{
				cmbDeactivateDeno.Enabled = false;
				rdoDeactivateDno.Enabled = false;
				rdoDeactivateOpen.Enabled = false;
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

	private void CheckBox2_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDeactivateCardGenDate.Checked)
			{
				dtpDeactivateFromdate.Enabled = true;
				dtpDeactivateToDate.Enabled = true;
			}
			else
			{
				dtpDeactivateFromdate.Enabled = false;
				dtpDeactivateToDate.Enabled = false;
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

	private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkSelectAll.Checked)
			{
				GridEXRow[] rows = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[12].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[12].Value = false;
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

	private void btnLoadCard_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				if (File.ReadAllBytes(OpenFileDialog1.FileName).Length == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Loader File is empty");
					return;
				}
				StreamReader streamReader = new StreamReader(OpenFileDialog1.FileName);
				string[] array = streamReader.ReadLine().Split(',');
				if ((array.Length == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], "", TextCompare: false) == 0))
				{
					while ((array.Length == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], "", TextCompare: false) == 0))
					{
						array = streamReader.ReadLine().Split(',');
					}
				}
				array = File.ReadAllLines(OpenFileDialog1.FileName);
				Application.DoEvents();
				Application.DoEvents();
				grdMapAlternateCards.DataSource = null;
				DataTable cardDetails = new GiftCardDistrDAL().GetCardDetails();
				DataColumn column = new DataColumn("Sr.No", typeof(int));
				cardDetails.Columns.Add(column);
				cardDetails.Columns["Sr.No"].SetOrdinal(0);
				cardDetails.Columns["Sr.No"].AutoIncrement = true;
				cardDetails.Columns["Sr.No"].AutoIncrementSeed = 1L;
				cardDetails.Columns["Sr.No"].AutoIncrementStep = 1L;
				grdMapAlternateCards.DataSource = cardDetails;
				grdMapAlternateCards.RetrieveStructure();
				int num = array.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2], "", TextCompare: false) != 0)
					{
						string[] array2 = array[num2].Split(',');
						if (array2[0].Contains("-"))
						{
							string text = array2[0];
							if (ValidateGiftCard(text))
							{
								dataTable = new GiftCardDistrDAL().GetCardDetails(text);
								foreach (DataRow row in dataTable.Rows)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Card No."].ToString().ToUpper(), text.ToUpper(), TextCompare: false) == 0 && array2.Length >= 2)
									{
										row["Alternate Card No."] = array2[1];
									}
									cardDetails.ImportRow(row);
								}
							}
						}
					}
					num2++;
				}
				grdMapAlternateCards.DataSource = cardDetails;
				grdMapAlternateCards.RetrieveStructure();
				ApplyGridSettingsForMapping();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(InvalidCard, "", TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.EndProgressBar();
					ModUtlGlobalFunctions.ShowInformationMessage(InvalidCard);
				}
				InvalidCard = "";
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
				ModUtlGlobalFunctions.EndProgressBar();
				Cursor = Cursors.Arrow;
			}
		}
	}

	public bool ValidateGiftCard(string e)
	{
		bool result = default(bool);
		try
		{
			object obj = "select * ";
			obj = RuntimeHelpers.GetObjectValue(obj);
			obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, " from tblDefCards INNER JOIN dbo.tblDefShops ON dbo.tblDefCards.shop_id = dbo.tblDefShops.shop_id ");
			obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "Where   (RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) = '"), Strings.Left(e, 3)), "'");
			obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "and RIGHT('000000' + CONVERT(varchar(6), dbo.tblDefcards.Card_no), 6) = '"), Strings.Mid(e, checked(e.ToString().IndexOf("-") + 2), 6)), "' )");
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(obj), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(InvalidCard, "", TextCompare: false) == 0))
			{
				InvalidCard = "Following card numbers are invalid or not in proper format:\r\n\r\n" + e + "\r\n";
			}
			else if ((dataTable.Rows.Count == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(InvalidCard, "", TextCompare: false) != 0))
			{
				InvalidCard = InvalidCard + e + "\r\n";
			}
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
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

	private void btnHelpCard_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgGiftCardLoaderHelpGeneral"));
		Button button = btnHelpCard;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelpCard.Location.X + 160), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnGiftCardGeneration_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGiftCardGeneration);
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
