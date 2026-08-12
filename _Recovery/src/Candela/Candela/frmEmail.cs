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
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SMSUtility;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmEmail : Form, IGeneral
{
	public enum EnumGridHelp
	{
		selector,
		CustomerName,
		CustomerNo,
		ContactType,
		EMail,
		Mobile,
		Address,
		CityID,
		AreaID,
		ShopID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabEmail")]
	private TabControl _tabEmail;

	[AccessedThroughProperty("TabPgEmail")]
	private TabPage _TabPgEmail;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtMessageBody")]
	private RichTextBox _txtMessageBody;

	[AccessedThroughProperty("btnSendEMail")]
	private Button _btnSendEMail;

	[AccessedThroughProperty("btnOutlookEditor")]
	private Button _btnOutlookEditor;

	[AccessedThroughProperty("btnSendSMS")]
	private Button _btnSendSMS;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtFile")]
	private TextBox _txtFile;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnLoadMobileFile")]
	private Button _btnLoadMobileFile;

	[AccessedThroughProperty("OpenFileDialog2")]
	private OpenFileDialog _OpenFileDialog2;

	[AccessedThroughProperty("btnLoadEmailFile")]
	private Button _btnLoadEmailFile;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("btnSMSBalance")]
	private Button _btnSMSBalance;

	[AccessedThroughProperty("txtSMSBalance")]
	private TextBox _txtSMSBalance;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grpLanguage")]
	private GroupBox _grpLanguage;

	[AccessedThroughProperty("optUrdu")]
	private RadioButton _optUrdu;

	[AccessedThroughProperty("optEnglish")]
	private RadioButton _optEnglish;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("rdoCustHavingCellNo")]
	private RadioButton _rdoCustHavingCellNo;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optActive")]
	private RadioButton _optActive;

	[AccessedThroughProperty("optExpired")]
	private RadioButton _optExpired;

	[AccessedThroughProperty("optTerminated")]
	private RadioButton _optTerminated;

	[AccessedThroughProperty("rdoAll")]
	private RadioButton _rdoAll;

	[AccessedThroughProperty("lstShop")]
	private uiListControl _lstShop;

	[AccessedThroughProperty("lstArea")]
	private uiListControl _lstArea;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("dtpAnniversryDate")]
	private DateTimePicker _dtpAnniversryDate;

	[AccessedThroughProperty("dtpDOB")]
	private DateTimePicker _dtpDOB;

	[AccessedThroughProperty("lstCities")]
	private uiListControl _lstCities;

	[AccessedThroughProperty("cboCustomerGroup")]
	private ComboBox _cboCustomerGroup;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("cboCustomerType")]
	private ComboBox _cboCustomerType;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cboGender")]
	private ComboBox _cboGender;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("grpPackage")]
	private GroupBox _grpPackage;

	[AccessedThroughProperty("btnCheckExpiry")]
	private Button _btnCheckExpiry;

	[AccessedThroughProperty("txtCreditExpiry")]
	private TextBox _txtCreditExpiry;

	[AccessedThroughProperty("lblCreditExpiry")]
	private Label _lblCreditExpiry;

	[AccessedThroughProperty("grpCustomer")]
	private GroupBox _grpCustomer;

	private ClassSMS SMSCls;

	private NameValueCollection mobjControlList;

	private string strTotalRecords;

	private DataTable Dt;

	private string StrEMails;

	private int DuplicateNumberCounter;

	private string StrMobile;

	private int count;

	private string[] numbers;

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
			EventHandler value2 = tabEmail_SelectedIndexChanged;
			if (_tabEmail != null)
			{
				_tabEmail.SelectedIndexChanged -= value2;
			}
			_tabEmail = value;
			if (_tabEmail != null)
			{
				_tabEmail.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnSMSBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSMSBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSMSBalance_Click;
			if (_btnSMSBalance != null)
			{
				_btnSMSBalance.Click -= value2;
			}
			_btnSMSBalance = value;
			if (_btnSMSBalance != null)
			{
				_btnSMSBalance.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSMSBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSMSBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSMSBalance = value;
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

	internal virtual GroupBox grpLanguage
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLanguage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLanguage = value;
		}
	}

	internal virtual RadioButton optUrdu
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUrdu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optUrdu = value;
		}
	}

	internal virtual RadioButton optEnglish
	{
		[DebuggerNonUserCode]
		get
		{
			return _optEnglish;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optEnglish_CheckedChanged;
			if (_optEnglish != null)
			{
				_optEnglish.CheckedChanged -= value2;
			}
			_optEnglish = value;
			if (_optEnglish != null)
			{
				_optEnglish.CheckedChanged += value2;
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= value2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += value2;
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

	internal virtual RadioButton rdoCustHavingCellNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCustHavingCellNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCustHavingCellNo = value;
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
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
			_optActive = value;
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
			_optExpired = value;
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
			_optTerminated = value;
		}
	}

	internal virtual RadioButton rdoAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAll = value;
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
			_lstShop = value;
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
			_lstArea = value;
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

	internal virtual DateTimePicker dtpAnniversryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAnniversryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAnniversryDate = value;
		}
	}

	internal virtual DateTimePicker dtpDOB
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDOB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDOB = value;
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

	internal virtual ComboBox cboCustomerGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCustomerGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCustomerGroup = value;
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

	internal virtual ComboBox cboCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCustomerType = value;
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

	internal virtual ComboBox cboGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboGender = value;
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

	internal virtual GroupBox grpPackage
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPackage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPackage = value;
		}
	}

	internal virtual Button btnCheckExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckExpiry_Click;
			if (_btnCheckExpiry != null)
			{
				_btnCheckExpiry.Click -= value2;
			}
			_btnCheckExpiry = value;
			if (_btnCheckExpiry != null)
			{
				_btnCheckExpiry.Click += value2;
			}
		}
	}

	internal virtual TextBox txtCreditExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditExpiry = value;
		}
	}

	internal virtual Label lblCreditExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditExpiry = value;
		}
	}

	internal virtual GroupBox grpCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomer = value;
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

	public frmEmail()
	{
		base.Load += frmCustomerHelp_Load;
		base.FormClosing += frmEmail_FormClosing;
		base.KeyDown += frmEmail_KeyDown;
		base.Resize += frmEmail_Resize;
		__ENCAddToList(this);
		SMSCls = new ClassSMS();
		strTotalRecords = string.Empty;
		DuplicateNumberCounter = 0;
		count = 0;
		numbers = new string[0];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmEmail));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.tabEmail = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grpCustomer = new System.Windows.Forms.GroupBox();
		this.cboCustomerGroup = new System.Windows.Forms.ComboBox();
		this.cboGender = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.cboCustomerType = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.dtpAnniversryDate = new System.Windows.Forms.DateTimePicker();
		this.dtpDOB = new System.Windows.Forms.DateTimePicker();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optActive = new System.Windows.Forms.RadioButton();
		this.optExpired = new System.Windows.Forms.RadioButton();
		this.optTerminated = new System.Windows.Forms.RadioButton();
		this.rdoAll = new System.Windows.Forms.RadioButton();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.rdoCustHavingCellNo = new System.Windows.Forms.RadioButton();
		this.RadioButton4 = new System.Windows.Forms.RadioButton();
		this.Label4 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.TabPgEmail = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grpPackage = new System.Windows.Forms.GroupBox();
		this.btnCheckExpiry = new System.Windows.Forms.Button();
		this.txtCreditExpiry = new System.Windows.Forms.TextBox();
		this.lblCreditExpiry = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.btnSMSBalance = new System.Windows.Forms.Button();
		this.txtSMSBalance = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.grpLanguage = new System.Windows.Forms.GroupBox();
		this.optUrdu = new System.Windows.Forms.RadioButton();
		this.optEnglish = new System.Windows.Forms.RadioButton();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.btnLoadMobileFile = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLoadEmailFile = new System.Windows.Forms.Button();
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
		this.TabPage1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.grpCustomer.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.TabPgEmail.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpPackage.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.grpLanguage.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabEmail.Controls.Add(this.TabPage1);
		this.tabEmail.Controls.Add(this.TabPgEmail);
		System.Windows.Forms.TabControl tabControl = this.tabEmail;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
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
		this.tabEmail.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 530);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.grpCustomer);
		this.GroupBox10.Controls.Add(this.Label4);
		this.GroupBox10.Controls.Add(this.ComboBox1);
		this.GroupBox10.Controls.Add(this.btnSearch);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox10;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox10;
		size = new System.Drawing.Size(1008, 509);
		groupBox2.Size = size;
		this.GroupBox10.TabIndex = 0;
		this.GroupBox10.TabStop = false;
		this.grpCustomer.Controls.Add(this.cboCustomerGroup);
		this.grpCustomer.Controls.Add(this.cboGender);
		this.grpCustomer.Controls.Add(this.Label5);
		this.grpCustomer.Controls.Add(this.Label9);
		this.grpCustomer.Controls.Add(this.lstShop);
		this.grpCustomer.Controls.Add(this.cboCustomerType);
		this.grpCustomer.Controls.Add(this.lstArea);
		this.grpCustomer.Controls.Add(this.Label8);
		this.grpCustomer.Controls.Add(this.lstCities);
		this.grpCustomer.Controls.Add(this.GroupBox13);
		this.grpCustomer.Controls.Add(this.GroupBox12);
		this.grpCustomer.Controls.Add(this.GroupBox11);
		System.Windows.Forms.GroupBox groupBox3 = this.grpCustomer;
		location = new System.Drawing.Point(15, 65);
		groupBox3.Location = location;
		this.grpCustomer.Name = "grpCustomer";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCustomer;
		size = new System.Drawing.Size(987, 386);
		groupBox4.Size = size;
		this.grpCustomer.TabIndex = 15;
		this.grpCustomer.TabStop = false;
		this.grpCustomer.Text = "Filter Customer";
		this.cboCustomerGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerGroup.FormattingEnabled = true;
		this.cboCustomerGroup.Items.AddRange(new object[3] { "All", "Customers", "Vendors" });
		System.Windows.Forms.ComboBox comboBox = this.cboCustomerGroup;
		location = new System.Drawing.Point(321, 31);
		comboBox.Location = location;
		this.cboCustomerGroup.Name = "cboCustomerGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cboCustomerGroup;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cboCustomerGroup.TabIndex = 7;
		this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboGender.FormattingEnabled = true;
		this.cboGender.Items.AddRange(new object[3] { "---Select---", "Female", "Male" });
		System.Windows.Forms.ComboBox comboBox3 = this.cboGender;
		location = new System.Drawing.Point(108, 65);
		comboBox3.Location = location;
		this.cboGender.Name = "cboGender";
		System.Windows.Forms.ComboBox comboBox4 = this.cboGender;
		size = new System.Drawing.Size(102, 21);
		comboBox4.Size = size;
		this.cboGender.TabIndex = 5;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(23, 34);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(78, 13);
		label2.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Customer Type";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(23, 65);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(42, 13);
		label4.Size = size;
		this.Label9.TabIndex = 4;
		this.Label9.Text = "Gender";
		this.cboCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerType.FormattingEnabled = true;
		this.cboCustomerType.Items.AddRange(new object[3] { "All", "Customers", "Vendors" });
		System.Windows.Forms.ComboBox comboBox5 = this.cboCustomerType;
		location = new System.Drawing.Point(108, 31);
		comboBox5.Location = location;
		this.cboCustomerType.Name = "cboCustomerType";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCustomerType;
		size = new System.Drawing.Size(102, 21);
		comboBox6.Size = size;
		this.cboCustomerType.TabIndex = 3;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label8;
		location = new System.Drawing.Point(230, 34);
		label5.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label6 = this.Label8;
		size = new System.Drawing.Size(83, 13);
		label6.Size = size;
		this.Label8.TabIndex = 6;
		this.Label8.Text = "Customer Group";
		this.GroupBox13.Controls.Add(this.Label6);
		this.GroupBox13.Controls.Add(this.Label7);
		this.GroupBox13.Controls.Add(this.dtpAnniversryDate);
		this.GroupBox13.Controls.Add(this.dtpDOB);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox13;
		location = new System.Drawing.Point(6, 102);
		groupBox5.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox13;
		size = new System.Drawing.Size(214, 94);
		groupBox6.Size = size;
		this.GroupBox13.TabIndex = 8;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "Date Criteria";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(6, 54);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(85, 13);
		label8.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Aniversery Date:";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(6, 21);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(57, 13);
		label10.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Birth Date:";
		this.dtpAnniversryDate.Checked = false;
		this.dtpAnniversryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpAnniversryDate;
		location = new System.Drawing.Point(103, 50);
		dateTimePicker.Location = location;
		this.dtpAnniversryDate.Name = "dtpAnniversryDate";
		this.dtpAnniversryDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpAnniversryDate;
		size = new System.Drawing.Size(101, 20);
		dateTimePicker2.Size = size;
		this.dtpAnniversryDate.TabIndex = 3;
		this.dtpDOB.Checked = false;
		this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpDOB;
		location = new System.Drawing.Point(103, 17);
		dateTimePicker3.Location = location;
		this.dtpDOB.Name = "dtpDOB";
		this.dtpDOB.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpDOB;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker4.Size = size;
		this.dtpDOB.TabIndex = 1;
		this.GroupBox12.Controls.Add(this.optActive);
		this.GroupBox12.Controls.Add(this.optExpired);
		this.GroupBox12.Controls.Add(this.optTerminated);
		this.GroupBox12.Controls.Add(this.rdoAll);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox12;
		location = new System.Drawing.Point(227, 102);
		groupBox7.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox12;
		size = new System.Drawing.Size(119, 97);
		groupBox8.Size = size;
		this.GroupBox12.TabIndex = 9;
		this.GroupBox12.TabStop = false;
		this.optActive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optActive;
		location = new System.Drawing.Point(6, 78);
		radioButton.Location = location;
		this.optActive.Name = "optActive";
		System.Windows.Forms.RadioButton radioButton2 = this.optActive;
		size = new System.Drawing.Size(55, 17);
		radioButton2.Size = size;
		this.optActive.TabIndex = 3;
		this.optActive.TabStop = true;
		this.optActive.Text = "Active";
		this.optActive.UseVisualStyleBackColor = true;
		this.optExpired.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optExpired;
		location = new System.Drawing.Point(6, 55);
		radioButton3.Location = location;
		this.optExpired.Name = "optExpired";
		System.Windows.Forms.RadioButton radioButton4 = this.optExpired;
		size = new System.Drawing.Size(60, 17);
		radioButton4.Size = size;
		this.optExpired.TabIndex = 2;
		this.optExpired.TabStop = true;
		this.optExpired.Text = "Expired";
		this.optExpired.UseVisualStyleBackColor = true;
		this.optTerminated.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optTerminated;
		location = new System.Drawing.Point(6, 32);
		radioButton5.Location = location;
		this.optTerminated.Name = "optTerminated";
		System.Windows.Forms.RadioButton radioButton6 = this.optTerminated;
		size = new System.Drawing.Size(78, 17);
		radioButton6.Size = size;
		this.optTerminated.TabIndex = 1;
		this.optTerminated.TabStop = true;
		this.optTerminated.Text = "Terminated";
		this.optTerminated.UseVisualStyleBackColor = true;
		this.rdoAll.AutoSize = true;
		this.rdoAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoAll;
		location = new System.Drawing.Point(6, 9);
		radioButton7.Location = location;
		this.rdoAll.Name = "rdoAll";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoAll;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rdoAll.TabIndex = 0;
		this.rdoAll.TabStop = true;
		this.rdoAll.Text = "All";
		this.rdoAll.UseVisualStyleBackColor = true;
		this.GroupBox11.Controls.Add(this.rdoCustHavingCellNo);
		this.GroupBox11.Controls.Add(this.RadioButton4);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox11;
		location = new System.Drawing.Point(354, 103);
		groupBox9.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox11;
		size = new System.Drawing.Size(125, 95);
		groupBox10.Size = size;
		this.GroupBox11.TabIndex = 10;
		this.GroupBox11.TabStop = false;
		this.rdoCustHavingCellNo.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoCustHavingCellNo;
		location = new System.Drawing.Point(9, 39);
		radioButton9.Location = location;
		this.rdoCustHavingCellNo.Name = "rdoCustHavingCellNo";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoCustHavingCellNo;
		size = new System.Drawing.Size(113, 17);
		radioButton10.Size = size;
		this.rdoCustHavingCellNo.TabIndex = 1;
		this.rdoCustHavingCellNo.TabStop = true;
		this.rdoCustHavingCellNo.Text = "Having Mobile No.";
		this.rdoCustHavingCellNo.UseVisualStyleBackColor = true;
		this.RadioButton4.AutoSize = true;
		this.RadioButton4.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.RadioButton4;
		location = new System.Drawing.Point(9, 16);
		radioButton11.Location = location;
		this.RadioButton4.Name = "RadioButton4";
		System.Windows.Forms.RadioButton radioButton12 = this.RadioButton4;
		size = new System.Drawing.Size(88, 17);
		radioButton12.Size = size;
		this.RadioButton4.TabIndex = 0;
		this.RadioButton4.TabStop = true;
		this.RadioButton4.Text = "All Customers";
		this.RadioButton4.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(25, 24);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Criteria";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[3] { "All", "Customers", "Vendors" });
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox1;
		location = new System.Drawing.Point(91, 19);
		comboBox7.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox1;
		size = new System.Drawing.Size(102, 21);
		comboBox8.Size = size;
		this.ComboBox1.TabIndex = 1;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(209, 19);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 14;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.TabPgEmail.Controls.Add(this.GroupBox6);
		this.TabPgEmail.Controls.Add(this.Label2);
		this.TabPgEmail.Controls.Add(this.Label1);
		this.TabPgEmail.Controls.Add(this.GroupBox3);
		this.TabPgEmail.Controls.Add(this.GroupBox2);
		this.TabPgEmail.Controls.Add(this.btnSendSMS);
		this.TabPgEmail.Controls.Add(this.btnSendEMail);
		this.TabPgEmail.Controls.Add(this.btnOutlookEditor);
		this.TabPgEmail.Controls.Add(this.GroupBox1);
		this.TabPgEmail.Controls.Add(this.grdHelp);
		this.TabPgEmail.Controls.Add(this.txtCustomerName);
		this.TabPgEmail.Controls.Add(this.UiCtrlGridBar1);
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
		this.GroupBox6.Controls.Add(this.grpPackage);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.Controls.Add(this.grpLanguage);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(8, 7);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(650, 170);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "SMS Configuration";
		this.grpPackage.Controls.Add(this.btnCheckExpiry);
		this.grpPackage.Controls.Add(this.txtCreditExpiry);
		this.grpPackage.Controls.Add(this.lblCreditExpiry);
		System.Windows.Forms.GroupBox groupBox13 = this.grpPackage;
		location = new System.Drawing.Point(391, 14);
		groupBox13.Location = location;
		this.grpPackage.Name = "grpPackage";
		System.Windows.Forms.GroupBox groupBox14 = this.grpPackage;
		size = new System.Drawing.Size(248, 84);
		groupBox14.Size = size;
		this.grpPackage.TabIndex = 13;
		this.grpPackage.TabStop = false;
		this.grpPackage.Text = "Package Expiry Information";
		System.Windows.Forms.Button button3 = this.btnCheckExpiry;
		location = new System.Drawing.Point(120, 51);
		button3.Location = location;
		this.btnCheckExpiry.Name = "btnCheckExpiry";
		System.Windows.Forms.Button button4 = this.btnCheckExpiry;
		size = new System.Drawing.Size(117, 23);
		button4.Size = size;
		this.btnCheckExpiry.TabIndex = 12;
		this.btnCheckExpiry.TabStop = false;
		this.btnCheckExpiry.Text = "Check";
		this.btnCheckExpiry.UseVisualStyleBackColor = true;
		this.txtCreditExpiry.BackColor = System.Drawing.Color.Gainsboro;
		System.Windows.Forms.TextBox textBox = this.txtCreditExpiry;
		location = new System.Drawing.Point(120, 23);
		textBox.Location = location;
		this.txtCreditExpiry.Name = "txtCreditExpiry";
		System.Windows.Forms.TextBox textBox2 = this.txtCreditExpiry;
		size = new System.Drawing.Size(117, 20);
		textBox2.Size = size;
		this.txtCreditExpiry.TabIndex = 11;
		this.lblCreditExpiry.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblCreditExpiry;
		location = new System.Drawing.Point(6, 25);
		label13.Location = location;
		this.lblCreditExpiry.Name = "lblCreditExpiry";
		System.Windows.Forms.Label label14 = this.lblCreditExpiry;
		size = new System.Drawing.Size(94, 13);
		label14.Size = size;
		this.lblCreditExpiry.TabIndex = 10;
		this.lblCreditExpiry.Text = "Credit Expiry Date:";
		this.GroupBox7.Controls.Add(this.btnSMSBalance);
		this.GroupBox7.Controls.Add(this.txtSMSBalance);
		this.GroupBox7.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(135, 14);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(248, 83);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 12;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Balance Inquiry";
		System.Windows.Forms.Button button5 = this.btnSMSBalance;
		location = new System.Drawing.Point(120, 50);
		button5.Location = location;
		this.btnSMSBalance.Name = "btnSMSBalance";
		System.Windows.Forms.Button button6 = this.btnSMSBalance;
		size = new System.Drawing.Size(117, 23);
		button6.Size = size;
		this.btnSMSBalance.TabIndex = 12;
		this.btnSMSBalance.TabStop = false;
		this.btnSMSBalance.Text = "Current Balance";
		this.btnSMSBalance.UseVisualStyleBackColor = true;
		this.txtSMSBalance.BackColor = System.Drawing.Color.Gainsboro;
		System.Windows.Forms.TextBox textBox3 = this.txtSMSBalance;
		location = new System.Drawing.Point(120, 22);
		textBox3.Location = location;
		this.txtSMSBalance.Name = "txtSMSBalance";
		System.Windows.Forms.TextBox textBox4 = this.txtSMSBalance;
		size = new System.Drawing.Size(117, 20);
		textBox4.Size = size;
		this.txtSMSBalance.TabIndex = 11;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(6, 24);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(112, 13);
		label16.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "Current SMS Balance:";
		this.grpLanguage.Controls.Add(this.optUrdu);
		this.grpLanguage.Controls.Add(this.optEnglish);
		System.Windows.Forms.GroupBox groupBox17 = this.grpLanguage;
		location = new System.Drawing.Point(7, 13);
		groupBox17.Location = location;
		this.grpLanguage.Name = "grpLanguage";
		System.Windows.Forms.GroupBox groupBox18 = this.grpLanguage;
		size = new System.Drawing.Size(121, 85);
		groupBox18.Size = size;
		this.grpLanguage.TabIndex = 11;
		this.grpLanguage.TabStop = false;
		this.grpLanguage.Text = "Language for SMS";
		this.optUrdu.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optUrdu;
		location = new System.Drawing.Point(20, 56);
		radioButton13.Location = location;
		this.optUrdu.Name = "optUrdu";
		System.Windows.Forms.RadioButton radioButton14 = this.optUrdu;
		size = new System.Drawing.Size(48, 17);
		radioButton14.Size = size;
		this.optUrdu.TabIndex = 6;
		this.optUrdu.Text = "Urdu";
		this.optUrdu.UseVisualStyleBackColor = true;
		this.optEnglish.AutoSize = true;
		this.optEnglish.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optEnglish;
		location = new System.Drawing.Point(20, 26);
		radioButton15.Location = location;
		this.optEnglish.Name = "optEnglish";
		System.Windows.Forms.RadioButton radioButton16 = this.optEnglish;
		size = new System.Drawing.Size(59, 17);
		radioButton16.Size = size;
		this.optEnglish.TabIndex = 5;
		this.optEnglish.TabStop = true;
		this.optEnglish.Text = "English";
		this.optEnglish.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(509, 434);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(39, 13);
		label18.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Label2";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(776, 384);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label20.Size = size;
		this.Label1.TabIndex = 7;
		this.GroupBox3.Controls.Add(this.btnBrowse);
		this.GroupBox3.Controls.Add(this.txtFile);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox3;
		location = new System.Drawing.Point(743, 409);
		groupBox19.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox3;
		size = new System.Drawing.Size(265, 42);
		groupBox20.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Attach File";
		System.Windows.Forms.Button button7 = this.btnBrowse;
		location = new System.Drawing.Point(236, 14);
		button7.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button8 = this.btnBrowse;
		size = new System.Drawing.Size(25, 23);
		button8.Size = size;
		this.btnBrowse.TabIndex = 0;
		this.btnBrowse.Text = "...";
		this.btnBrowse.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtFile;
		location = new System.Drawing.Point(4, 16);
		textBox5.Location = location;
		this.txtFile.Name = "txtFile";
		this.txtFile.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtFile;
		size = new System.Drawing.Size(226, 20);
		textBox6.Size = size;
		this.txtFile.TabIndex = 0;
		this.txtFile.TabStop = false;
		this.GroupBox2.Controls.Add(this.txtSubject);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox2;
		location = new System.Drawing.Point(8, 391);
		groupBox21.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox2;
		size = new System.Drawing.Size(726, 40);
		groupBox22.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Subject";
		System.Windows.Forms.TextBox textBox7 = this.txtSubject;
		location = new System.Drawing.Point(3, 15);
		textBox7.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox8 = this.txtSubject;
		size = new System.Drawing.Size(718, 20);
		textBox8.Size = size;
		this.txtSubject.TabIndex = 0;
		System.Windows.Forms.Button button9 = this.btnSendSMS;
		location = new System.Drawing.Point(744, 496);
		button9.Location = location;
		this.btnSendSMS.Name = "btnSendSMS";
		System.Windows.Forms.Button button10 = this.btnSendSMS;
		size = new System.Drawing.Size(265, 24);
		button10.Size = size;
		this.btnSendSMS.TabIndex = 6;
		this.btnSendSMS.Text = "Send as Mobile SMS";
		this.btnSendSMS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSendEMail;
		location = new System.Drawing.Point(744, 460);
		button11.Location = location;
		this.btnSendEMail.Name = "btnSendEMail";
		System.Windows.Forms.Button button12 = this.btnSendEMail;
		size = new System.Drawing.Size(264, 24);
		button12.Size = size;
		this.btnSendEMail.TabIndex = 5;
		this.btnSendEMail.Text = "Send as E Mail";
		this.btnSendEMail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnOutlookEditor;
		location = new System.Drawing.Point(810, 330);
		button13.Location = location;
		this.btnOutlookEditor.Name = "btnOutlookEditor";
		System.Windows.Forms.Button button14 = this.btnOutlookEditor;
		size = new System.Drawing.Size(181, 24);
		button14.Size = size;
		this.btnOutlookEditor.TabIndex = 6;
		this.btnOutlookEditor.TabStop = false;
		this.btnOutlookEditor.Text = "Open in Outlook E-Mail Editor";
		this.btnOutlookEditor.UseVisualStyleBackColor = true;
		this.btnOutlookEditor.Visible = false;
		this.GroupBox1.Controls.Add(this.txtMessageBody);
		this.GroupBox1.Controls.Add(this.ToolStrip1);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox1;
		location = new System.Drawing.Point(8, 436);
		groupBox23.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox1;
		size = new System.Drawing.Size(726, 92);
		groupBox24.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Message";
		System.Windows.Forms.RichTextBox richTextBox = this.txtMessageBody;
		location = new System.Drawing.Point(3, 15);
		richTextBox.Location = location;
		this.txtMessageBody.Name = "txtMessageBody";
		System.Windows.Forms.RichTextBox richTextBox2 = this.txtMessageBody;
		size = new System.Drawing.Size(718, 72);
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
		this.grdHelp.AutoEdit = true;
		gridEXLayout.LayoutString = resources.GetString("grdHelp_DesignTimeLayout.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EmptyRows = true;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(11, 208);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(997, 178);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.Tag = "NotSearchScreen";
		System.Windows.Forms.TextBox textBox9 = this.txtCustomerName;
		location = new System.Drawing.Point(9, 183);
		textBox9.Location = location;
		this.txtCustomerName.MaxLength = 100;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox10 = this.txtCustomerName;
		size = new System.Drawing.Size(347, 20);
		textBox10.Size = size;
		this.txtCustomerName.TabIndex = 1;
		System.Windows.Forms.Button button15 = this.btnLoadMobileFile;
		location = new System.Drawing.Point(619, 3);
		button15.Location = location;
		this.btnLoadMobileFile.Name = "btnLoadMobileFile";
		System.Windows.Forms.Button button16 = this.btnLoadMobileFile;
		size = new System.Drawing.Size(161, 44);
		button16.Size = size;
		this.btnLoadMobileFile.TabIndex = 5;
		this.btnLoadMobileFile.Text = "Load Mobile Numbers";
		this.btnLoadMobileFile.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.Button button17 = this.btnLoadEmailFile;
		location = new System.Drawing.Point(786, 3);
		button17.Location = location;
		this.btnLoadEmailFile.Name = "btnLoadEmailFile";
		System.Windows.Forms.Button button18 = this.btnLoadEmailFile;
		size = new System.Drawing.Size(161, 44);
		button18.Size = size;
		this.btnLoadEmailFile.TabIndex = 6;
		this.btnLoadEmailFile.Text = "Load Email Adresses";
		this.btnLoadEmailFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button23.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button24 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button25.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button26 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button27.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button28 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button29.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button30 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button31.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button32 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button33.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button34 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button35.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button36 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button37.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button38 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog2.FileName = "OpenFileDialog1";
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button39 = this.btnHelp;
		location = new System.Drawing.Point(997, -1);
		button39.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button40 = this.btnHelp;
		size = new System.Drawing.Size(23, 23);
		button40.Size = size;
		this.btnHelp.TabIndex = 2;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.lstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShop.BackColor = System.Drawing.Color.Transparent;
		this.lstShop.disableWhenChecked = false;
		this.lstShop.HeadingLabelName = null;
		this.lstShop.HeadingText = "Shops";
		Candela.uiListControl obj3 = this.lstShop;
		location = new System.Drawing.Point(816, 13);
		obj3.Location = location;
		this.lstShop.Name = "lstShop";
		this.lstShop.OnlyActiveShops = true;
		this.lstShop.ShopOwnerID = null;
		this.lstShop.ShowAddNewButton = false;
		this.lstShop.ShowFilterButton = true;
		this.lstShop.ShowInverse = true;
		this.lstShop.ShowMagnifierButton = true;
		this.lstShop.ShowNoCheck = false;
		this.lstShop.ShowResetAllButton = true;
		this.lstShop.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShop;
		size = new System.Drawing.Size(151, 269);
		obj4.Size = size;
		this.lstShop.TabIndex = 13;
		this.lstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = false;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Areas";
		Candela.uiListControl obj5 = this.lstArea;
		location = new System.Drawing.Point(659, 13);
		obj5.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.OnlyActiveShops = false;
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowFilterButton = true;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstArea;
		size = new System.Drawing.Size(151, 269);
		obj6.Size = size;
		this.lstArea.TabIndex = 12;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCities.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCities.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCities.BackColor = System.Drawing.Color.Transparent;
		this.lstCities.disableWhenChecked = false;
		this.lstCities.HeadingLabelName = null;
		this.lstCities.HeadingText = "Cities";
		Candela.uiListControl obj7 = this.lstCities;
		location = new System.Drawing.Point(502, 13);
		obj7.Location = location;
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
		Candela.uiListControl obj8 = this.lstCities;
		size = new System.Drawing.Size(151, 269);
		obj8.Size = size;
		this.lstCities.TabIndex = 11;
		this.lstCities.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(362, 179);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdHelp;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(648, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnHelp);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabEmail);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmail";
		this.Text = "Send a Message";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabEmail.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.grpCustomer.ResumeLayout(false);
		this.grpCustomer.PerformLayout();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.TabPgEmail.ResumeLayout(false);
		this.TabPgEmail.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.grpPackage.ResumeLayout(false);
		this.grpPackage.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.grpLanguage.ResumeLayout(false);
		this.grpLanguage.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		try
		{
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				btnFirst.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnFirst.ImageKey = "First";
				btnNext.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnNext.ImageKey = "Next";
				btnPrevious.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnPrevious.ImageKey = "Previous";
				btnLast.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnLast.ImageKey = "Last";
			}
			else
			{
				btnFirst.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnFirst.ImageKey = "Last";
				btnNext.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnNext.ImageKey = "Previous";
				btnPrevious.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnPrevious.ImageKey = "Next";
				btnLast.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnLast.ImageKey = "First";
			}
			btnNew.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnNew.ImageKey = "New";
			btnSave.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnSave.ImageKey = "Save";
			btnUpdate.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnUpdate.ImageKey = "Update";
			btnCancel.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancel.ImageKey = "Cancel";
			btnDelete.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnDelete.ImageKey = "Delete";
			btnExit.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExit.ImageKey = "Exit";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboCustomerType.ValueMember = "Customer Type ID";
			cboCustomerType.DisplayMember = "Customer Type Name";
			cboCustomerType.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			cboCustomerGroup.ValueMember = "Member Ship Group ID";
			cboCustomerGroup.DisplayMember = "Member Ship Group Name";
			cboCustomerGroup.DataSource = filterDataFromDataTable2;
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
			grdHelp.AllowEdit = InheritableBoolean.True;
			foreach (GridEXColumn column in grdHelp.RootTable.Columns)
			{
				column.AutoSize();
			}
			grdHelp.RootTable.Columns[7].FormatString = "";
			grdHelp.RootTable.Columns[7].Visible = false;
			grdHelp.RootTable.Columns[8].FormatString = "";
			grdHelp.RootTable.Columns[8].Visible = false;
			grdHelp.RootTable.Columns[9].FormatString = "";
			grdHelp.RootTable.Columns[9].Visible = false;
			grdHelp.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdHelp.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdHelp.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdHelp.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdHelp.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdHelp.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdHelp.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdHelp.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdHelp.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdHelp.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdHelp.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtFile.Text = string.Empty;
			txtSubject.Text = string.Empty;
			txtMessageBody.Text = null;
			ComboBox1.SelectedIndex = 0;
			txtCustomerName.Text = string.Empty;
			GetRecords("Filter Only");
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
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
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

	public bool ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "", string StrSingleMobileNo = "")
	{
		try
		{
			if (Operators.CompareString(Condition, "Mobile", TextCompare: false) == 0)
			{
				if (StrMobile.Trim().Length <= 0)
				{
					if (count > 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidMblNum"));
						txtCustomerName.Focus();
						return false;
					}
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
				return true;
			}
			if (Operators.CompareString(Condition, "SingleNo", TextCompare: false) == 0)
			{
				if (StrSingleMobileNo.Trim().Length != 12)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMobNoValidation"));
					return false;
				}
				if (txtMessageBody.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageDescValidation"));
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	public void BuildMobile()
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				StrMobile = string.Empty;
				count = 0;
				DataTable dataTable = null;
				GridEXRow[] checkedRows = grdHelp.GetCheckedRows();
				int num = default(int);
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					num++;
					if (gridEXRow.Cells[5].Text.Length > 0)
					{
						string text = gridEXRow.Cells[5].Text;
						if (text.Length >= 10)
						{
							string text2 = text.Substring(0, 2);
							string text3 = text.Trim().Replace("-", "").Replace(" ", "")
								.Replace(".", "");
							if (Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
							{
								text3 = "92" + text3.Remove(0, 3);
							}
							if ((text3.Length == 11) & (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
							{
								text3 = "92" + text3;
							}
							if ((text3.Length < 12) | (Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
							{
								count++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[1].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
							}
							else if (!StrMobile.Contains(text3))
							{
								StrMobile = StrMobile + text3 + ", ";
							}
						}
						else
						{
							count++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[1].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
						}
					}
					else
					{
						count++;
						WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[1].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public Array BuildMobileForBizSMS()
	{
		checked
		{
			try
			{
				DuplicateNumberCounter = 0;
				object operand = false;
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\DuplicateNumbers.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\DuplicateNumbers.txt");
				}
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				try
				{
					fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\DuplicateNumbers.txt", FileMode.Create, FileAccess.ReadWrite);
					fileStream.Flush();
					fileStream.Close();
					fileStream.Dispose();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					operand = true;
					ProjectData.ClearProjectError();
				}
				StrMobile = string.Empty;
				int num = 0;
				int num2 = 0;
				GridEXRow[] checkedRows = grdHelp.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (num != 500)
					{
						if (gridEXRow.Cells[5].Text.Length <= 0)
						{
							continue;
						}
						string text = gridEXRow.Cells[5].Text;
						if (text.Length >= 10)
						{
							string text2 = text.Substring(0, 2);
							string text3 = text.Trim().Replace("-", "").Replace(" ", "")
								.Replace(".", "");
							if (Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
							{
								text3 = "92" + text3.Remove(0, 3);
							}
							if ((text3.Length == 11) & (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
							{
								text3 = "92" + text3;
							}
							if ((text3.Length < 12) | (Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
							{
								count++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[1].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
							}
							else if (!StrMobile.Contains(text3))
							{
								num++;
								StrMobile = StrMobile + text3 + ", ";
							}
							else if (Conversions.ToBoolean(Operators.NotObject(operand)))
							{
								DuplicateNumberCounter++;
								StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\DuplicateNumbers.txt");
								streamWriter.WriteLine("Name = '" + gridEXRow.Cells[1].Text.Trim() + "'     Number = '" + gridEXRow.Cells[5].Text.Trim() + "'");
								streamWriter.Flush();
								streamWriter.Close();
							}
						}
						else
						{
							count++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[1].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
						}
					}
					else
					{
						numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
						numbers[num2] = StrMobile;
						StrMobile = "";
						num2++;
						num = 0;
					}
				}
				if (num < 500)
				{
					numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
					numbers[num2] = StrMobile;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			Array result = default(Array);
			return result;
		}
	}

	public string BuildMobileForSRV2(string strMobileNo)
	{
		checked
		{
			string result = default(string);
			try
			{
				string text = strMobileNo.Trim().Replace("-", "").Replace(" ", "")
					.Replace(".", "");
				if (Operators.CompareString(text.Substring(0, 1), "+", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if (Operators.CompareString(text.Substring(0, 1), "0", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if (Operators.CompareString(text.Substring(0, 3), "920", TextCompare: false) == 0)
				{
					text = "92" + text.Remove(0, 3);
				}
				if ((text.Length == 11) & (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0))
				{
					text = "92" + text;
				}
				result = text;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public void WriteFile(string path, string CustName, string Moble)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
			streamWriter.WriteLine("Name = '" + CustName + "'     Number = '" + Moble + "'");
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (Operators.CompareString(Condition, "Filter Only", TextCompare: false) != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if ((ComboBox1.SelectedIndex == 0) | (ComboBox1.SelectedIndex == 2))
				{
					stringBuilder.AppendLine(" select tbldefsuppliers.field_name as [Contact Name], tbldefsuppliers.field_code as [Contact Code], 'Vendors' as [Contact Type], tblDefSuppliers.EMail as [E Mail], isnull(tblDefSuppliers.mobile, 'N/A') as [Mobile], isnull(tblDefSuppliers.address,'N/A') as [Address], 0 as [Shop ID] , 0 as [City ID] , 0 as [Area ID] from tblDefSuppliers ");
				}
				if (ComboBox1.SelectedIndex == 0)
				{
					stringBuilder.AppendLine(" union ");
				}
				if ((ComboBox1.SelectedIndex == 0) | (ComboBox1.SelectedIndex == 1))
				{
					stringBuilder.AppendLine(" select tblMemberInfo.member_name as [Contact Name], convert(varchar, member_no) as [Contact Code] , 'Customers' as [Contact Type], isnull(tblMemberInfo.email, 'N/A') as [E Mail] ,isnull(tblMemberInfo.phone_Mobile, 'N/A') as [Mobile], isnull(tblMemberInfo.Cust_Address, 'N/A') as [Address] , Shop_ID as [Shop ID] , City_ID as [City ID] , City_Area_ID as [Area ID] from tblMemberInfo ");
					stringBuilder.AppendLine("Where 1 = 1 ");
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
					if (rdoCustHavingCellNo.Checked && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and tblmemberinfo.phone_mobile <> '' and tblmemberinfo.phone_mobile is not null ");
					}
					if (dtpDOB.Checked && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and CONVERT(varchar, tblmemberinfo.member_DOB , 101)= '" + dtpDOB.Value.ToString("MM/dd/yyyy") + "'  ");
					}
					if (dtpAnniversryDate.Checked && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine("  and CONVERT(varchar, tblmemberinfo.member_anni, 101) = '" + dtpAnniversryDate.Value.ToString("MM/dd/yyyy") + "' ");
					}
					if (lstCities.SelectedIDs.Length > 0 && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and tblmemberinfo.city_id in(" + lstCities.SelectedIDs + ") ");
					}
					if (lstArea.SelectedIDs.Length > 0 && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and tblmemberinfo.city_area_id in(" + lstArea.SelectedIDs + ") ");
					}
					if (lstShop.SelectedIDs.Length > 0 && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and tblmemberinfo.shop_id in (" + lstShop.SelectedIDs + ") ");
					}
					if (Operators.ConditionalCompareObjectGreater(cboCustomerGroup.SelectedValue, 0, TextCompare: false) && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" and tblmemberinfo.group_id = ", cboCustomerGroup.SelectedValue), " ")));
					}
					if (Operators.ConditionalCompareObjectGreater(cboCustomerType.SelectedValue, 0, TextCompare: false) && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" and tblmemberinfo.member_type_id = ", cboCustomerType.SelectedValue), " ")));
					}
					if (cboGender.SelectedIndex > 0 && stringBuilder.ToString().Trim().Length > 0)
					{
						stringBuilder.AppendLine(" and tblmemberinfo.gender = '" + cboGender.Text + "' ");
					}
				}
				if (stringBuilder.ToString().Length > 0)
				{
					Dt = new DALReports().GetDataTable(stringBuilder.ToString());
					Dt.TableName = "DTable";
				}
			}
			grdHelp.DataSource = null;
			if (Dt != null)
			{
				if (Dt.Rows.Count > 0)
				{
					grdHelp.DataSource = Dt;
					ApplyGridSettings();
					tabEmail.SelectedIndex = 1;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecord"));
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

	private void frmEmail_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmEmail_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.N))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Send Message");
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

	private void frmCustomerHelp_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		FillCombos();
		ComboBox1.SelectedIndex = 0;
		cboGender.SelectedIndex = 0;
		txtCustomerName.Text = "";
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS"), "True", TextCompare: false) == 0)
		{
			btnSendSMS.Enabled = true;
		}
		else
		{
			btnSendSMS.Enabled = false;
		}
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		btnOutlookEditor.Visible = false;
		Label2.Text = string.Empty;
		txtSMSBalance.Font = new Font(txtSMSBalance.Font, FontStyle.Bold);
		txtSMSBalance.TextAlign = HorizontalAlignment.Right;
		txtCreditExpiry.Font = new Font(txtCreditExpiry.Font, FontStyle.Bold);
		txtCreditExpiry.TextAlign = HorizontalAlignment.Right;
		try
		{
			if (tabEmail.SelectedIndex == 0)
			{
				btnLoadEmailFile.Visible = false;
				btnLoadMobileFile.Visible = false;
			}
			else
			{
				btnLoadEmailFile.Visible = true;
				btnLoadMobileFile.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		finally
		{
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

	private void frmEmail_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void txtCustomerName_TextChanged(object sender, EventArgs e)
	{
		if (Dt != null)
		{
			GetRecords("Filter Only");
		}
	}

	private void btnSendEMail_Click(object sender, EventArgs e)
	{
		try
		{
			BuildEmail();
			if (ValidateBeforeSendMsg())
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceSendEmail"), MessageBoxDefaultButton.Button1);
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
	}

	private void btnOutlookEditor_Click(object sender, EventArgs e)
	{
		try
		{
			ReportAlertsDal reportAlertsDal = new ReportAlertsDal();
			if (reportAlertsDal.SendLogMessages())
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Message Sending Complete");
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV2", TextCompare: false) == 0)
			{
				CallToSMSBundles();
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
			{
				CallToBizSMS();
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV4", TextCompare: false) == 0)
			{
				CallToZongSMSApi();
			}
			else
			{
				CallToSMS4ConnectService();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(ex2.Message.Trim().ToString(), "Insufficient Credit in account for this SMS.", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSMSInsufficientCredit"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private bool CallToSMS4ConnectService()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobile();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				if (MyProject.Computer.Network.IsAvailable)
				{
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					if (sMSLogDAL.SendSMSToRecipientsFromAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), StrMobile.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), txtMessageBody.Text.Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")), NewSMSAPI: true, Conversions.ToString(Interaction.IIf(optEnglish.Checked, "English", "Urdu"))))
					{
						string[] array = StrMobile.Split(',');
						if (array.Length > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgSentSuxfully"));
						}
						if (count > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidMblNum"));
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgNotSentSuxfully"));
					}
					result = true;
					return result;
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(ex2.Message.Trim().ToString(), "Insufficient Credit in account for this SMS.", TextCompare: false) == 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSMSInsufficientCredit"));
			}
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private bool CallToBizSMS()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobileForBizSMS();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				if (MyProject.Computer.Network.IsAvailable)
				{
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					string text = sMSLogDAL.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), numbers, txtMessageBody.Text.Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")), NewSMSAPI: true, Conversions.ToString(Interaction.IIf(optEnglish.Checked, "English", "Urdu")));
					if (text.Contains("SMS Sent Successfully."))
					{
						if (DuplicateNumberCounter > 0)
						{
							text = text.ToString() + "\r\nDuplicate Numbers " + DuplicateNumberCounter;
						}
						ModUtlGlobalFunctions.ShowInformationMessage(text.ToString());
						result = true;
						return result;
					}
					if (text.Contains("Invalid Number"))
					{
						throw new Exception("Cell number you entered is not Correct");
					}
					if (text.Contains("Insufficent Balance"))
					{
						throw new Exception("Insufficient Credit in account for this SMS.");
					}
					if (text.Contains("Your Package Has Been Expire"))
					{
						throw new Exception("Either your SMS package has been expired or you have provided invalid user name or password");
					}
					if (text.Contains("Invalid Short Code"))
					{
						throw new Exception(" Brand name is not correctly mentioned at System Configuration > SMS/Webstore tab. Kindly correct it and try again ");
					}
					throw new Exception(text.ToString());
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private bool CallToSMSBundles()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobile();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				string empty = string.Empty;
				if (MyProject.Computer.Network.IsAvailable)
				{
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					empty = sMSLogDAL.SendSMSToUsingSMSBundleService(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), StrMobile.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), txtMessageBody.Text.Trim(), Conversions.ToBoolean(Interaction.IIf(optEnglish.Checked, false, true)), multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")), NewSMSAPI: true, Conversions.ToString(Interaction.IIf(optEnglish.Checked, "English", "Urdu")));
					if ((Operators.CompareString(empty, "OK", TextCompare: false) == 0) | empty.Contains("Successfully"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgSentSuxfully"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgNotSentSuxfully"));
					}
					result = true;
					return result;
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(ex2.Message.Trim().ToString(), "Insufficient Credit in account for this SMS.", TextCompare: false) == 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSMSInsufficientCredit"));
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private void txtMessageBody_TextChanged(object sender, EventArgs e)
	{
		if (optEnglish.Checked)
		{
			txtMessageBody.MaxLength = 612;
			if (Operators.CompareString(txtMessageBody.Text, string.Empty, TextCompare: false) == 0)
			{
				Label2.Text = string.Empty;
			}
			else if ((txtMessageBody.Text.Length > 160) & (txtMessageBody.Text.Length <= 306))
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[2]";
			}
			else if ((txtMessageBody.Text.Length > 306) & (txtMessageBody.Text.Length <= 459))
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[3]";
			}
			else if (txtMessageBody.Text.Length > 459)
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[4]";
			}
			else
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages: [1]";
			}
		}
		else if (optUrdu.Checked)
		{
			txtMessageBody.MaxLength = 268;
			if (Operators.CompareString(txtMessageBody.Text, string.Empty, TextCompare: false) == 0)
			{
				Label2.Text = string.Empty;
			}
			else if ((txtMessageBody.Text.Length > 70) & (txtMessageBody.Text.Length <= 134))
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[2]";
			}
			else if ((txtMessageBody.Text.Length > 134) & (txtMessageBody.Text.Length <= 201))
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[3]";
			}
			else if (txtMessageBody.Text.Length > 201)
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages:[4]";
			}
			else
			{
				Label2.Text = "Message Length: " + Conversions.ToString(txtMessageBody.Text.Length) + "   Total messages: [1]";
			}
		}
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog2.DefaultExt = ".xls";
			OpenFileDialog2.Filter = "Excel Files|*.xls;*.xlsx|Text Files (*.CSV,*.txt)|*.CSV;*.txt";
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
				empty = ((!File.Exists(empty2 + ".xlsx")) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\""));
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgSendMessageHelpGeneral"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X - 140), 140);
		Help.ShowPopup(button, caption, location);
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

	private void optTerminated_CheckedChanged(object sender, EventArgs e)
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

	private void optExpired_CheckedChanged(object sender, EventArgs e)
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

	private void optActive_CheckedChanged(object sender, EventArgs e)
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

	private void btnSMSBalance_Click(object sender, EventArgs e)
	{
		try
		{
			if (!MyProject.Computer.Network.IsAvailable)
			{
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
				return;
			}
			SMSLogDAL sMSLogDAL = new SMSLogDAL();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV2", TextCompare: false) == 0)
			{
				int num = sMSLogDAL.ReadCurrentBalanceOfHoboTechSMS(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), global::Utility.Utility.GetSystemConfigurationValue("BrandName"));
				txtSMSBalance.Text = Conversions.ToString(num);
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
			{
				int num2 = sMSLogDAL.ReadCurrentBalanceOfBizSMS(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"));
				txtSMSBalance.Text = Conversions.ToString(num2);
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV4", TextCompare: false) == 0)
			{
				int num3 = Conversions.ToInteger(sMSLogDAL.FetchZongSmsAccountBalance());
				txtSMSBalance.Text = Conversions.ToString(num3);
			}
			else
			{
				int num4 = sMSLogDAL.ReadCurrentBalanceOfSMS(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), global::Utility.Utility.GetSystemConfigurationValue("BrandName"));
				txtSMSBalance.Text = Conversions.ToString(num4);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Operators.CompareString(ex2.Message, "Either your SMS package has been expired or you have provided invalid user name or password", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgNotSentSuxfullyDueToExpiry"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Either your SMS package has been expired or you have provided invalid user name or password");
			}
			ProjectData.ClearProjectError();
		}
	}

	private void optEnglish_CheckedChanged(object sender, EventArgs e)
	{
		if (optEnglish.Checked)
		{
			txtMessageBody.SelectionAlignment = HorizontalAlignment.Left;
		}
		else
		{
			txtMessageBody.SelectionAlignment = HorizontalAlignment.Right;
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		GetRecords();
	}

	private void tabEmail_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (tabEmail.SelectedIndex == 0)
			{
				btnLoadEmailFile.Visible = false;
				btnLoadMobileFile.Visible = false;
			}
			else
			{
				btnLoadEmailFile.Visible = true;
				btnLoadMobileFile.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void optAll_CheckedChanged_1(object sender, EventArgs e)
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

	private void Button1_Click(object sender, EventArgs e)
	{
		GetAllRecords();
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

	private void btnCheckExpiry_Click(object sender, EventArgs e)
	{
		try
		{
			if (!MyProject.Computer.Network.IsAvailable)
			{
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
				return;
			}
			SMSLogDAL sMSLogDAL = new SMSLogDAL();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
			{
				string text = sMSLogDAL.PackageExpiryOfBizSMS(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"));
				txtCreditExpiry.Text = text;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV4", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This SMS service does not support this feature");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (ComboBox1.SelectedIndex == 2)
		{
			grpCustomer.Visible = false;
			lstCities.Visible = false;
			lstArea.Visible = false;
			lstShop.Visible = false;
			return;
		}
		grpCustomer.Visible = true;
		lstCities.Visible = true;
		lstArea.Visible = true;
		lstShop.Visible = true;
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
		{
			lstShop.Visible = false;
		}
	}

	private bool CallToZongSMSApi()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobileForBizSMS();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				if (MyProject.Computer.Network.IsAvailable)
				{
					string bulkNumbers = numbers[0].Substring(0, checked(numbers[0].Length - 2));
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					string text = Conversions.ToString(sMSLogDAL.SendSmsUsingZongBulk(bulkNumbers, txtMessageBody.Text.Trim(), Conversions.ToString(Interaction.IIf(optEnglish.Checked, "English", "Urdu"))));
					if (text.Contains("Message Submitted Successfully"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Your Message will be delivered within 5 minutes.\r\n" + text.ToString());
						result = true;
						return result;
					}
					throw new Exception(text.ToString());
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}
}
