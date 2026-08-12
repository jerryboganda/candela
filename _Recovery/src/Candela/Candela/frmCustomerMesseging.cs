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
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerMesseging : Form, IGeneral
{
	public enum EnumGridHelp
	{
		CustomerName = 1,
		MemberID,
		MemberNo,
		EMail,
		Mobile,
		Address
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabEmail")]
	private TabControl _tabEmail;

	[AccessedThroughProperty("TabPgEmail")]
	private TabPage _TabPgEmail;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("dtpPurchaseTo")]
	private DateTimePicker _dtpPurchaseTo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtPurchaseTo")]
	private TextBox _txtPurchaseTo;

	[AccessedThroughProperty("dtpPurchaseFrom")]
	private DateTimePicker _dtpPurchaseFrom;

	[AccessedThroughProperty("txtPurchaseFrom")]
	private TextBox _txtPurchaseFrom;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("optActive")]
	private RadioButton _optActive;

	[AccessedThroughProperty("optExpired")]
	private RadioButton _optExpired;

	[AccessedThroughProperty("optTerminated")]
	private RadioButton _optTerminated;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("lstShop")]
	private uiListControl _lstShop;

	[AccessedThroughProperty("lstArea")]
	private uiListControl _lstArea;

	[AccessedThroughProperty("lstCities")]
	private uiListControl _lstCities;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("txtFile")]
	private TextBox _txtFile;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("btnSendSMS")]
	private Button _btnSendSMS;

	[AccessedThroughProperty("btnSendEMail")]
	private Button _btnSendEMail;

	[AccessedThroughProperty("btnOutlookEditor")]
	private Button _btnOutlookEditor;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtMessageBody")]
	private RichTextBox _txtMessageBody;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("NewToolStripButton")]
	private ToolStripButton _NewToolStripButton;

	[AccessedThroughProperty("OpenToolStripButton")]
	private ToolStripButton _OpenToolStripButton;

	[AccessedThroughProperty("SaveToolStripButton")]
	private ToolStripButton _SaveToolStripButton;

	[AccessedThroughProperty("PrintToolStripButton")]
	private ToolStripButton _PrintToolStripButton;

	[AccessedThroughProperty("toolStripSeparator")]
	private ToolStripSeparator _toolStripSeparator;

	[AccessedThroughProperty("CutToolStripButton")]
	private ToolStripButton _CutToolStripButton;

	[AccessedThroughProperty("CopyToolStripButton")]
	private ToolStripButton _CopyToolStripButton;

	[AccessedThroughProperty("PasteToolStripButton")]
	private ToolStripButton _PasteToolStripButton;

	[AccessedThroughProperty("toolStripSeparator1")]
	private ToolStripSeparator _toolStripSeparator1;

	[AccessedThroughProperty("HelpToolStripButton")]
	private ToolStripButton _HelpToolStripButton;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnLoadEmailFile")]
	private Button _btnLoadEmailFile;

	[AccessedThroughProperty("btnLoadMobileFile")]
	private Button _btnLoadMobileFile;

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

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("OpenFileDialog2")]
	private OpenFileDialog _OpenFileDialog2;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	private NameValueCollection mobjControlList;

	private string StrEMails;

	private string StrMobile;

	private string strTotalRecords;

	private DataTable Dt;

	private int _FilterByShopID;

	private bool _ShowOnlyCreditCustomers;

	internal virtual TabControl tabEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabEmail = value;
		}
	}

	internal virtual TabPage TabPgEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgEmail = value;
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

	internal virtual DateTimePicker dtpPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseTo = value;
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

	internal virtual TextBox txtPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPurchaseTo_Leave;
			EventHandler value3 = txtPurchaseTo_TextChanged;
			if (_txtPurchaseTo != null)
			{
				_txtPurchaseTo.Leave -= value2;
				_txtPurchaseTo.TextChanged -= value3;
			}
			_txtPurchaseTo = value;
			if (_txtPurchaseTo != null)
			{
				_txtPurchaseTo.Leave += value2;
				_txtPurchaseTo.TextChanged += value3;
			}
		}
	}

	internal virtual DateTimePicker dtpPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseFrom = value;
		}
	}

	internal virtual TextBox txtPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPurchaseFrom_Leave;
			EventHandler value3 = txtPurchaseFrom_TextChanged;
			if (_txtPurchaseFrom != null)
			{
				_txtPurchaseFrom.Leave -= value2;
				_txtPurchaseFrom.TextChanged -= value3;
			}
			_txtPurchaseFrom = value;
			if (_txtPurchaseFrom != null)
			{
				_txtPurchaseFrom.Leave += value2;
				_txtPurchaseFrom.TextChanged += value3;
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
			EventHandler value2 = optAll_CheckedChanged;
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
			EventHandler value2 = optAll_CheckedChanged;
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
			EventHandler value2 = optAll_CheckedChanged;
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

	internal virtual uiListControl lstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstArea_SelectedIndexChaned;
			if (_lstShop != null)
			{
				_lstShop.SelectedIndexChaned -= obj;
			}
			_lstShop = value;
			if (_lstShop != null)
			{
				_lstShop.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstArea_SelectedIndexChaned;
			if (_lstArea != null)
			{
				_lstArea.SelectedIndexChaned -= obj;
			}
			_lstArea = value;
			if (_lstArea != null)
			{
				_lstArea.SelectedIndexChaned += obj;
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

	internal virtual GridEX grdHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdHelp = value;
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

	internal virtual Button btnBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click -= value2;
			}
			_btnBrowse = value;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click += value2;
			}
		}
	}

	internal virtual TextBox txtFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFile = value;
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

	internal virtual TextBox txtSubject
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubject = value;
		}
	}

	internal virtual Button btnSendSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendSMS_Click;
			if (_btnSendSMS != null)
			{
				_btnSendSMS.Click -= value2;
			}
			_btnSendSMS = value;
			if (_btnSendSMS != null)
			{
				_btnSendSMS.Click += value2;
			}
		}
	}

	internal virtual Button btnSendEMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendEMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendEMail_Click;
			if (_btnSendEMail != null)
			{
				_btnSendEMail.Click -= value2;
			}
			_btnSendEMail = value;
			if (_btnSendEMail != null)
			{
				_btnSendEMail.Click += value2;
			}
		}
	}

	internal virtual Button btnOutlookEditor
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOutlookEditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOutlookEditor_Click;
			if (_btnOutlookEditor != null)
			{
				_btnOutlookEditor.Click -= value2;
			}
			_btnOutlookEditor = value;
			if (_btnOutlookEditor != null)
			{
				_btnOutlookEditor.Click += value2;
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

	internal virtual RichTextBox txtMessageBody
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessageBody;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMessageBody_TextChanged;
			if (_txtMessageBody != null)
			{
				_txtMessageBody.TextChanged -= value2;
			}
			_txtMessageBody = value;
			if (_txtMessageBody != null)
			{
				_txtMessageBody.TextChanged += value2;
			}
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

	internal virtual ToolStripButton NewToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _NewToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NewToolStripButton = value;
		}
	}

	internal virtual ToolStripButton OpenToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenToolStripButton = value;
		}
	}

	internal virtual ToolStripButton SaveToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaveToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SaveToolStripButton = value;
		}
	}

	internal virtual ToolStripButton PrintToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintToolStripButton = value;
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _toolStripSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_toolStripSeparator = value;
		}
	}

	internal virtual ToolStripButton CutToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _CutToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CutToolStripButton = value;
		}
	}

	internal virtual ToolStripButton CopyToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _CopyToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CopyToolStripButton = value;
		}
	}

	internal virtual ToolStripButton PasteToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasteToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasteToolStripButton = value;
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator1
	{
		[DebuggerNonUserCode]
		get
		{
			return _toolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_toolStripSeparator1 = value;
		}
	}

	internal virtual ToolStripButton HelpToolStripButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _HelpToolStripButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HelpToolStripButton = value;
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerName_TextChanged;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.TextChanged -= value2;
			}
			_txtCustomerName = value;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.TextChanged += value2;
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

	internal virtual Button btnLoadEmailFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadEmailFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadEmailFile_Click;
			if (_btnLoadEmailFile != null)
			{
				_btnLoadEmailFile.Click -= value2;
			}
			_btnLoadEmailFile = value;
			if (_btnLoadEmailFile != null)
			{
				_btnLoadEmailFile.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadMobileFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadMobileFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadMobileFile != null)
			{
				_btnLoadMobileFile.Click -= value2;
			}
			_btnLoadMobileFile = value;
			if (_btnLoadMobileFile != null)
			{
				_btnLoadMobileFile.Click += value2;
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
			CancelEventHandler value2 = OpenFileDialog1_FileOk;
			if (_OpenFileDialog1 != null)
			{
				_OpenFileDialog1.FileOk -= value2;
			}
			_OpenFileDialog1 = value;
			if (_OpenFileDialog1 != null)
			{
				_OpenFileDialog1.FileOk += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog2
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog2 = value;
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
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

	public int FilterByShopID
	{
		get
		{
			return _FilterByShopID;
		}
		set
		{
			_FilterByShopID = value;
		}
	}

	public bool ShowOnlyCreditCustomers
	{
		get
		{
			return _ShowOnlyCreditCustomers;
		}
		set
		{
			_ShowOnlyCreditCustomers = value;
		}
	}

	public frmCustomerMesseging()
	{
		base.KeyDown += frmCustomerMesseging_KeyDown;
		base.Load += frmCustomerMesseging_Load;
		__ENCAddToList(this);
		strTotalRecords = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomerMesseging));
		this.tabEmail = new System.Windows.Forms.TabControl();
		this.TabPgEmail = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.dtpPurchaseTo = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtPurchaseTo = new System.Windows.Forms.TextBox();
		this.dtpPurchaseFrom = new System.Windows.Forms.DateTimePicker();
		this.txtPurchaseFrom = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.optActive = new System.Windows.Forms.RadioButton();
		this.optExpired = new System.Windows.Forms.RadioButton();
		this.optTerminated = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.txtFile = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.btnSendSMS = new System.Windows.Forms.Button();
		this.btnSendEMail = new System.Windows.Forms.Button();
		this.btnOutlookEditor = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtMessageBody = new System.Windows.Forms.RichTextBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.NewToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.OpenToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.SaveToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.PrintToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
		this.CutToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.CopyToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.PasteToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.HelpToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLoadEmailFile = new System.Windows.Forms.Button();
		this.btnLoadMobileFile = new System.Windows.Forms.Button();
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
		this.OpenFileDialog2 = new System.Windows.Forms.OpenFileDialog();
		this.btnHelp = new System.Windows.Forms.Button();
		this.lstShop = new Candela.uiListControl();
		this.lstArea = new Candela.uiListControl();
		this.lstCities = new Candela.uiListControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.tabEmail.SuspendLayout();
		this.TabPgEmail.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabEmail.Controls.Add(this.TabPgEmail);
		System.Windows.Forms.TabControl tabControl = this.tabEmail;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabEmail;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabEmail.Name = "tabEmail";
		System.Windows.Forms.TabControl tabControl3 = this.tabEmail;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabEmail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabEmail;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabControl4.Size = size;
		this.tabEmail.TabIndex = 3;
		this.tabEmail.TabStop = false;
		this.TabPgEmail.Controls.Add(this.GroupBox4);
		this.TabPgEmail.Controls.Add(this.UiCtrlGridBar1);
		this.TabPgEmail.Controls.Add(this.Label1);
		this.TabPgEmail.Controls.Add(this.GroupBox3);
		this.TabPgEmail.Controls.Add(this.GroupBox2);
		this.TabPgEmail.Controls.Add(this.btnSendSMS);
		this.TabPgEmail.Controls.Add(this.btnSendEMail);
		this.TabPgEmail.Controls.Add(this.btnOutlookEditor);
		this.TabPgEmail.Controls.Add(this.GroupBox1);
		this.TabPgEmail.Controls.Add(this.grdHelp);
		this.TabPgEmail.Controls.Add(this.txtCustomerName);
		System.Windows.Forms.TabPage tabPgEmail = this.TabPgEmail;
		location = new System.Drawing.Point(4, 22);
		tabPgEmail.Location = location;
		System.Windows.Forms.TabPage tabPgEmail2 = this.TabPgEmail;
		margin = new System.Windows.Forms.Padding(0);
		tabPgEmail2.Margin = margin;
		this.TabPgEmail.Name = "TabPgEmail";
		System.Windows.Forms.TabPage tabPgEmail3 = this.TabPgEmail;
		size = new System.Drawing.Size(1020, 530);
		tabPgEmail3.Size = size;
		this.TabPgEmail.TabIndex = 0;
		this.TabPgEmail.Text = "Message";
		this.TabPgEmail.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.GroupBox6);
		this.GroupBox4.Controls.Add(this.GroupBox5);
		this.GroupBox4.Controls.Add(this.lstShop);
		this.GroupBox4.Controls.Add(this.lstArea);
		this.GroupBox4.Controls.Add(this.lstCities);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(1003, 170);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Filter Customers";
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.dtpPurchaseTo);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.Label5);
		this.GroupBox6.Controls.Add(this.Label4);
		this.GroupBox6.Controls.Add(this.txtPurchaseTo);
		this.GroupBox6.Controls.Add(this.dtpPurchaseFrom);
		this.GroupBox6.Controls.Add(this.txtPurchaseFrom);
		this.GroupBox6.Controls.Add(this.Label3);
		this.GroupBox6.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(597, 24);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(400, 113);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Search Criteria";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(290, 74);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(99, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 6;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.dtpPurchaseTo.CustomFormat = "dd/MM/yyyy";
		this.dtpPurchaseTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpPurchaseTo;
		location = new System.Drawing.Point(289, 48);
		dateTimePicker.Location = location;
		this.dtpPurchaseTo.Name = "dtpPurchaseTo";
		this.dtpPurchaseTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpPurchaseTo;
		size = new System.Drawing.Size(100, 20);
		dateTimePicker2.Size = size;
		this.dtpPurchaseTo.TabIndex = 5;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(258, 53);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "To";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(94, 51);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "From";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(257, 27);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "To";
		System.Windows.Forms.TextBox textBox = this.txtPurchaseTo;
		location = new System.Drawing.Point(289, 20);
		textBox.Location = location;
		this.txtPurchaseTo.MaxLength = 14;
		this.txtPurchaseTo.Name = "txtPurchaseTo";
		System.Windows.Forms.TextBox textBox2 = this.txtPurchaseTo;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtPurchaseTo.TabIndex = 3;
		this.txtPurchaseTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.dtpPurchaseFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpPurchaseFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpPurchaseFrom;
		location = new System.Drawing.Point(150, 46);
		dateTimePicker3.Location = location;
		this.dtpPurchaseFrom.Name = "dtpPurchaseFrom";
		this.dtpPurchaseFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpPurchaseFrom;
		size = new System.Drawing.Size(100, 20);
		dateTimePicker4.Size = size;
		this.dtpPurchaseFrom.TabIndex = 4;
		System.Windows.Forms.TextBox textBox3 = this.txtPurchaseFrom;
		location = new System.Drawing.Point(150, 20);
		textBox3.Location = location;
		this.txtPurchaseFrom.MaxLength = 14;
		this.txtPurchaseFrom.Name = "txtPurchaseFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtPurchaseFrom;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtPurchaseFrom.TabIndex = 2;
		this.txtPurchaseFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(10, 51);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(78, 13);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Purchase Date";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(10, 27);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(112, 13);
		label10.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Purchase Range (Rs.)";
		this.GroupBox5.Controls.Add(this.optActive);
		this.GroupBox5.Controls.Add(this.optExpired);
		this.GroupBox5.Controls.Add(this.optTerminated);
		this.GroupBox5.Controls.Add(this.optAll);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(487, 19);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(104, 118);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.optActive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optActive;
		location = new System.Drawing.Point(15, 88);
		radioButton.Location = location;
		this.optActive.Name = "optActive";
		System.Windows.Forms.RadioButton radioButton2 = this.optActive;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.optActive.TabIndex = 7;
		this.optActive.TabStop = true;
		this.optActive.Text = "Active";
		this.optActive.UseVisualStyleBackColor = true;
		this.optExpired.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optExpired;
		location = new System.Drawing.Point(15, 65);
		radioButton3.Location = location;
		this.optExpired.Name = "optExpired";
		System.Windows.Forms.RadioButton radioButton4 = this.optExpired;
		size = new System.Drawing.Size(60, 17);
		radioButton4.Size = size;
		this.optExpired.TabIndex = 6;
		this.optExpired.TabStop = true;
		this.optExpired.Text = "Expired";
		this.optExpired.UseVisualStyleBackColor = true;
		this.optTerminated.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optTerminated;
		location = new System.Drawing.Point(15, 42);
		radioButton5.Location = location;
		this.optTerminated.Name = "optTerminated";
		System.Windows.Forms.RadioButton radioButton6 = this.optTerminated;
		size = new System.Drawing.Size(78, 17);
		radioButton6.Size = size;
		this.optTerminated.TabIndex = 5;
		this.optTerminated.TabStop = true;
		this.optTerminated.Text = "Terminated";
		this.optTerminated.UseVisualStyleBackColor = true;
		this.optAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAll;
		location = new System.Drawing.Point(15, 19);
		radioButton7.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton8 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.optAll.TabIndex = 4;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdHelp_DesignTimeLayout.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EmptyRows = true;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(11, 208);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(997, 186);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(776, 384);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label12.Size = size;
		this.Label1.TabIndex = 7;
		this.GroupBox3.Controls.Add(this.btnBrowse);
		this.GroupBox3.Controls.Add(this.txtFile);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(779, 400);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(235, 42);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Attach File";
		System.Windows.Forms.Button button3 = this.btnBrowse;
		location = new System.Drawing.Point(207, 14);
		button3.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button4 = this.btnBrowse;
		size = new System.Drawing.Size(25, 23);
		button4.Size = size;
		this.btnBrowse.TabIndex = 0;
		this.btnBrowse.Text = "...";
		this.btnBrowse.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtFile;
		location = new System.Drawing.Point(3, 16);
		textBox5.Location = location;
		this.txtFile.Name = "txtFile";
		this.txtFile.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtFile;
		size = new System.Drawing.Size(198, 20);
		textBox6.Size = size;
		this.txtFile.TabIndex = 0;
		this.txtFile.TabStop = false;
		this.GroupBox2.Controls.Add(this.txtSubject);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(8, 400);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(762, 42);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Subject";
		System.Windows.Forms.TextBox textBox7 = this.txtSubject;
		location = new System.Drawing.Point(3, 16);
		textBox7.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox8 = this.txtSubject;
		size = new System.Drawing.Size(756, 20);
		textBox8.Size = size;
		this.txtSubject.TabIndex = 0;
		System.Windows.Forms.Button button5 = this.btnSendSMS;
		location = new System.Drawing.Point(776, 503);
		button5.Location = location;
		this.btnSendSMS.Name = "btnSendSMS";
		System.Windows.Forms.Button button6 = this.btnSendSMS;
		size = new System.Drawing.Size(232, 22);
		button6.Size = size;
		this.btnSendSMS.TabIndex = 6;
		this.btnSendSMS.Text = "Send as Mobile SMS >>>>>>";
		this.btnSendSMS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnSendEMail;
		location = new System.Drawing.Point(776, 476);
		button7.Location = location;
		this.btnSendEMail.Name = "btnSendEMail";
		System.Windows.Forms.Button button8 = this.btnSendEMail;
		size = new System.Drawing.Size(232, 22);
		button8.Size = size;
		this.btnSendEMail.TabIndex = 5;
		this.btnSendEMail.Text = "Send as E Mail >>>>>>";
		this.btnSendEMail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnOutlookEditor;
		location = new System.Drawing.Point(776, 448);
		button9.Location = location;
		this.btnOutlookEditor.Name = "btnOutlookEditor";
		System.Windows.Forms.Button button10 = this.btnOutlookEditor;
		size = new System.Drawing.Size(232, 24);
		button10.Size = size;
		this.btnOutlookEditor.TabIndex = 6;
		this.btnOutlookEditor.TabStop = false;
		this.btnOutlookEditor.Text = "Open in Outlook E-Mail Editor >>>>>>";
		this.btnOutlookEditor.UseVisualStyleBackColor = true;
		this.btnOutlookEditor.Visible = false;
		this.GroupBox1.Controls.Add(this.txtMessageBody);
		this.GroupBox1.Controls.Add(this.ToolStrip1);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(8, 445);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(762, 79);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Message";
		System.Windows.Forms.RichTextBox richTextBox = this.txtMessageBody;
		location = new System.Drawing.Point(3, 14);
		richTextBox.Location = location;
		this.txtMessageBody.Name = "txtMessageBody";
		System.Windows.Forms.RichTextBox richTextBox2 = this.txtMessageBody;
		size = new System.Drawing.Size(756, 59);
		richTextBox2.Size = size;
		this.txtMessageBody.TabIndex = 0;
		this.txtMessageBody.Text = "";
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.NewToolStripButton, this.OpenToolStripButton, this.SaveToolStripButton, this.PrintToolStripButton, this.toolStripSeparator, this.CutToolStripButton, this.CopyToolStripButton, this.PasteToolStripButton, this.toolStripSeparator1, this.HelpToolStripButton });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(3, 16);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		this.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(756, 25);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 1;
		this.ToolStrip1.Text = "ToolStrip1";
		this.ToolStrip1.Visible = false;
		this.NewToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.NewToolStripButton.Image = (System.Drawing.Image)resources.GetObject("NewToolStripButton.Image");
		this.NewToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.NewToolStripButton.Name = "NewToolStripButton";
		System.Windows.Forms.ToolStripButton newToolStripButton = this.NewToolStripButton;
		size = new System.Drawing.Size(23, 22);
		newToolStripButton.Size = size;
		this.NewToolStripButton.Text = "&New";
		this.OpenToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.OpenToolStripButton.Image = (System.Drawing.Image)resources.GetObject("OpenToolStripButton.Image");
		this.OpenToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.OpenToolStripButton.Name = "OpenToolStripButton";
		System.Windows.Forms.ToolStripButton openToolStripButton = this.OpenToolStripButton;
		size = new System.Drawing.Size(23, 22);
		openToolStripButton.Size = size;
		this.OpenToolStripButton.Text = "&Open";
		this.SaveToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.SaveToolStripButton.Image = (System.Drawing.Image)resources.GetObject("SaveToolStripButton.Image");
		this.SaveToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.SaveToolStripButton.Name = "SaveToolStripButton";
		System.Windows.Forms.ToolStripButton saveToolStripButton = this.SaveToolStripButton;
		size = new System.Drawing.Size(23, 22);
		saveToolStripButton.Size = size;
		this.SaveToolStripButton.Text = "&Save";
		this.PrintToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.PrintToolStripButton.Image = (System.Drawing.Image)resources.GetObject("PrintToolStripButton.Image");
		this.PrintToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.PrintToolStripButton.Name = "PrintToolStripButton";
		System.Windows.Forms.ToolStripButton printToolStripButton = this.PrintToolStripButton;
		size = new System.Drawing.Size(23, 22);
		printToolStripButton.Size = size;
		this.PrintToolStripButton.Text = "&Print";
		this.toolStripSeparator.Name = "toolStripSeparator";
		System.Windows.Forms.ToolStripSeparator obj = this.toolStripSeparator;
		size = new System.Drawing.Size(6, 25);
		obj.Size = size;
		this.CutToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.CutToolStripButton.Image = (System.Drawing.Image)resources.GetObject("CutToolStripButton.Image");
		this.CutToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.CutToolStripButton.Name = "CutToolStripButton";
		System.Windows.Forms.ToolStripButton cutToolStripButton = this.CutToolStripButton;
		size = new System.Drawing.Size(23, 22);
		cutToolStripButton.Size = size;
		this.CutToolStripButton.Text = "C&ut";
		this.CopyToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.CopyToolStripButton.Image = (System.Drawing.Image)resources.GetObject("CopyToolStripButton.Image");
		this.CopyToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.CopyToolStripButton.Name = "CopyToolStripButton";
		System.Windows.Forms.ToolStripButton copyToolStripButton = this.CopyToolStripButton;
		size = new System.Drawing.Size(23, 22);
		copyToolStripButton.Size = size;
		this.CopyToolStripButton.Text = "&Copy";
		this.PasteToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.PasteToolStripButton.Image = (System.Drawing.Image)resources.GetObject("PasteToolStripButton.Image");
		this.PasteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.PasteToolStripButton.Name = "PasteToolStripButton";
		System.Windows.Forms.ToolStripButton pasteToolStripButton = this.PasteToolStripButton;
		size = new System.Drawing.Size(23, 22);
		pasteToolStripButton.Size = size;
		this.PasteToolStripButton.Text = "&Paste";
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		System.Windows.Forms.ToolStripSeparator obj2 = this.toolStripSeparator1;
		size = new System.Drawing.Size(6, 25);
		obj2.Size = size;
		this.HelpToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.HelpToolStripButton.Image = (System.Drawing.Image)resources.GetObject("HelpToolStripButton.Image");
		this.HelpToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.HelpToolStripButton.Name = "HelpToolStripButton";
		System.Windows.Forms.ToolStripButton helpToolStripButton = this.HelpToolStripButton;
		size = new System.Drawing.Size(23, 22);
		helpToolStripButton.Size = size;
		this.HelpToolStripButton.Text = "He&lp";
		System.Windows.Forms.TextBox textBox9 = this.txtCustomerName;
		location = new System.Drawing.Point(10, 182);
		textBox9.Location = location;
		this.txtCustomerName.MaxLength = 100;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox10 = this.txtCustomerName;
		size = new System.Drawing.Size(347, 20);
		textBox10.Size = size;
		this.txtCustomerName.TabIndex = 1;
		this.Panel1.Controls.Add(this.btnLoadEmailFile);
		this.Panel1.Controls.Add(this.btnLoadMobileFile);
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		System.Windows.Forms.Button button11 = this.btnLoadEmailFile;
		location = new System.Drawing.Point(786, 3);
		button11.Location = location;
		this.btnLoadEmailFile.Name = "btnLoadEmailFile";
		System.Windows.Forms.Button button12 = this.btnLoadEmailFile;
		size = new System.Drawing.Size(161, 44);
		button12.Size = size;
		this.btnLoadEmailFile.TabIndex = 3;
		this.btnLoadEmailFile.Text = "Load Email Adresses";
		this.btnLoadEmailFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLoadMobileFile;
		location = new System.Drawing.Point(619, 3);
		button13.Location = location;
		this.btnLoadMobileFile.Name = "btnLoadMobileFile";
		System.Windows.Forms.Button button14 = this.btnLoadMobileFile;
		size = new System.Drawing.Size(161, 44);
		button14.Size = size;
		this.btnLoadMobileFile.TabIndex = 3;
		this.btnLoadMobileFile.Text = "Load Mobile Numbers";
		this.btnLoadMobileFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 0;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button25.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button29.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button31.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button32 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button33.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog2.FileName = "OpenFileDialog2";
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button35 = this.btnHelp;
		location = new System.Drawing.Point(997, -1);
		button35.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button36 = this.btnHelp;
		size = new System.Drawing.Size(23, 23);
		button36.Size = size;
		this.btnHelp.TabIndex = 14;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.lstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShop.BackColor = System.Drawing.Color.Transparent;
		this.lstShop.disableWhenChecked = false;
		this.lstShop.HeadingLabelName = null;
		this.lstShop.HeadingText = "Shops";
		Candela.uiListControl obj3 = this.lstShop;
		location = new System.Drawing.Point(322, 15);
		obj3.Location = location;
		this.lstShop.Name = "lstShop";
		this.lstShop.ShopOwnerID = null;
		this.lstShop.ShowAddNewButton = false;
		this.lstShop.ShowInverse = true;
		this.lstShop.ShowMagnifierButton = true;
		this.lstShop.ShowNoCheck = false;
		this.lstShop.ShowResetAllButton = true;
		this.lstShop.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShop;
		size = new System.Drawing.Size(151, 149);
		obj4.Size = size;
		this.lstShop.TabIndex = 2;
		this.lstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = false;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Areas";
		Candela.uiListControl obj5 = this.lstArea;
		location = new System.Drawing.Point(165, 15);
		obj5.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstArea;
		size = new System.Drawing.Size(151, 149);
		obj6.Size = size;
		this.lstArea.TabIndex = 1;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCities.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCities.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCities.BackColor = System.Drawing.Color.Transparent;
		this.lstCities.disableWhenChecked = false;
		this.lstCities.HeadingLabelName = null;
		this.lstCities.HeadingText = "Cities";
		Candela.uiListControl obj7 = this.lstCities;
		location = new System.Drawing.Point(8, 15);
		obj7.Location = location;
		this.lstCities.Name = "lstCities";
		this.lstCities.ShopOwnerID = null;
		this.lstCities.ShowAddNewButton = false;
		this.lstCities.ShowInverse = true;
		this.lstCities.ShowMagnifierButton = false;
		this.lstCities.ShowNoCheck = false;
		this.lstCities.ShowResetAllButton = false;
		this.lstCities.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCities;
		size = new System.Drawing.Size(151, 149);
		obj8.Size = size;
		this.lstCities.TabIndex = 0;
		this.lstCities.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(363, 178);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdHelp;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(648, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnHelp);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabEmail);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerMesseging";
		this.Text = "Customer Messeging";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabEmail.ResumeLayout(false);
		this.TabPgEmail.ResumeLayout(false);
		this.TabPgEmail.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmCustomerMesseging_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		SetButtonImages();
		FillCombos();
		ReSetControls();
		GetRecords();
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS"), "True", TextCompare: false) == 0)
		{
			btnSendSMS.Enabled = true;
		}
		else
		{
			btnSendSMS.Enabled = false;
		}
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		btnOutlookEditor.Visible = true;
	}

	public void ApplyGridSettings(string Condition = "")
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
			btnCancel.Enabled = true;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			if (mobjControlList["btnExport"] == null)
			{
			}
			if (mobjControlList["btnOutlookEditor"] == null)
			{
				btnOutlookEditor.Enabled = false;
			}
			if (mobjControlList["btnSendEMail"] == null)
			{
				btnSendEMail.Enabled = false;
			}
			if (mobjControlList["btnSendSMS"] == null)
			{
				btnSendSMS.Enabled = false;
			}
			if (mobjControlList["btnPrint"] != null)
			{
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
			lstShop.ConfigureControl();
			lstShop.DeSelect();
			lstCities.ListItem.DisplayMember = "City Name";
			lstCities.ListItem.ValueMember = "City ID";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["City Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstCities.ListItem.DataSource = dataTable;
			lstCities.DeSelect();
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
		try
		{
			if (Operators.CompareString(Condition, "Mobile", TextCompare: false) == 0)
			{
				if (StrMobile.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMobNoValidation"));
					txtCustomerName.Focus();
					return false;
				}
				if (txtMessageBody.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageDescValidation"));
					txtMessageBody.Focus();
					return false;
				}
				if (txtMessageBody.Text.Trim().Length > 160)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLenSMSCntBeGreater"));
					txtMessageBody.Focus();
					return false;
				}
				return true;
			}
			if (StrEMails.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailAddValidation"));
				txtCustomerName.Focus();
				return false;
			}
			if (txtSubject.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSubjectValidatin"));
				txtSubject.Focus();
				return false;
			}
			if (txtMessageBody.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageDescValidation"));
				txtMessageBody.Focus();
				return false;
			}
			if (txtFile.Text.Trim().Length <= 0 || File.Exists(txtFile.Text))
			{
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtFile.Text = string.Empty;
			txtSubject.Text = string.Empty;
			txtMessageBody.Text = null;
			txtPurchaseFrom.Text = string.Empty;
			txtPurchaseTo.Text = string.Empty;
			dtpPurchaseFrom.Value = DateTime.Now;
			dtpPurchaseTo.Value = DateTime.Now;
			dtpPurchaseFrom.Checked = false;
			dtpPurchaseTo.Checked = false;
			txtCustomerName.Text = string.Empty;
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	public void BuildMobile()
	{
		StrMobile = string.Empty;
		GridEXRow[] checkedRows = grdHelp.GetCheckedRows();
		foreach (GridEXRow gridEXRow in checkedRows)
		{
			string text = gridEXRow.Cells[5].Text.ToString();
			text = Conversions.ToString(Interaction.IIf(text.ToString().Length > 0, Strings.Replace(Strings.Replace(text, ".", ""), " ", ""), string.Empty));
			text = Strings.Mid(text, 2);
			if ((text.ToString().Length > 0 && Regex.IsMatch(text, "^\\(?\\d{3}\\)?[\\s\\-]?\\d{3}\\-?\\d{4}$")) ? true : false)
			{
				StrMobile = StrMobile + gridEXRow.Cells[5].Text + "; ";
			}
		}
	}

	public void BuildEmail()
	{
		StrEMails = string.Empty;
		GridEXRow[] checkedRows = grdHelp.GetCheckedRows();
		foreach (GridEXRow gridEXRow in checkedRows)
		{
			if (Regex.IsMatch(gridEXRow.Cells[4].Text, "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$"))
			{
				StrEMails = StrEMails + gridEXRow.Cells[4].Text + "; ";
			}
		}
	}

	public void GetRecords(string Condition = "")
	{
		try
		{
			string text = "Where 1 = 1 ";
			string value = "GROUP BY tblMemberInfo.member_id, tblDefShops.shop_name,tblMemberInfo.member_name,tblMemberInfo.member_no, tblMemberInfo.email, tblMemberInfo.phone_Mobile, tblMemberInfo.Cust_Address,tblMemberInfo.city_ID , tblMemberInfo.City_Area_ID ";
			if (dtpPurchaseFrom.Checked & dtpPurchaseTo.Checked)
			{
				text = text + " AND tblSales.sale_date >= '" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "'AND tblSales.sale_date <= '" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "' ";
			}
			else if (dtpPurchaseFrom.Checked & !dtpPurchaseTo.Checked)
			{
				text = text + " AND tblSales.sale_date >= '" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "'";
			}
			else if (dtpPurchaseTo.Checked & !dtpPurchaseFrom.Checked)
			{
				text = text + " AND tblSales.sale_date <= '" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "' ";
			}
			if ((Operators.CompareString(Strings.Trim(txtPurchaseFrom.Text.ToString()), string.Empty, TextCompare: false) != 0) & (Operators.CompareString(Strings.Trim(txtPurchaseTo.Text.ToString()), string.Empty, TextCompare: false) != 0))
			{
				text = text + " AND tblSales.NT_amount BETWEEN '" + txtPurchaseFrom.Text + "' AND '" + txtPurchaseTo.Text + "' ";
			}
			else if (Operators.CompareString(Strings.Trim(txtPurchaseFrom.Text.ToString()), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSales.NT_amount >= '" + txtPurchaseFrom.Text + "' ";
			}
			else if (Operators.CompareString(Strings.Trim(txtPurchaseTo.Text.ToString()), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSales.NT_amount <= '" + txtPurchaseTo.Text + "' ";
			}
			if (Operators.CompareString(Condition, "Filter Only", TextCompare: false) != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT tblMemberInfo.member_name As [Contact Name], convert(varchar, tblMemberInfo.member_id) As [Member ID],  convert(varchar, tblMemberInfo.member_no) As [Member No], isnull(tblMemberInfo.email, 'N/A') As [E Mail] ,isnull(tblMemberInfo.phone_Mobile , 'N/A') As [Mobile], isnull(tblMemberInfo.Cust_Address, 'N/A') As [Address] , tblDefShops.shop_name as [Shop Name] , tblMemberInfo.City_ID as [City ID] , tblMemberInfo.City_Area_ID as [Area ID] FROM tblMemberInfo inner join tblSales on tblMemberInfo.member_id = tblSales.member_id inner join tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id ");
				stringBuilder.AppendLine(text);
				if (optExpired.Checked && stringBuilder.ToString().Trim().Length > 0)
				{
					stringBuilder.AppendLine(" and tblMemberInfo.expiry_date < GETDATE() ");
				}
				if (optTerminated.Checked && stringBuilder.ToString().Trim().Length > 0)
				{
					stringBuilder.AppendLine(" and tblMemberInfo.end_date IS Not NULL ");
				}
				if (optActive.Checked && stringBuilder.ToString().Trim().Length > 0)
				{
					stringBuilder.AppendLine(" and tblMemberInfo.expiry_date > GETDATE() AND tblMemberInfo.end_date IS NULL ");
				}
				stringBuilder.AppendLine(value);
				Dt = new DALReports().GetDataTable(stringBuilder.ToString());
				Dt.TableName = "DTable";
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendLine(" ");
			if (txtCustomerName.Text.Trim().Length > 0)
			{
				if (stringBuilder2.ToString().Trim().Length > 0)
				{
					stringBuilder2.AppendLine(" and ");
				}
				stringBuilder2.AppendLine(" [Contact Name] like '%" + txtCustomerName.Text.Trim() + "%' ");
			}
			grdHelp.DataSource = null;
			grdHelp.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(Dt, stringBuilder2.ToString());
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
		if (grdHelp.GetRow().RowType == RowType.Record)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Tag = null;
			Close();
		}
		else if (e.KeyCode == Keys.Return)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.GetRow().RowType == RowType.TotalRow && grdHelp.RowCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
			{
				grdHelp.MoveLast();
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

	private void btnSendEMail_Click(object sender, EventArgs e)
	{
		try
		{
			BuildEmail();
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceSendEmail"), MessageBoxDefaultButton.Button1);
				Cursor = Cursors.WaitCursor;
				if (dialogResult == DialogResult.Yes)
				{
					global::Utility.Utility.SendMail(global::Utility.Utility.MailSender, "", StrEMails, txtSubject.Text, txtMessageBody.Text, Conversions.ToString(Interaction.IIf(txtFile.Text.Trim().Length > 0, txtFile.Text.Trim(), "")), IS_HTMLFormat: false);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailSentSucc"));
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
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnOutlookEditor_Click(object sender, EventArgs e)
	{
		try
		{
			ReportAlertsDal reportAlertsDal = new ReportAlertsDal();
			if (reportAlertsDal.SendLogMessages())
			{
				ModUtlGlobalFunctions.ShowInformationMessage("gMsgMessageSendingComplete");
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

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.ShowDialog();
	}

	private void OpenFileDialog1_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			if (File.Exists(OpenFileDialog1.FileName))
			{
				txtFile.Text = OpenFileDialog1.FileName;
			}
			else
			{
				txtFile.Text = string.Empty;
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

	private void btnSendSMS_Click(object sender, EventArgs e)
	{
		try
		{
			BuildMobile();
			if (IsValidate(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				SMSProgressBar sMSProgressBar = new SMSProgressBar();
				sMSProgressBar.Str_MobileNos = StrMobile;
				sMSProgressBar.str_MessageText = txtMessageBody.Text.Trim();
				ModUtlGlobalFunctions.ApplyStyleSheet(sMSProgressBar, sMSProgressBar.Name);
				sMSProgressBar.ShowDialog();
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

	private void txtMessageBody_TextChanged(object sender, EventArgs e)
	{
		Label1.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length);
	}

	private void lstCities_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (Operators.CompareString(lstCities.SelectedIDs, string.Empty, TextCompare: false) == 0)
			{
				lstArea.ListItem.DataSource = null;
				return;
			}
			lstArea.ListItem.DisplayMember = "Area Name";
			lstArea.ListItem.ValueMember = "Area ID";
			DataTable dataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()]).Copy(), "[City ID] in (" + lstCities.SelectedIDs + ")").ToTable();
			if (dataTable.Rows.Count > 0 && Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Area Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstArea.ListItem.DataSource = dataTable;
			lstArea.DeSelect();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstArea_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog2.DefaultExt = ".xls";
			OpenFileDialog2.Filter = "Excel Files|*.xls|Text Files (*.CSV,*.txt)|*.CSV;*.txt";
			OpenFileDialog2.FileName = "";
			if (OpenFileDialog2.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog2.FilterIndex == 1)
				{
					proReadExcelFile();
				}
				else
				{
					proReadCSVFile();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadEmailFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog2.DefaultExt = ".xls";
			OpenFileDialog2.Filter = "Excel Files|*.xls|Text Files (*.CSV,*.txt)|*.CSV;*.txt";
			OpenFileDialog2.FileName = "";
			if (OpenFileDialog2.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog2.FilterIndex == 1)
				{
					proReadExcelFile("Email");
				}
				else
				{
					proReadCSVFile("E Mail");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void proReadExcelFile(string Condition = "Mobile")
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog2.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog2.FileName = Strings.Mid(OpenFileDialog2.FileName, 1, checked(Strings.InStr(1, OpenFileDialog2.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Operators.CompareString(Strings.Trim(OpenFileDialog2.FileName), "", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(OpenFileDialog2.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog2.FileName;
				empty = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"";
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				if (Operators.CompareString(Condition, "Email", TextCompare: false) == 0)
				{
					dataTable.Columns[0].ColumnName = "E Mail";
				}
				else
				{
					dataTable.Columns[0].ColumnName = "Mobile";
				}
				grdHelp.DataSource = dataTable;
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSourceFileFormat"));
			btnLoadFile_Click(null, null);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	public void proReadCSVFile(string Condition = "Mobile")
	{
		checked
		{
			try
			{
				string[] array = File.ReadAllLines(OpenFileDialog2.FileName);
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable("Product");
				DataColumn dataColumn = new DataColumn(Condition, typeof(string));
				dataTable.Columns.Add(Condition);
				int num = array.Length - 1;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					string[] array2 = array[num2].Split(',');
					if ((Operators.CompareString(array2[0].ToString(), ",", TextCompare: false) != 0) & (Operators.CompareString(array2[0].ToString(), string.Empty, TextCompare: false) != 0))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[Condition] = array2[0].ToString();
						dataTable.Rows.Add(dataRow);
					}
					Application.DoEvents();
					num2++;
				}
				grdHelp.DataSource = dataTable;
				ApplyGridSettings();
				Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("At the First row of file, must define header (e.g Mobile # or E Mail).");
		stringBuilder.AppendLine("From the second row, define mobile numbers or EMail Addresses.");
		stringBuilder.AppendLine("Per row one mobile number or EMail Address.");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X - 140), 140);
		Help.ShowPopup(button, caption, location);
	}

	private void txtCustomerName_TextChanged(object sender, EventArgs e)
	{
		if (Dt != null)
		{
			GetRecords("Filter Only");
		}
	}

	private void frmCustomerMesseging_KeyDown(object sender, KeyEventArgs e)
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
					ReSetControls();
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

	private void txtPurchaseFrom_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtPurchaseFrom.Text.Trim()))
			{
				txtPurchaseFrom.Text = "";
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

	private void txtPurchaseTo_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtPurchaseTo.Text.Trim()))
			{
				txtPurchaseTo.Text = "";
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			GetRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPurchaseFrom_Leave(object sender, EventArgs e)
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

	private void txtPurchaseTo_Leave(object sender, EventArgs e)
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
