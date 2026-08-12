using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.CandelaKELDataSetTableAdapters;
using DAL;
using MessagingToolkit.QRCode.Codec;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

[DesignerGenerated]
public class ReportViewerFor2005 : Form
{
	public class CountryCode
	{
		public string Name
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public string Code
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public CountryCode(string name, string code)
		{
			Name = name;
			Code = code;
		}

		public override string ToString()
		{
			return Name + " " + Code;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ReportViewer1")]
	private ReportViewer _ReportViewer1;

	[AccessedThroughProperty("spSalesInvoiceNewBindingSource")]
	private BindingSource _spSalesInvoiceNewBindingSource;

	[AccessedThroughProperty("CandelaKELDataSet")]
	private CandelaKELDataSet _CandelaKELDataSet;

	[AccessedThroughProperty("spSalesInvoiceNewTableAdapter")]
	private spSalesInvoiceNewTableAdapter _spSalesInvoiceNewTableAdapter;

	[AccessedThroughProperty("spSalesInvoiceNewLCTableAdapter")]
	private spSalesInvoiceNewLCTableAdapter _spSalesInvoiceNewLCTableAdapter;

	[AccessedThroughProperty("PrintDocument1")]
	private PrintDocument _PrintDocument1;

	[AccessedThroughProperty("SpBillInvoiceNewTableAdapter")]
	private spBillInvoiceNewTableAdapter _SpBillInvoiceNewTableAdapter;

	[AccessedThroughProperty("spBillInvoiceNewBindingSource")]
	private BindingSource _spBillInvoiceNewBindingSource;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("PrintToolStripButton")]
	private ToolStripButton _PrintToolStripButton;

	[AccessedThroughProperty("SpSalesInvoiceNewLCBindingSource")]
	private BindingSource _SpSalesInvoiceNewLCBindingSource;

	[AccessedThroughProperty("SpKitchenBindingSource")]
	private BindingSource _SpKitchenBindingSource;

	[AccessedThroughProperty("Sp_PrdItemKitchenWiseTableAdapter")]
	private sp_PrdItemKitchenWiseTableAdapter _Sp_PrdItemKitchenWiseTableAdapter;

	[AccessedThroughProperty("spsaleinvoicerestaurantbindingsource")]
	private BindingSource _spsaleinvoicerestaurantbindingsource;

	[AccessedThroughProperty("SpSalesInvoiceRestaurantTableAdapter")]
	private spSalesInvoiceRestaurantTableAdapter _SpSalesInvoiceRestaurantTableAdapter;

	[AccessedThroughProperty("lblEmail")]
	private LinkLabel _lblEmail;

	[AccessedThroughProperty("BackgroundWorkerSendEmail")]
	private BackgroundWorker _BackgroundWorkerSendEmail;

	[AccessedThroughProperty("txtEmailTo")]
	private TextBox _txtEmailTo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtSubject")]
	private TextBox _txtSubject;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnSendMail")]
	private Button _btnSendMail;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnLoadEmailAddresses")]
	private Button _btnLoadEmailAddresses;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtMessageBody")]
	private TextBox _txtMessageBody;

	[AccessedThroughProperty("whatsapp1")]
	private Button _whatsapp1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("whatsappcancel")]
	private Button _whatsappcancel;

	[AccessedThroughProperty("sendwhatsapp")]
	private Button _sendwhatsapp;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("whatsappInput")]
	private TextBox _whatsappInput;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("cbocountrycode")]
	private ComboBox _cbocountrycode;

	public string InvoiceType;

	public bool Print;

	public int Copies;

	public Hashtable paramlistShopCashManagement;

	public Hashtable paramlistCustomerOrder;

	public Hashtable paramlistGRN3inch;

	public Hashtable paramRetailTourismReceipt;

	public string RetailTransactionFor;

	public int TourId;

	public int tourShopid;

	public string ComClaimByName;

	public Hashtable paramlistSTR3inch;

	public int InvoiceId;

	public bool IsSendReceiptasEmail;

	public string CustomerEmailAddress;

	public bool isUserCheckedPreviewCheck;

	public bool IsErrorOccoured;

	public Hashtable paramlistPOSCashManagement;

	public Hashtable paramlistPOSCashManagementSkimmed;

	public Hashtable paramlistCustomerCashReceipt;

	public Hashtable paramlistCustomerOrderNew;

	public Hashtable paramlistPurchaseOrder;

	public Hashtable paramlistForSalesByTourArrival;

	public DataTable datatabletoDisplay;

	public Hashtable paramlistPurchaseOrderWithoutRate;

	public Hashtable paramlistCurrentInventoryReport;

	public Hashtable paramlistShopSaleReport;

	public Hashtable paramlist;

	public int FlagId;

	public int ShopId;

	public bool Initialize;

	public string InvConSTr;

	public string AmountInWords;

	public bool HideDetail;

	private ReportDataSource ReportDataSource1;

	private bool blnLoyalityClubON;

	public int Mode;

	public int TableID;

	public int KitchenID;

	public string PrinterName;

	public string TableName;

	private string StrEMails;

	private string strFilename;

	public bool GiftInvoice;

	public decimal PointsLedger;

	private int FBRServiceFee;

	public string genericBarcodeString;

	public string HomeDeliveryMan;

	public string ResturantType;

	private bool isShowTagPrice;

	internal virtual ReportViewer ReportViewer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReportViewer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ReportViewer1 = value;
		}
	}

	internal virtual BindingSource spSalesInvoiceNewBindingSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _spSalesInvoiceNewBindingSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_spSalesInvoiceNewBindingSource = value;
		}
	}

	internal virtual CandelaKELDataSet CandelaKELDataSet
	{
		[DebuggerNonUserCode]
		get
		{
			return _CandelaKELDataSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CandelaKELDataSet = value;
		}
	}

	internal virtual spSalesInvoiceNewTableAdapter spSalesInvoiceNewTableAdapter
	{
		[DebuggerNonUserCode]
		get
		{
			return _spSalesInvoiceNewTableAdapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_spSalesInvoiceNewTableAdapter = value;
		}
	}

	internal virtual spSalesInvoiceNewLCTableAdapter spSalesInvoiceNewLCTableAdapter
	{
		[DebuggerNonUserCode]
		get
		{
			return _spSalesInvoiceNewLCTableAdapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_spSalesInvoiceNewLCTableAdapter = value;
		}
	}

	internal virtual PrintDocument PrintDocument1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDocument1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDocument1 = value;
		}
	}

	internal virtual spBillInvoiceNewTableAdapter SpBillInvoiceNewTableAdapter
	{
		[DebuggerNonUserCode]
		get
		{
			return _SpBillInvoiceNewTableAdapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SpBillInvoiceNewTableAdapter = value;
		}
	}

	internal virtual BindingSource spBillInvoiceNewBindingSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _spBillInvoiceNewBindingSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_spBillInvoiceNewBindingSource = value;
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
			EventHandler value2 = PrintToolStripButton_Click;
			if (_PrintToolStripButton != null)
			{
				_PrintToolStripButton.Click -= value2;
			}
			_PrintToolStripButton = value;
			if (_PrintToolStripButton != null)
			{
				_PrintToolStripButton.Click += value2;
			}
		}
	}

	internal virtual BindingSource SpSalesInvoiceNewLCBindingSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _SpSalesInvoiceNewLCBindingSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SpSalesInvoiceNewLCBindingSource = value;
		}
	}

	internal virtual BindingSource SpKitchenBindingSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _SpKitchenBindingSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SpKitchenBindingSource = value;
		}
	}

	internal virtual sp_PrdItemKitchenWiseTableAdapter Sp_PrdItemKitchenWiseTableAdapter
	{
		[DebuggerNonUserCode]
		get
		{
			return _Sp_PrdItemKitchenWiseTableAdapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Sp_PrdItemKitchenWiseTableAdapter = value;
		}
	}

	internal virtual BindingSource spsaleinvoicerestaurantbindingsource
	{
		[DebuggerNonUserCode]
		get
		{
			return _spsaleinvoicerestaurantbindingsource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_spsaleinvoicerestaurantbindingsource = value;
		}
	}

	internal virtual spSalesInvoiceRestaurantTableAdapter SpSalesInvoiceRestaurantTableAdapter
	{
		[DebuggerNonUserCode]
		get
		{
			return _SpSalesInvoiceRestaurantTableAdapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SpSalesInvoiceRestaurantTableAdapter = value;
		}
	}

	internal virtual LinkLabel lblEmail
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
			LinkLabelLinkClickedEventHandler value2 = lblEmail_LinkClicked;
			if (_lblEmail != null)
			{
				_lblEmail.LinkClicked -= value2;
			}
			_lblEmail = value;
			if (_lblEmail != null)
			{
				_lblEmail.LinkClicked += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorkerSendEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorkerSendEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorkerSendEmail_DoWork;
			if (_BackgroundWorkerSendEmail != null)
			{
				_BackgroundWorkerSendEmail.DoWork -= value2;
			}
			_BackgroundWorkerSendEmail = value;
			if (_BackgroundWorkerSendEmail != null)
			{
				_BackgroundWorkerSendEmail.DoWork += value2;
			}
		}
	}

	internal virtual TextBox txtEmailTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmailTo = value;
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

	internal virtual Button btnSendMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendMail_Click;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click -= value2;
			}
			_btnSendMail = value;
			if (_btnSendMail != null)
			{
				_btnSendMail.Click += value2;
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

	internal virtual Button btnLoadEmailAddresses
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadEmailAddresses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnLoadEmailAddresses = value;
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

	internal virtual TextBox txtMessageBody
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
			_txtMessageBody = value;
		}
	}

	internal virtual Button whatsapp1
	{
		[DebuggerNonUserCode]
		get
		{
			return _whatsapp1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = whatsapp1_Click;
			if (_whatsapp1 != null)
			{
				_whatsapp1.Click -= value2;
			}
			_whatsapp1 = value;
			if (_whatsapp1 != null)
			{
				_whatsapp1.Click += value2;
			}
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

	internal virtual Button whatsappcancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _whatsappcancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = whatsappcancel_Click;
			if (_whatsappcancel != null)
			{
				_whatsappcancel.Click -= value2;
			}
			_whatsappcancel = value;
			if (_whatsappcancel != null)
			{
				_whatsappcancel.Click += value2;
			}
		}
	}

	internal virtual Button sendwhatsapp
	{
		[DebuggerNonUserCode]
		get
		{
			return _sendwhatsapp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = sendwhatsapp_Click;
			if (_sendwhatsapp != null)
			{
				_sendwhatsapp.Click -= value2;
			}
			_sendwhatsapp = value;
			if (_sendwhatsapp != null)
			{
				_sendwhatsapp.Click += value2;
			}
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

	internal virtual TextBox whatsappInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _whatsappInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = whatsappInput_KeyPress;
			EventHandler value3 = WhatsappInput_LostFocus;
			EventHandler value4 = WhatsappInput_GotFocus;
			if (_whatsappInput != null)
			{
				_whatsappInput.KeyPress -= value2;
				_whatsappInput.LostFocus -= value3;
				_whatsappInput.GotFocus -= value4;
			}
			_whatsappInput = value;
			if (_whatsappInput != null)
			{
				_whatsappInput.KeyPress += value2;
				_whatsappInput.LostFocus += value3;
				_whatsappInput.GotFocus += value4;
			}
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

	internal virtual ComboBox cbocountrycode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cbocountrycode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cbocountrycode_SelectedIndexChanged;
			if (_cbocountrycode != null)
			{
				_cbocountrycode.SelectedIndexChanged -= value2;
			}
			_cbocountrycode = value;
			if (_cbocountrycode != null)
			{
				_cbocountrycode.SelectedIndexChanged += value2;
			}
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
		Microsoft.Reporting.WinForms.ReportDataSource reportDataSource = new Microsoft.Reporting.WinForms.ReportDataSource();
		this.spSalesInvoiceNewBindingSource = new System.Windows.Forms.BindingSource(this.components);
		this.CandelaKELDataSet = new Candela.CandelaKELDataSet();
		this.ReportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
		this.spSalesInvoiceNewTableAdapter = new Candela.CandelaKELDataSetTableAdapters.spSalesInvoiceNewTableAdapter();
		this.spSalesInvoiceNewLCTableAdapter = new Candela.CandelaKELDataSetTableAdapters.spSalesInvoiceNewLCTableAdapter();
		this.PrintDocument1 = new System.Drawing.Printing.PrintDocument();
		this.SpBillInvoiceNewTableAdapter = new Candela.CandelaKELDataSetTableAdapters.spBillInvoiceNewTableAdapter();
		this.spBillInvoiceNewBindingSource = new System.Windows.Forms.BindingSource(this.components);
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.PrintToolStripButton = new System.Windows.Forms.ToolStripButton();
		this.SpSalesInvoiceNewLCBindingSource = new System.Windows.Forms.BindingSource(this.components);
		this.SpKitchenBindingSource = new System.Windows.Forms.BindingSource(this.components);
		this.Sp_PrdItemKitchenWiseTableAdapter = new Candela.CandelaKELDataSetTableAdapters.sp_PrdItemKitchenWiseTableAdapter();
		this.spsaleinvoicerestaurantbindingsource = new System.Windows.Forms.BindingSource(this.components);
		this.SpSalesInvoiceRestaurantTableAdapter = new Candela.CandelaKELDataSetTableAdapters.spSalesInvoiceRestaurantTableAdapter();
		this.lblEmail = new System.Windows.Forms.LinkLabel();
		this.BackgroundWorkerSendEmail = new System.ComponentModel.BackgroundWorker();
		this.txtEmailTo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtSubject = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnSendMail = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnLoadEmailAddresses = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtMessageBody = new System.Windows.Forms.TextBox();
		this.whatsapp1 = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cbocountrycode = new System.Windows.Forms.ComboBox();
		this.whatsappcancel = new System.Windows.Forms.Button();
		this.sendwhatsapp = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.whatsappInput = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.spSalesInvoiceNewBindingSource).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSet).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.spBillInvoiceNewBindingSource).BeginInit();
		this.ToolStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.SpSalesInvoiceNewLCBindingSource).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SpKitchenBindingSource).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.spsaleinvoicerestaurantbindingsource).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.spSalesInvoiceNewBindingSource.DataMember = "spSalesInvoiceNew";
		this.spSalesInvoiceNewBindingSource.DataSource = this.CandelaKELDataSet;
		this.CandelaKELDataSet.DataSetName = "CandelaKELDataSet";
		this.CandelaKELDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
		this.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
		reportDataSource.Name = "CandelaKELDataSet_spSalesInvoiceNew";
		reportDataSource.Value = this.spSalesInvoiceNewBindingSource;
		this.ReportViewer1.LocalReport.DataSources.Add(reportDataSource);
		this.ReportViewer1.LocalReport.EnableExternalImages = true;
		this.ReportViewer1.LocalReport.ReportEmbeddedResource = "";
		Microsoft.Reporting.WinForms.ReportViewer reportViewer = this.ReportViewer1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		reportViewer.Location = location;
		this.ReportViewer1.Name = "ReportViewer1";
		Microsoft.Reporting.WinForms.ReportViewer reportViewer2 = this.ReportViewer1;
		System.Drawing.Size size = new System.Drawing.Size(333, 374);
		reportViewer2.Size = size;
		this.ReportViewer1.TabIndex = 0;
		this.spSalesInvoiceNewTableAdapter.ClearBeforeFill = true;
		this.spSalesInvoiceNewLCTableAdapter.ClearBeforeFill = true;
		this.SpBillInvoiceNewTableAdapter.ClearBeforeFill = true;
		this.spBillInvoiceNewBindingSource.DataMember = "spBillInvoiceNew";
		this.spBillInvoiceNewBindingSource.DataSource = this.CandelaKELDataSet;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.PrintToolStripButton });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(0, 374);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(333, 25);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 1;
		this.ToolStrip1.Text = "ToolStrip1";
		this.PrintToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.PrintToolStripButton.Name = "PrintToolStripButton";
		System.Windows.Forms.ToolStripButton printToolStripButton = this.PrintToolStripButton;
		size = new System.Drawing.Size(160, 22);
		printToolStripButton.Size = size;
		this.PrintToolStripButton.Text = "&Print Using Candela Settings";
		this.SpSalesInvoiceNewLCBindingSource.DataMember = "spSalesInvoiceNewLC";
		this.SpSalesInvoiceNewLCBindingSource.DataSource = this.CandelaKELDataSet;
		this.SpKitchenBindingSource.DataMember = "sp_PrdItemKitchenWise";
		this.SpKitchenBindingSource.DataSource = this.CandelaKELDataSet;
		this.Sp_PrdItemKitchenWiseTableAdapter.ClearBeforeFill = true;
		this.spsaleinvoicerestaurantbindingsource.DataMember = "spSalesInvoiceRestaurant";
		this.spsaleinvoicerestaurantbindingsource.DataSource = this.CandelaKELDataSet;
		this.SpSalesInvoiceRestaurantTableAdapter.ClearBeforeFill = true;
		this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblEmail.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lblEmail;
		location = new System.Drawing.Point(266, 26);
		linkLabel.Location = location;
		this.lblEmail.Name = "lblEmail";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblEmail;
		size = new System.Drawing.Size(66, 13);
		linkLabel2.Size = size;
		this.lblEmail.TabIndex = 4;
		this.lblEmail.TabStop = true;
		this.lblEmail.Text = "E-Mail report";
		System.Windows.Forms.TextBox textBox = this.txtEmailTo;
		location = new System.Drawing.Point(67, 38);
		textBox.Location = location;
		this.txtEmailTo.Multiline = true;
		this.txtEmailTo.Name = "txtEmailTo";
		System.Windows.Forms.TextBox textBox2 = this.txtEmailTo;
		size = new System.Drawing.Size(240, 52);
		textBox2.Size = size;
		this.txtEmailTo.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 41);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "E-Mail To:";
		System.Windows.Forms.TextBox textBox3 = this.txtSubject;
		location = new System.Drawing.Point(67, 96);
		textBox3.Location = location;
		this.txtSubject.Name = "txtSubject";
		System.Windows.Forms.TextBox textBox4 = this.txtSubject;
		size = new System.Drawing.Size(240, 20);
		textBox4.Size = size;
		this.txtSubject.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 99);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Subject:";
		System.Windows.Forms.Button button = this.btnSendMail;
		location = new System.Drawing.Point(151, 242);
		button.Location = location;
		this.btnSendMail.Name = "btnSendMail";
		System.Windows.Forms.Button button2 = this.btnSendMail;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSendMail.TabIndex = 6;
		this.btnSendMail.Text = "&Send Mail";
		this.btnSendMail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(232, 242);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnCancel.TabIndex = 7;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLoadEmailAddresses;
		location = new System.Drawing.Point(173, 11);
		button5.Location = location;
		this.btnLoadEmailAddresses.Name = "btnLoadEmailAddresses";
		System.Windows.Forms.Button button6 = this.btnLoadEmailAddresses;
		size = new System.Drawing.Size(134, 23);
		button6.Size = size;
		this.btnLoadEmailAddresses.TabIndex = 8;
		this.btnLoadEmailAddresses.Text = "Load Email Addresses";
		this.btnLoadEmailAddresses.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnLoadEmailAddresses);
		this.GroupBox1.Controls.Add(this.btnCancel);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnSendMail);
		this.GroupBox1.Controls.Add(this.txtMessageBody);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtSubject);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtEmailTo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(14, 61);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(313, 272);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "E-Mail Options";
		this.GroupBox1.Visible = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(6, 125);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(53, 13);
		label6.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Message:";
		System.Windows.Forms.TextBox textBox5 = this.txtMessageBody;
		location = new System.Drawing.Point(67, 122);
		textBox5.Location = location;
		this.txtMessageBody.Multiline = true;
		this.txtMessageBody.Name = "txtMessageBody";
		System.Windows.Forms.TextBox textBox6 = this.txtMessageBody;
		size = new System.Drawing.Size(240, 114);
		textBox6.Size = size;
		this.txtMessageBody.TabIndex = 5;
		this.whatsapp1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.whatsapp1;
		location = new System.Drawing.Point(252, 50);
		button7.Location = location;
		this.whatsapp1.Name = "whatsapp1";
		System.Windows.Forms.Button button8 = this.whatsapp1;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.whatsapp1.TabIndex = 7;
		this.whatsapp1.Text = "WhatsApp";
		this.whatsapp1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.cbocountrycode);
		this.GroupBox2.Controls.Add(this.whatsappcancel);
		this.GroupBox2.Controls.Add(this.sendwhatsapp);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.whatsappInput);
		this.GroupBox2.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(8, 80);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(313, 159);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "WhatsApp";
		this.GroupBox2.Visible = false;
		this.cbocountrycode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cbocountrycode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cbocountrycode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cbocountrycode;
		location = new System.Drawing.Point(86, 33);
		comboBox.Location = location;
		this.cbocountrycode.Name = "cbocountrycode";
		System.Windows.Forms.ComboBox comboBox2 = this.cbocountrycode;
		size = new System.Drawing.Size(146, 21);
		comboBox2.Size = size;
		this.cbocountrycode.TabIndex = 8;
		System.Windows.Forms.Button button9 = this.whatsappcancel;
		location = new System.Drawing.Point(232, 118);
		button9.Location = location;
		this.whatsappcancel.Name = "whatsappcancel";
		System.Windows.Forms.Button button10 = this.whatsappcancel;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.whatsappcancel.TabIndex = 7;
		this.whatsappcancel.Text = "&Cancel";
		this.whatsappcancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.sendwhatsapp;
		location = new System.Drawing.Point(104, 118);
		button11.Location = location;
		this.sendwhatsapp.Name = "sendwhatsapp";
		System.Windows.Forms.Button button12 = this.sendwhatsapp;
		size = new System.Drawing.Size(122, 23);
		button12.Size = size;
		this.sendwhatsapp.TabIndex = 6;
		this.sendwhatsapp.Text = "Send WhatsApp";
		this.sendwhatsapp.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(3, 76);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(81, 13);
		label8.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Phone Number:";
		System.Windows.Forms.TextBox textBox7 = this.whatsappInput;
		location = new System.Drawing.Point(86, 69);
		textBox7.Location = location;
		this.whatsappInput.MaxLength = 14;
		this.whatsappInput.Name = "whatsappInput";
		System.Windows.Forms.TextBox textBox8 = this.whatsappInput;
		size = new System.Drawing.Size(201, 20);
		textBox8.Size = size;
		this.whatsappInput.TabIndex = 3;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(6, 41);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(74, 13);
		label10.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Country Code:";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(333, 399);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.whatsapp1);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.lblEmail);
		this.Controls.Add(this.ReportViewer1);
		this.Controls.Add(this.ToolStrip1);
		this.MinimizeBox = false;
		this.Name = "ReportViewerFor2005";
		this.ShowInTaskbar = false;
		this.Text = "RdlcReport";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		((System.ComponentModel.ISupportInitialize)this.spSalesInvoiceNewBindingSource).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSet).EndInit();
		((System.ComponentModel.ISupportInitialize)this.spBillInvoiceNewBindingSource).EndInit();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.SpSalesInvoiceNewLCBindingSource).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SpKitchenBindingSource).EndInit();
		((System.ComponentModel.ISupportInitialize)this.spsaleinvoicerestaurantbindingsource).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public ReportViewerFor2005()
	{
		base.Load += ReportViewer_Load;
		base.Load += Form1_Load;
		__ENCAddToList(this);
		InvoiceType = "";
		Print = false;
		Copies = 1;
		InvoiceId = 1;
		IsSendReceiptasEmail = false;
		CustomerEmailAddress = "";
		isUserCheckedPreviewCheck = true;
		IsErrorOccoured = false;
		FlagId = 1;
		ShopId = 1;
		Initialize = false;
		InvConSTr = SQLHelper.CON_STR;
		AmountInWords = string.Empty;
		HideDetail = false;
		ReportDataSource1 = new ReportDataSource();
		blnLoyalityClubON = false;
		Mode = 0;
		TableID = 0;
		KitchenID = 0;
		PrinterName = string.Empty;
		TableName = string.Empty;
		GiftInvoice = false;
		PointsLedger = 0m;
		FBRServiceFee = 0;
		genericBarcodeString = "";
		HomeDeliveryMan = "";
		isShowTagPrice = false;
		InitializeComponent();
		if (Initialize)
		{
			Visible = false;
		}
	}

	private void ReportViewer_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WL").ToLower(), "1", TextCompare: false) == 0)
				{
					ShowIcon = false;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (ModUtlGlobalFunctions.HomeDeliveryModule() & IsHomeDeliveryReceipt())
			{
				ModUtlVariables.InvoiceName = "SR-01 Custom Receipt";
			}
			string text = default(string);
			if (GiftInvoice & (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0))
			{
				text = "Sales Invoices\\rptGiftInvoice.rdlc";
			}
			else if (GiftInvoice & ModUtlVariables.InvoiceName.ToString().Contains("A4"))
			{
				text = "Sales Invoices\\rptA4GiftInvoice.rdlc";
			}
			else if (GiftInvoice & (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) != 0))
			{
				text = "Sales Invoices\\rptGiftInvoiceStandard.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CurrentInventoryReport", TextCompare: false) == 0)
			{
				text = "CurrentInventoryReport.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReport", TextCompare: false) == 0)
			{
				text = "rptShopSaleReport.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReportProductWise", TextCompare: false) == 0)
			{
				text = "rptProductWiseSaleSummaryReport.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReportSummary", TextCompare: false) == 0)
			{
				text = "rptShopSaleReportSummary.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "Kitchen Invoice", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptKitchenBill.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "ProvisionalBill", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-11 Standard (5 Inch) with customer ledger", TextCompare: false) != 0) ? "Sales Invoices\\rptProvisionalBill.rdlc" : "Sales Invoices\\rptProvisionalBill5Inch.rdlc");
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagement", TextCompare: false) == 0)
			{
				text = "POSCashManagement.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CustomerOrder3inch", TextCompare: false) == 0)
			{
				text = "rpt3inchCustomerOrder.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CustomerOrder3inchEnhanced", TextCompare: false) == 0)
			{
				text = "rpt3inchEnhancedCustomerOrder.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagementSkimmed", TextCompare: false) == 0)
			{
				text = "POSCashManagementSkimmed.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "DailyZ01Report", TextCompare: false) == 0)
			{
				text = "rptDailyZ01Report.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "rptSalesStickers", TextCompare: false) == 0)
			{
				text = "rptSalesStickers.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "STRReportGRN", TextCompare: false) == 0)
			{
				text = "STRReportGRN.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CustomerLedger3inch", TextCompare: false) == 0)
			{
				text = "RptCustomerReport3inch.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "AccountTransactionsReport", TextCompare: false) == 0)
			{
				text = "AccountTransactionsReport.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CustomerCash3Inch", TextCompare: false) == 0)
			{
				text = "CustomerCash3Inch.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "Supplier3Inch", TextCompare: false) == 0)
			{
				text = "SupplierPayment3Inch.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "strRequestReport3inch", TextCompare: false) == 0)
			{
				text = "strRequestReport3inch.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CustomerOrderNew", TextCompare: false) == 0)
			{
				text = "CustomerOrderNew.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "PurchaseOrder3Inch", TextCompare: false) == 0)
			{
				text = "PurchaseOrder3Inch.rdlc";
				if (Operators.ConditionalCompareObjectEqual(paramlist["IsShowCurrentStock"], false, TextCompare: false))
				{
					text = "PurchaseOrder3InchWithoutStock.rdlc";
				}
			}
			else if (Operators.CompareString(InvoiceType, "PurchaseOrder3InchWithoutRate", TextCompare: false) == 0)
			{
				text = "PurchaseOrder3InchWithoutRate.rdlc";
				if (Operators.ConditionalCompareObjectEqual(paramlist["IsShowCurrentStock"], false, TextCompare: false))
				{
					text = "PurchaseOrder3InchWithoutRateWithoutStock.rdlc";
				}
			}
			else if (Operators.CompareString(InvoiceType, "KitchenSummaryInvoice", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptKitchenSummary.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "POSDayEndClosing", TextCompare: false) == 0)
			{
				text = "POSDayEndClosing.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "POSDayEndClosingMalaysia", TextCompare: false) == 0)
			{
				text = "ConsolidatedZReport.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "Purchase3InchGRN", TextCompare: false) == 0)
			{
				text = "Purchase3InchGRN.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "STR3InchNew", TextCompare: false) == 0)
			{
				text = "STR3InchNew.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "RetailTourismReceipt", TextCompare: false) == 0)
			{
				text = "rptA4TourismReceipt.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "CompanyCommissionRetailTourismReceipt", TextCompare: false) == 0)
			{
				text = "rptCompanyCommissionTourismReceipt.rdlc";
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-03 Small (3 Inch)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchNP.rdlc" : ((Operators.CompareString(InvoiceType, "Kitchen Invoice", TextCompare: false) == 0) ? "Sales Invoices\\rptKitchenBill.rdlc" : ((Operators.CompareString(InvoiceType, "KitchenSummaryInvoice", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3Inch.rdlc" : "Sales Invoices\\rptKitchenSummary.rdlc")));
			}
			else if (Operators.CompareString(InvoiceType, "SalesByTourArrival", TextCompare: false) == 0)
			{
				text = "frmSalesByTourArrival.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "rptTourCompanyMonthly", TextCompare: false) == 0)
			{
				text = "rptTourCompanyMonthly.rdlc";
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-03 A 3 inch (With full Product Name)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchNP (With full Product Name).rdlc" : ((Operators.CompareString(InvoiceType, "Kitchen Invoice", TextCompare: false) == 0) ? "Sales Invoices\\rptKitchenBill.rdlc" : ((Operators.CompareString(InvoiceType, "KitchenSummaryInvoice", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3Inch (With full Product Name).rdlc" : "Sales Invoices\\rptKitchenSummary.rdlc")));
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 Small (3 Inch) with Price and Qty", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyNP.rdlc" : (global::Utility.Utility.blnIsLoyaltyClubOn ? "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQty.rdlc"));
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 A 3 inch with Price and Qty (With full Product Name)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyNP (With full Product Name).rdlc" : (global::Utility.Utility.blnIsLoyaltyClubOn ? "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC (With full Product Name).rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQty (With full Product Name).rdlc"));
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-05 Small (3 Inch) with Price and Qty (Tax %)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyTax.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyTaxNP.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-05 A 3 inch with Price and Qty (Tax%) (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQtyTax (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-06 Small (3 inch) with Product Discount", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptinvoice3inchwithdiscount.rdlc" : "Sales Invoices\\rptInvoice3InchNP.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-32 Small (3 Inch) with Product Discount & Customer Ledger", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptinvoice3inchwithdiscountandCustomerLedger.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-06 A 3 inch with Product Discount (With full Product Name)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptinvoice3inchwithdiscount (With full Product Name).rdlc" : "Sales Invoices\\rptInvoice3InchNP (With full Product Name).rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-11 Standard (5 Inch) with customer ledger", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice5Inch.rdlc" : "Sales Invoices\\rptInvoice5InchNP.rdlc");
				if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-20 Standard (5 Inch) with Price and Qty-Urdu", TextCompare: false) == 0)
				{
					text = "Sales Invoices\\rptInvoice5InchWithPriceQty-Urdu.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-12 Standard (5 Inch) with Product Discount", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice5InchNPWithDisc.rdlc" : (global::Utility.Utility.blnIsLoyaltyClubOn ? "Loyalty Club Reports\\rptInvoice5InchWithDisc_LC.rdlc" : "Sales Invoices\\rptInvoice5InchWithDisc.rdlc"));
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-15 Full Page (A4) with Customer Ledger & Tenders", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoiceA4.rdlc" : "Sales Invoices\\rptInvoiceA4NP.rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-16 Full page (A4) with Product Discount and customer ledger", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-16 Full page (A4) with Product Discount and customer ledger (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoiceA4WithDisc.rdlc" : "Sales Invoices\\rptInvoiceA4NPWithDisc.rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice5InchWithDiscPercnt.rdlc" : "Sales Invoices\\rptInvoice5InchNPWithDiscPercnt.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-17 Standard (A4) with Product Discount Percentage and customer ledger", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoiceA4WithDiscPercnt.rdlc" : "Sales Invoices\\rptInvoiceA4NPWithDiscPercnt.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0)
			{
				if (!(ModUtlGlobalFunctions.HomeDeliveryModule() & IsHomeDeliveryReceipt()))
				{
					text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "rptSaleInvoice.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyNP.rdlc");
				}
				else
				{
					try
					{
						if (Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsShowTagPrice").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							isShowTagPrice = true;
						}
						else
						{
							isShowTagPrice = false;
						}
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
					text = ((!isShowTagPrice) ? "rptSaleInvoice(HomeDelivery).rdlc" : "rptSaleInvoice(HomeDelivery)WithTagPrice.rdlc");
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "XR-04 3 inch Dual Receipt For Malaysia", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\3inchDualInvoiceForMalaysia.rdlc";
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "XR-04 A 3 inch Dual receipt For Malaysia (With full Product Name)", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\3inchDualInvoiceForMalaysia (With full Product Name).rdlc";
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-09 3 inch Receipt with price,Qty & Tenders", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\3inchinvoicePriceandQtywithTenderSummary.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "FBRInvoiceForFazalDin", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQtyForFDPP.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\3inchinvoicePriceandQtywithTenderSummary (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-09 3 inch Receipt with price,Qty & Tenders LC", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-09 A 3 inch Receipt with price,Qty & Tenders LC (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC (With full Product Name).rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 Small (3 Inch) with Price and Qty LC", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 Small (3 Inch) with Price and Qty LC (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQtyNP.rdlc";
				}
				else if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					text = "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 A 3 inch with Price and Qty LC (With full Product Name)", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 A 3 inch with Price and Qty LC (With full Product Name) (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQtyNP (With full Product Name).rdlc";
				}
				else if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					text = "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-12 Standard (5 Inch) with Product Discount LC", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0)
				{
					text = "Sales Invoices\\rptInvoice5InchNPWithDisc.rdlc";
				}
				else if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					text = "Loyalty Club Reports\\rptInvoice5InchWithDisc_LC.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-10 Product Based Small (3 Inch) with Price and Qty", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQty(Product Based).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-10 A Product Based 3 inch with Price and Qty (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQty(Product Based) (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-14 Standard (5 inch) with Category", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\wholeSalesInvoice5Inch.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-07 Small (3 inch) with Price and Qty-Urdu", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptSaleInvoiceUrdu.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-07 A 3 inch with Price and Qty-Urdu (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptSaleInvoiceUrdu (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-23 Small (3 inch) with Product Discount-Urdu (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptSaleInvoiceUrduWithProductDiscount(With full Product Name).rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-18 Small (3 Inch) with Tag Price and Qty", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-18 Small (3 Inch) with Tag Price and Qty (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithTagPrice.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithTagPriceNP.rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-34 Small (3 Inch) with Item Wise Tax", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-34 Small (3 Inch) with Item Wise Tax (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithoutTagPrice.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithoutTagPriceNPtill.rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name) (FBR)", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithoutTagPrice (With full Product Name).rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithoutTagPriceNptill (With full Product Name).rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name) (FBR)", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithTagPrice (With full Product Name).rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithTagPriceNP (With full Product Name).rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-36 Small (3 inch) with Rack and Product Discount", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-36 Small (3 inch) with Rack and Product Discount (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithRackAndDiscount.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptCustomDesignedReceipt.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice5InchWithDiscTaxTag.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-19 Small (3 Inch) with Promo points LC", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPromoPointsLC.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-25 Small (3 Inch) with Price and Qty (Touch POS)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQtyTax_WithTagPrice(New).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-24 Small (3 Inch) with Price and Qty (Wholesale)", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPricePackQty(WholeSale).rdlc" : "Sales Invoices\\rptInvoice3InchWithPricePackQtyNP(WholeSale).rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-19 A 3 inch with Promo points LC (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPromoPointsLC (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-27 Small (3 inch) with Discounted Price", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptinvoice3inchwithdiscountedPrice.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-28 Small (3 Inch) with Tag Price, Qty & Discount", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-28 Small (3 Inch) with Tag Price, Qty & Discount (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchWithTagPriceAndDiscountNptill.rdlc" : "Sales Invoices\\rptInvoice3InchWithTagPriceAndDiscount.rdlc");
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-30 Small (3 Inch) with Discount & Without Tag Price", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-30 Small (3 Inch) with Discount & Without Tag Price (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithoutTagPriceAndDiscount.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-20 Standard (5 Inch) with Price and Qty-Urdu", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice5InchWithPriceQty-Urdu.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-21 Small (3 Inch) with Price, Qty and without Tax", TextCompare: false) == 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQty_WithTagPrice.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQty_WithTagPriceNptill.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-21 A 3 inch with Price, Qty and without Tax (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithPriceQty_WithTagPrice (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-22 (3 Inch) with Price and Qty (Arabic)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptinvoice3inchPriceandQtyArabic.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-22 A 3 inch Arabic with Price and Qty (With full Product Name)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptinvoice3inchPriceandQtyArabic (With full Product Name).rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoiceA4-WholeInvoice.rdlc";
				}
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price", TextCompare: false) == 0)
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice5InchWithDiscPercnt&Tagprice.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax (FBR)", TextCompare: false) == 0))
			{
				if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
				{
					text = "Sales Invoices\\rptInvoice3InchWithTagPriceQtyAndDiscount.rdlc";
				}
			}
			else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-31 A4 with Product Discount, Customer Ledger & Tag Price", TextCompare: false) == 0) | (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-31 A4 with Product Discount, Customer Ledger & Tag Price (FBR)", TextCompare: false) == 0))
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? "Sales Invoices\\rptInvoiceA4WithDisc&TagPrice.rdlc" : "Sales Invoices\\rptInvoiceA4WithDisc&TagPriceNptill.rdlc");
			}
			else if (Operators.CompareString(ModUtlVariables.InvoiceName, "SR-33 A4 with Customer Ledger, Tenders & Tag Price", TextCompare: false) != 0)
			{
				text = ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) ? "Sales Invoices\\rptInvoice3InchWithPriceQtyNP.rdlc" : (global::Utility.Utility.blnIsLoyaltyClubOn ? "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC.rdlc" : "Sales Invoices\\rptInvoice3InchWithPriceQty.rdlc"));
			}
			else if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0)
			{
				text = "Sales Invoices\\rptInvoiceA4WithCustomerLedgerTendersAndTagPrice.rdlc";
			}
			if ((Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0) & (text == null))
			{
				text = (ModUtlVariables.InvoiceName.ToString().ToUpper().Contains("A4") ? "Sales Invoices\\rptInvoiceA4NPWithDisc.rdlc" : ((!ModUtlVariables.InvoiceName.ToString().ToUpper().Contains("5 INCH")) ? "Sales Invoices\\rptInvoice3InchNP.rdlc" : "Sales Invoices\\rptInvoice5InchNPWithDisc.rdlc"));
			}
			if ((ModUtlVariables.gblnRestaurant_Sales && Operators.CompareString(text, "Sales Invoices\\rptKitchenBill.rdlc", TextCompare: false) == 0) ? true : false)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagement", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Shop Activiites\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagementSkimmed", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Shop Activiites\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "DailyZ01Report", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Account Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "CustomerCash3Inch", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Customer Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "AccountTransactionsReport", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Customer Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "STRReportGRN", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Stock Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "CustomerLedger3inch", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Account Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "rptSalesStickers", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\Sales Invoices\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "Supplier3Inch", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Purchase\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "strRequestReport3inch", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Movement Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "CustomerOrderNew", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Customer Reports\\" + text;
			}
			else if ((Operators.CompareString(InvoiceType, "CustomerOrder3inch", TextCompare: false) == 0) | (Operators.CompareString(InvoiceType, "CustomerOrder3inchEnhanced", TextCompare: false) == 0))
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Customer Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "PurchaseOrder3Inch", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Purchase\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "SalesByTourArrival", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Retail Tourism Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "rptTourCompanyMonthly", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Retail Tourism Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "PurchaseOrder3InchWithoutRate", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Purchase\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "CurrentInventoryReport", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Stock Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReport", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReportProductWise", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "ShopSaleReportSummary", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "RetailTourismReceipt", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Retail Tourism Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "CompanyCommissionRetailTourismReceipt", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Retail Tourism Reports\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "POSDayEndClosingMalaysia", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Shop Activiites\\" + text;
			}
			else if ((global::Utility.Utility.blnIsLoyaltyClubOn && Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0 && Operators.CompareString(InvoiceType, "POSDayEndClosing", TextCompare: false) != 0 && Operators.CompareString(InvoiceType, "Purchase3InchGRN", TextCompare: false) != 0 && Operators.CompareString(InvoiceType, "STR3InchNew", TextCompare: false) != 0) ? true : false)
			{
				if ((Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice5InchWithDisc_LC.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC (With full Product Name).rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC (With full Product Name).rdlc", TextCompare: false) == 0))
				{
					ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\" + text;
				}
				else
				{
					ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
				}
			}
			else if (Operators.CompareString(InvoiceType, "POSDayEndClosing", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Shop Activiites\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "Purchase3InchGRN", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Purchase\\" + text;
			}
			else if (Operators.CompareString(InvoiceType, "STR3InchNew", TextCompare: false) == 0)
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Inventory Reports\\" + text;
			}
			else
			{
				ReportViewer1.LocalReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\" + text;
			}
			if (ReportViewer1.LocalReport.GetParameters().Count > 0)
			{
				CustomReceiptDesignerDal customReceiptDesignerDal = new CustomReceiptDesignerDal();
				DataTable all = customReceiptDesignerDal.GetAll();
				List<ReportParameter> list = new List<ReportParameter>();
				foreach (ReportParameterInfo parameter in ReportViewer1.LocalReport.GetParameters())
				{
					if (paramlist != null)
					{
						ReportParameter item = new ReportParameter(parameter.Name, paramlist[parameter.Name].ToString());
						list.Add(item);
					}
					if (Operators.CompareString(parameter.Name, "CaptionVisibility", TextCompare: false) == 0)
					{
						ReportParameter item2 = new ReportParameter("CaptionVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Caption'")[0]["Visibility"]))));
						list.Add(item2);
					}
					if (Operators.CompareString(parameter.Name, "CaptionFont", TextCompare: false) == 0)
					{
						ReportParameter item3 = new ReportParameter("CaptionFont", all.Select("[Label]='Receipt Caption'")[0]["Font"].ToString());
						list.Add(item3);
					}
					if (Operators.CompareString(parameter.Name, "CaptionSize", TextCompare: false) == 0)
					{
						ReportParameter item4 = new ReportParameter("CaptionSize", all.Select("[Label]='Receipt Caption'")[0]["Size"].ToString() + "pt");
						list.Add(item4);
					}
					if (Operators.CompareString(parameter.Name, "CaptionBold", TextCompare: false) == 0)
					{
						ReportParameter item5 = new ReportParameter("CaptionBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Caption'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item5);
					}
					if (Operators.CompareString(parameter.Name, "CaptionItalic", TextCompare: false) == 0)
					{
						ReportParameter item6 = new ReportParameter("CaptionItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Caption'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item6);
					}
					if (Operators.CompareString(parameter.Name, "CompanyNameVisibility", TextCompare: false) == 0)
					{
						ReportParameter item7 = new ReportParameter("CompanyNameVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Company Name'")[0]["Visibility"]))));
						list.Add(item7);
					}
					if (Operators.CompareString(parameter.Name, "CompanyNameFont", TextCompare: false) == 0)
					{
						ReportParameter item8 = new ReportParameter("CompanyNameFont", all.Select("[Label]='Company Name'")[0]["Font"].ToString());
						list.Add(item8);
					}
					if (Operators.CompareString(parameter.Name, "CompanyNameSize", TextCompare: false) == 0)
					{
						ReportParameter item9 = new ReportParameter("CompanyNameSize", all.Select("[Label]='Company Name'")[0]["Size"].ToString() + "pt");
						list.Add(item9);
					}
					if (Operators.CompareString(parameter.Name, "CompanyNameBold", TextCompare: false) == 0)
					{
						ReportParameter item10 = new ReportParameter("CompanyNameBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Company Name'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item10);
					}
					if (Operators.CompareString(parameter.Name, "CompanyNameItalic", TextCompare: false) == 0)
					{
						ReportParameter item11 = new ReportParameter("CompanyNameItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Company Name'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item11);
					}
					if (Operators.CompareString(parameter.Name, "AddressVisibility", TextCompare: false) == 0)
					{
						ReportParameter item12 = new ReportParameter("AddressVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Address'")[0]["Visibility"]))));
						list.Add(item12);
					}
					if (Operators.CompareString(parameter.Name, "AddressFont", TextCompare: false) == 0)
					{
						ReportParameter item13 = new ReportParameter("AddressFont", all.Select("[Label]='Address'")[0]["Font"].ToString());
						list.Add(item13);
					}
					if (Operators.CompareString(parameter.Name, "AddressSize", TextCompare: false) == 0)
					{
						ReportParameter item14 = new ReportParameter("AddressSize", all.Select("[Label]='Address'")[0]["Size"].ToString() + "pt");
						list.Add(item14);
					}
					if (Operators.CompareString(parameter.Name, "AddressBold", TextCompare: false) == 0)
					{
						ReportParameter item15 = new ReportParameter("AddressBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Address'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item15);
					}
					if (Operators.CompareString(parameter.Name, "AddressItalic", TextCompare: false) == 0)
					{
						ReportParameter item16 = new ReportParameter("AddressItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Address'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item16);
					}
					if (Operators.CompareString(parameter.Name, "STNNTNVisibility", TextCompare: false) == 0)
					{
						ReportParameter item17 = new ReportParameter("STNNTNVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='STN/NTN'")[0]["Visibility"]))));
						list.Add(item17);
					}
					if (Operators.CompareString(parameter.Name, "STNNTNFont", TextCompare: false) == 0)
					{
						ReportParameter item18 = new ReportParameter("STNNTNFont", all.Select("[Label]='STN/NTN'")[0]["Font"].ToString());
						list.Add(item18);
					}
					if (Operators.CompareString(parameter.Name, "STNNTNSize", TextCompare: false) == 0)
					{
						ReportParameter item19 = new ReportParameter("STNNTNSize", all.Select("[Label]='STN/NTN'")[0]["Size"].ToString() + "pt");
						list.Add(item19);
					}
					if (Operators.CompareString(parameter.Name, "STNNTNBold", TextCompare: false) == 0)
					{
						ReportParameter item20 = new ReportParameter("STNNTNBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='STN/NTN'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item20);
					}
					if (Operators.CompareString(parameter.Name, "STNNTNItalic", TextCompare: false) == 0)
					{
						ReportParameter item21 = new ReportParameter("STNNTNItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='STN/NTN'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item21);
					}
					if (Operators.CompareString(parameter.Name, "TaxFormationVisibility", TextCompare: false) == 0)
					{
						ReportParameter item22 = new ReportParameter("TaxFormationVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Tax Formation'")[0]["Visibility"]))));
						list.Add(item22);
					}
					if (Operators.CompareString(parameter.Name, "TaxFormationFont", TextCompare: false) == 0)
					{
						ReportParameter item23 = new ReportParameter("TaxFormationFont", all.Select("[Label]='Tax Formation'")[0]["Font"].ToString());
						list.Add(item23);
					}
					if (Operators.CompareString(parameter.Name, "TaxFormationSize", TextCompare: false) == 0)
					{
						ReportParameter item24 = new ReportParameter("TaxFormationSize", all.Select("[Label]='Tax Formation'")[0]["Size"].ToString() + "pt");
						list.Add(item24);
					}
					if (Operators.CompareString(parameter.Name, "TaxFormationBold", TextCompare: false) == 0)
					{
						ReportParameter item25 = new ReportParameter("TaxFormationBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Tax Formation'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item25);
					}
					if (Operators.CompareString(parameter.Name, "TaxFormationItalic", TextCompare: false) == 0)
					{
						ReportParameter item26 = new ReportParameter("TaxFormationItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Tax Formation'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item26);
					}
					if (Operators.CompareString(parameter.Name, "CandelaPOSVisibility", TextCompare: false) == 0)
					{
						ReportParameter item27 = new ReportParameter("CandelaPOSVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='POS Code'")[0]["Visibility"]))));
						list.Add(item27);
					}
					if (Operators.CompareString(parameter.Name, "CandelaPOSFont", TextCompare: false) == 0)
					{
						ReportParameter item28 = new ReportParameter("CandelaPOSFont", all.Select("[Label]='POS Code'")[0]["Font"].ToString());
						list.Add(item28);
					}
					if (Operators.CompareString(parameter.Name, "CandelaPOSSize", TextCompare: false) == 0)
					{
						ReportParameter item29 = new ReportParameter("CandelaPOSSize", all.Select("[Label]='POS Code'")[0]["Size"].ToString() + "pt");
						list.Add(item29);
					}
					if (Operators.CompareString(parameter.Name, "CandelaPOSBold", TextCompare: false) == 0)
					{
						ReportParameter item30 = new ReportParameter("CandelaPOSBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='POS Code'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item30);
					}
					if (Operators.CompareString(parameter.Name, "CandelaPOSItalic", TextCompare: false) == 0)
					{
						ReportParameter item31 = new ReportParameter("CandelaPOSItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='POS Code'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item31);
					}
					if (Operators.CompareString(parameter.Name, "MOPVisibility", TextCompare: false) == 0)
					{
						ReportParameter item32 = new ReportParameter("MOPVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='MOP'")[0]["Visibility"]))));
						list.Add(item32);
					}
					if (Operators.CompareString(parameter.Name, "MOPFont", TextCompare: false) == 0)
					{
						ReportParameter item33 = new ReportParameter("MOPFont", all.Select("[Label]='MOP'")[0]["Font"].ToString());
						list.Add(item33);
					}
					if (Operators.CompareString(parameter.Name, "MOPSize", TextCompare: false) == 0)
					{
						ReportParameter item34 = new ReportParameter("MOPSize", all.Select("[Label]='MOP'")[0]["Size"].ToString() + "pt");
						list.Add(item34);
					}
					if (Operators.CompareString(parameter.Name, "MOPBold", TextCompare: false) == 0)
					{
						ReportParameter item35 = new ReportParameter("MOPBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='MOP'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item35);
					}
					if (Operators.CompareString(parameter.Name, "MOPItalic", TextCompare: false) == 0)
					{
						ReportParameter item36 = new ReportParameter("MOPItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='MOP'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item36);
					}
					if (Operators.CompareString(parameter.Name, "ReceiptNoVisibility", TextCompare: false) == 0)
					{
						ReportParameter item37 = new ReportParameter("ReceiptNoVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt No'")[0]["Visibility"]))));
						list.Add(item37);
					}
					if (Operators.CompareString(parameter.Name, "ReceiptNoFont", TextCompare: false) == 0)
					{
						ReportParameter item38 = new ReportParameter("ReceiptNoFont", all.Select("[Label]='Receipt No'")[0]["Font"].ToString());
						list.Add(item38);
					}
					if (Operators.CompareString(parameter.Name, "ReceiptNoSize", TextCompare: false) == 0)
					{
						ReportParameter item39 = new ReportParameter("ReceiptNoSize", all.Select("[Label]='Receipt No'")[0]["Size"].ToString() + "pt");
						list.Add(item39);
					}
					if (Operators.CompareString(parameter.Name, "ReceiptNoBold", TextCompare: false) == 0)
					{
						ReportParameter item40 = new ReportParameter("ReceiptNoBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt No'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item40);
					}
					if (Operators.CompareString(parameter.Name, "ReceiptNoItalic", TextCompare: false) == 0)
					{
						ReportParameter item41 = new ReportParameter("ReceiptNoItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt No'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item41);
					}
					if (Operators.CompareString(parameter.Name, "SaleDateVisibility", TextCompare: false) == 0)
					{
						ReportParameter item42 = new ReportParameter("SaleDateVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sale Date'")[0]["Visibility"]))));
						list.Add(item42);
					}
					if (Operators.CompareString(parameter.Name, "SaleDateFont", TextCompare: false) == 0)
					{
						ReportParameter item43 = new ReportParameter("SaleDateFont", all.Select("[Label]='Sale Date'")[0]["Font"].ToString());
						list.Add(item43);
					}
					if (Operators.CompareString(parameter.Name, "SaleDateSize", TextCompare: false) == 0)
					{
						ReportParameter item44 = new ReportParameter("SaleDateSize", all.Select("[Label]='Sale Date'")[0]["Size"].ToString() + "pt");
						list.Add(item44);
					}
					if (Operators.CompareString(parameter.Name, "SaleDateBold", TextCompare: false) == 0)
					{
						ReportParameter item45 = new ReportParameter("SaleDateBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sale Date'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item45);
					}
					if (Operators.CompareString(parameter.Name, "SaleDateItalic", TextCompare: false) == 0)
					{
						ReportParameter item46 = new ReportParameter("SaleDateItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sale Date'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item46);
					}
					if (Operators.CompareString(parameter.Name, "CustomerNameVisibility", TextCompare: false) == 0)
					{
						ReportParameter item47 = new ReportParameter("CustomerNameVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Name'")[0]["Visibility"]))));
						list.Add(item47);
					}
					if (Operators.CompareString(parameter.Name, "CustomerNameFont", TextCompare: false) == 0)
					{
						ReportParameter item48 = new ReportParameter("CustomerNameFont", all.Select("[Label]='Customer Name'")[0]["Font"].ToString());
						list.Add(item48);
					}
					if (Operators.CompareString(parameter.Name, "CustomerNameSize", TextCompare: false) == 0)
					{
						ReportParameter item49 = new ReportParameter("CustomerNameSize", all.Select("[Label]='Customer Name'")[0]["Size"].ToString() + "pt");
						list.Add(item49);
					}
					if (Operators.CompareString(parameter.Name, "CustomerNameBold", TextCompare: false) == 0)
					{
						ReportParameter item50 = new ReportParameter("CustomerNameBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Name'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item50);
					}
					if (Operators.CompareString(parameter.Name, "CustomerNameItalic", TextCompare: false) == 0)
					{
						ReportParameter item51 = new ReportParameter("CustomerNameItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Name'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item51);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountPercVisibility", TextCompare: false) == 0)
					{
						ReportParameter item52 = new ReportParameter("ItemwiseDiscountPercVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount %'")[0]["Visibility"]))));
						list.Add(item52);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountPercFont", TextCompare: false) == 0)
					{
						ReportParameter item53 = new ReportParameter("ItemwiseDiscountPercFont", all.Select("[Label]='Product Discount %'")[0]["Font"].ToString());
						list.Add(item53);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountPercSize", TextCompare: false) == 0)
					{
						ReportParameter item54 = new ReportParameter("ItemwiseDiscountPercSize", all.Select("[Label]='Product Discount %'")[0]["Size"].ToString() + "pt");
						list.Add(item54);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountPercBold", TextCompare: false) == 0)
					{
						ReportParameter item55 = new ReportParameter("ItemwiseDiscountPercBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount %'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item55);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountPercItalic", TextCompare: false) == 0)
					{
						ReportParameter item56 = new ReportParameter("ItemwiseDiscountPercItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount %'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item56);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountValueVisibility", TextCompare: false) == 0)
					{
						ReportParameter item57 = new ReportParameter("ItemwiseDiscountValueVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount Value'")[0]["Visibility"]))));
						list.Add(item57);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountValueFont", TextCompare: false) == 0)
					{
						ReportParameter item58 = new ReportParameter("ItemwiseDiscountValueFont", all.Select("[Label]='Product Discount Value'")[0]["Font"].ToString());
						list.Add(item58);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountValueSize", TextCompare: false) == 0)
					{
						ReportParameter item59 = new ReportParameter("ItemwiseDiscountValueSize", all.Select("[Label]='Product Discount Value'")[0]["Size"].ToString() + "pt");
						list.Add(item59);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountValueBold", TextCompare: false) == 0)
					{
						ReportParameter item60 = new ReportParameter("ItemwiseDiscountValueBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount Value'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item60);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseDiscountValueItalic", TextCompare: false) == 0)
					{
						ReportParameter item61 = new ReportParameter("ItemwiseDiscountValueItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product Discount Value'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item61);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTPercVisibility", TextCompare: false) == 0)
					{
						ReportParameter item62 = new ReportParameter("ItemwiseGSTPercVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST %'")[0]["Visibility"]))));
						list.Add(item62);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTPercFont", TextCompare: false) == 0)
					{
						ReportParameter item63 = new ReportParameter("ItemwiseGSTPercFont", all.Select("[Label]='Product GST %'")[0]["Font"].ToString());
						list.Add(item63);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTPercSize", TextCompare: false) == 0)
					{
						ReportParameter item64 = new ReportParameter("ItemwiseGSTPercSize", all.Select("[Label]='Product GST %'")[0]["Size"].ToString() + "pt");
						list.Add(item64);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTPercBold", TextCompare: false) == 0)
					{
						ReportParameter item65 = new ReportParameter("ItemwiseGSTPercBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST %'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item65);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTPercItalic", TextCompare: false) == 0)
					{
						ReportParameter item66 = new ReportParameter("ItemwiseGSTPercItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST %'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item66);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTValueVisibility", TextCompare: false) == 0)
					{
						ReportParameter item67 = new ReportParameter("ItemwiseGSTValueVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST Value'")[0]["Visibility"]))));
						list.Add(item67);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTValueFont", TextCompare: false) == 0)
					{
						ReportParameter item68 = new ReportParameter("ItemwiseGSTValueFont", all.Select("[Label]='Product GST Value'")[0]["Font"].ToString());
						list.Add(item68);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTValueSize", TextCompare: false) == 0)
					{
						ReportParameter item69 = new ReportParameter("ItemwiseGSTValueSize", all.Select("[Label]='Product GST Value'")[0]["Size"].ToString() + "pt");
						list.Add(item69);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTValueBold", TextCompare: false) == 0)
					{
						ReportParameter item70 = new ReportParameter("ItemwiseGSTValueBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST Value'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item70);
					}
					if (Operators.CompareString(parameter.Name, "ItemwiseGSTValueItalic", TextCompare: false) == 0)
					{
						ReportParameter item71 = new ReportParameter("ItemwiseGSTValueItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Product GST Value'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item71);
					}
					if (Operators.CompareString(parameter.Name, "GrossTotalVisibility", TextCompare: false) == 0)
					{
						ReportParameter item72 = new ReportParameter("GrossTotalVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Gross Total'")[0]["Visibility"]))));
						list.Add(item72);
					}
					if (Operators.CompareString(parameter.Name, "GrossTotalFont", TextCompare: false) == 0)
					{
						ReportParameter item73 = new ReportParameter("GrossTotalFont", all.Select("[Label]='Gross Total'")[0]["Font"].ToString());
						list.Add(item73);
					}
					if (Operators.CompareString(parameter.Name, "GrossTotalSize", TextCompare: false) == 0)
					{
						ReportParameter item74 = new ReportParameter("GrossTotalSize", all.Select("[Label]='Gross Total'")[0]["Size"].ToString() + "pt");
						list.Add(item74);
					}
					if (Operators.CompareString(parameter.Name, "GrossTotalBold", TextCompare: false) == 0)
					{
						ReportParameter item75 = new ReportParameter("GrossTotalBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Gross Total'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item75);
					}
					if (Operators.CompareString(parameter.Name, "GrossTotalItalic", TextCompare: false) == 0)
					{
						ReportParameter item76 = new ReportParameter("GrossTotalItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Gross Total'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item76);
					}
					if (Operators.CompareString(parameter.Name, "CashVisibility", TextCompare: false) == 0)
					{
						ReportParameter item77 = new ReportParameter("CashVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Cash'")[0]["Visibility"]))));
						list.Add(item77);
					}
					if (Operators.CompareString(parameter.Name, "CashFont", TextCompare: false) == 0)
					{
						ReportParameter item78 = new ReportParameter("CashFont", all.Select("[Label]='Cash'")[0]["Font"].ToString());
						list.Add(item78);
					}
					if (Operators.CompareString(parameter.Name, "CashSize", TextCompare: false) == 0)
					{
						ReportParameter item79 = new ReportParameter("CashSize", all.Select("[Label]='Cash'")[0]["Size"].ToString() + "pt");
						list.Add(item79);
					}
					if (Operators.CompareString(parameter.Name, "CashBold", TextCompare: false) == 0)
					{
						ReportParameter item80 = new ReportParameter("CashBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Cash'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item80);
					}
					if (Operators.CompareString(parameter.Name, "CashItalic", TextCompare: false) == 0)
					{
						ReportParameter item81 = new ReportParameter("CashItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Cash'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item81);
					}
					if (Operators.CompareString(parameter.Name, "BalanceVisibility", TextCompare: false) == 0)
					{
						ReportParameter item82 = new ReportParameter("BalanceVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Balance'")[0]["Visibility"]))));
						list.Add(item82);
					}
					if (Operators.CompareString(parameter.Name, "BalanceFont", TextCompare: false) == 0)
					{
						ReportParameter item83 = new ReportParameter("BalanceFont", all.Select("[Label]='Balance'")[0]["Font"].ToString());
						list.Add(item83);
					}
					if (Operators.CompareString(parameter.Name, "BalanceSize", TextCompare: false) == 0)
					{
						ReportParameter item84 = new ReportParameter("BalanceSize", all.Select("[Label]='Balance'")[0]["Size"].ToString() + "pt");
						list.Add(item84);
					}
					if (Operators.CompareString(parameter.Name, "BalanceBold", TextCompare: false) == 0)
					{
						ReportParameter item85 = new ReportParameter("BalanceBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Balance'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item85);
					}
					if (Operators.CompareString(parameter.Name, "BalanceItalic", TextCompare: false) == 0)
					{
						ReportParameter item86 = new ReportParameter("BalanceItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Balance'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item86);
					}
					if (Operators.CompareString(parameter.Name, "DiscountVisibility", TextCompare: false) == 0)
					{
						ReportParameter item87 = new ReportParameter("DiscountVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Discount'")[0]["Visibility"]))));
						list.Add(item87);
					}
					if (Operators.CompareString(parameter.Name, "DiscountFont", TextCompare: false) == 0)
					{
						ReportParameter item88 = new ReportParameter("DiscountFont", all.Select("[Label]='Total Discount'")[0]["Font"].ToString());
						list.Add(item88);
					}
					if (Operators.CompareString(parameter.Name, "DiscountSize", TextCompare: false) == 0)
					{
						ReportParameter item89 = new ReportParameter("DiscountSize", all.Select("[Label]='Total Discount'")[0]["Size"].ToString() + "pt");
						list.Add(item89);
					}
					if (Operators.CompareString(parameter.Name, "DiscountBold", TextCompare: false) == 0)
					{
						ReportParameter item90 = new ReportParameter("DiscountBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Discount'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item90);
					}
					if (Operators.CompareString(parameter.Name, "DiscountItalic", TextCompare: false) == 0)
					{
						ReportParameter item91 = new ReportParameter("DiscountItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Discount'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item91);
					}
					if (Operators.CompareString(parameter.Name, "CustomerDiscountVisibility", TextCompare: false) == 0)
					{
						ReportParameter item92 = new ReportParameter("CustomerDiscountVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Discount'")[0]["Visibility"]))));
						list.Add(item92);
					}
					if (Operators.CompareString(parameter.Name, "CustomerDiscountFont", TextCompare: false) == 0)
					{
						ReportParameter item93 = new ReportParameter("CustomerDiscountFont", all.Select("[Label]='Customer Discount'")[0]["Font"].ToString());
						list.Add(item93);
					}
					if (Operators.CompareString(parameter.Name, "CustomerDiscountSize", TextCompare: false) == 0)
					{
						ReportParameter item94 = new ReportParameter("CustomerDiscountSize", all.Select("[Label]='Customer Discount'")[0]["Size"].ToString() + "pt");
						list.Add(item94);
					}
					if (Operators.CompareString(parameter.Name, "CustomerDiscountBold", TextCompare: false) == 0)
					{
						ReportParameter item95 = new ReportParameter("CustomerDiscountBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Discount'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item95);
					}
					if (Operators.CompareString(parameter.Name, "CustomerDiscountItalic", TextCompare: false) == 0)
					{
						ReportParameter item96 = new ReportParameter("CustomerDiscountItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Discount'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item96);
					}
					if (Operators.CompareString(parameter.Name, "AdjustmentVisibility", TextCompare: false) == 0)
					{
						ReportParameter item97 = new ReportParameter("AdjustmentVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Adjustment'")[0]["Visibility"]))));
						list.Add(item97);
					}
					if (Operators.CompareString(parameter.Name, "AdjustmentFont", TextCompare: false) == 0)
					{
						ReportParameter item98 = new ReportParameter("AdjustmentFont", all.Select("[Label]='Adjustment'")[0]["Font"].ToString());
						list.Add(item98);
					}
					if (Operators.CompareString(parameter.Name, "AdjustmentSize", TextCompare: false) == 0)
					{
						ReportParameter item99 = new ReportParameter("AdjustmentSize", all.Select("[Label]='Adjustment'")[0]["Size"].ToString() + "pt");
						list.Add(item99);
					}
					if (Operators.CompareString(parameter.Name, "AdjustmentBold", TextCompare: false) == 0)
					{
						ReportParameter item100 = new ReportParameter("AdjustmentBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Adjustment'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item100);
					}
					if (Operators.CompareString(parameter.Name, "AdjustmentItalic", TextCompare: false) == 0)
					{
						ReportParameter item101 = new ReportParameter("AdjustmentItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Adjustment'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item101);
					}
					if (Operators.CompareString(parameter.Name, "MarketingDiscountVisibility", TextCompare: false) == 0)
					{
						ReportParameter item102 = new ReportParameter("MarketingDiscountVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Disc'")[0]["Visibility"]))));
						list.Add(item102);
					}
					if (Operators.CompareString(parameter.Name, "MarketingDiscountFont", TextCompare: false) == 0)
					{
						ReportParameter item103 = new ReportParameter("MarketingDiscountFont", all.Select("[Label]='Receipt Disc'")[0]["Font"].ToString());
						list.Add(item103);
					}
					if (Operators.CompareString(parameter.Name, "MarketingDiscountSize", TextCompare: false) == 0)
					{
						ReportParameter item104 = new ReportParameter("MarketingDiscountSize", all.Select("[Label]='Receipt Disc'")[0]["Size"].ToString() + "pt");
						list.Add(item104);
					}
					if (Operators.CompareString(parameter.Name, "MarketingDiscountBold", TextCompare: false) == 0)
					{
						ReportParameter item105 = new ReportParameter("MarketingDiscountBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Disc'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item105);
					}
					if (Operators.CompareString(parameter.Name, "MarketingDiscountItalic", TextCompare: false) == 0)
					{
						ReportParameter item106 = new ReportParameter("MarketingDiscountItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Receipt Disc'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item106);
					}
					if (Operators.CompareString(parameter.Name, "SalesTaxVisibility", TextCompare: false) == 0)
					{
						ReportParameter item107 = new ReportParameter("SalesTaxVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Sales Tax'")[0]["Visibility"]))));
						list.Add(item107);
					}
					if (Operators.CompareString(parameter.Name, "SalesTaxFont", TextCompare: false) == 0)
					{
						ReportParameter item108 = new ReportParameter("SalesTaxFont", all.Select("[Label]='Total Sales Tax'")[0]["Font"].ToString());
						list.Add(item108);
					}
					if (Operators.CompareString(parameter.Name, "SalesTaxSize", TextCompare: false) == 0)
					{
						ReportParameter item109 = new ReportParameter("SalesTaxSize", all.Select("[Label]='Total Sales Tax'")[0]["Size"].ToString() + "pt");
						list.Add(item109);
					}
					if (Operators.CompareString(parameter.Name, "SalesTaxBold", TextCompare: false) == 0)
					{
						ReportParameter item110 = new ReportParameter("SalesTaxBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Sales Tax'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item110);
					}
					if (Operators.CompareString(parameter.Name, "SalesTaxItalic", TextCompare: false) == 0)
					{
						ReportParameter item111 = new ReportParameter("SalesTaxItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Sales Tax'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item111);
					}
					if (Operators.CompareString(parameter.Name, "PreviousBalanceVisibility", TextCompare: false) == 0)
					{
						ReportParameter item112 = new ReportParameter("PreviousBalanceVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Previous Balance'")[0]["Visibility"]))));
						list.Add(item112);
					}
					if (Operators.CompareString(parameter.Name, "NetTotalVisibility", TextCompare: false) == 0)
					{
						ReportParameter item113 = new ReportParameter("NetTotalVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Total'")[0]["Visibility"]))));
						list.Add(item113);
					}
					if (Operators.CompareString(parameter.Name, "NetTotalFont", TextCompare: false) == 0)
					{
						ReportParameter item114 = new ReportParameter("NetTotalFont", all.Select("[Label]='Net Total'")[0]["Font"].ToString());
						list.Add(item114);
					}
					if (Operators.CompareString(parameter.Name, "NetTotalSize", TextCompare: false) == 0)
					{
						ReportParameter item115 = new ReportParameter("NetTotalSize", all.Select("[Label]='Net Total'")[0]["Size"].ToString() + "pt");
						list.Add(item115);
					}
					if (Operators.CompareString(parameter.Name, "NetTotalBold", TextCompare: false) == 0)
					{
						ReportParameter item116 = new ReportParameter("NetTotalBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Total'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item116);
					}
					if (Operators.CompareString(parameter.Name, "NetTotalItalic", TextCompare: false) == 0)
					{
						ReportParameter item117 = new ReportParameter("NetTotalItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Total'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item117);
					}
					if (Operators.CompareString(parameter.Name, "PreviousBalanceFont", TextCompare: false) == 0)
					{
						ReportParameter item118 = new ReportParameter("PreviousBalanceFont", all.Select("[Label]='Previous Balance'")[0]["Font"].ToString());
						list.Add(item118);
					}
					if (Operators.CompareString(parameter.Name, "PreviousBalanceSize", TextCompare: false) == 0)
					{
						ReportParameter item119 = new ReportParameter("PreviousBalanceSize", all.Select("[Label]='Previous Balance'")[0]["Size"].ToString() + "pt");
						list.Add(item119);
					}
					if (Operators.CompareString(parameter.Name, "PreviousBalanceBold", TextCompare: false) == 0)
					{
						ReportParameter item120 = new ReportParameter("PreviousBalanceBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Previous Balance'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item120);
					}
					if (Operators.CompareString(parameter.Name, "PreviousBalanceItalic", TextCompare: false) == 0)
					{
						ReportParameter item121 = new ReportParameter("PreviousBalanceItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Previous Balance'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item121);
					}
					if (Operators.CompareString(parameter.Name, "CurrentInvoiceVisibility", TextCompare: false) == 0)
					{
						ReportParameter item122 = new ReportParameter("CurrentInvoiceVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Current Invoice'")[0]["Visibility"]))));
						list.Add(item122);
					}
					if (Operators.CompareString(parameter.Name, "CurrentInvoiceFont", TextCompare: false) == 0)
					{
						ReportParameter item123 = new ReportParameter("CurrentInvoiceFont", all.Select("[Label]='Current Invoice'")[0]["Font"].ToString());
						list.Add(item123);
					}
					if (Operators.CompareString(parameter.Name, "CurrentInvoiceSize", TextCompare: false) == 0)
					{
						ReportParameter item124 = new ReportParameter("CurrentInvoiceSize", all.Select("[Label]='Current Invoice'")[0]["Size"].ToString() + "pt");
						list.Add(item124);
					}
					if (Operators.CompareString(parameter.Name, "CurrentInvoiceBold", TextCompare: false) == 0)
					{
						ReportParameter item125 = new ReportParameter("CurrentInvoiceBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Current Invoice'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item125);
					}
					if (Operators.CompareString(parameter.Name, "CurrentInvoiceItalic", TextCompare: false) == 0)
					{
						ReportParameter item126 = new ReportParameter("CurrentInvoiceItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Current Invoice'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item126);
					}
					if (Operators.CompareString(parameter.Name, "TotalReceivableVisibility", TextCompare: false) == 0)
					{
						ReportParameter item127 = new ReportParameter("TotalReceivableVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Receivable'")[0]["Visibility"]))));
						list.Add(item127);
					}
					if (Operators.CompareString(parameter.Name, "TotalReceivableFont", TextCompare: false) == 0)
					{
						ReportParameter item128 = new ReportParameter("TotalReceivableFont", all.Select("[Label]='Total Receivable'")[0]["Font"].ToString());
						list.Add(item128);
					}
					if (Operators.CompareString(parameter.Name, "TotalReceivableSize", TextCompare: false) == 0)
					{
						ReportParameter item129 = new ReportParameter("TotalReceivableSize", all.Select("[Label]='Total Receivable'")[0]["Size"].ToString() + "pt");
						list.Add(item129);
					}
					if (Operators.CompareString(parameter.Name, "TotalReceivableBold", TextCompare: false) == 0)
					{
						ReportParameter item130 = new ReportParameter("TotalReceivableBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Receivable'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item130);
					}
					if (Operators.CompareString(parameter.Name, "TotalReceivableItalic", TextCompare: false) == 0)
					{
						ReportParameter item131 = new ReportParameter("TotalReceivableItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Total Receivable'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item131);
					}
					if (Operators.CompareString(parameter.Name, "CustomerReceiptVisibility", TextCompare: false) == 0)
					{
						ReportParameter item132 = new ReportParameter("CustomerReceiptVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Receipt'")[0]["Visibility"]))));
						list.Add(item132);
					}
					if (Operators.CompareString(parameter.Name, "CustomerReceiptFont", TextCompare: false) == 0)
					{
						ReportParameter item133 = new ReportParameter("CustomerReceiptFont", all.Select("[Label]='Customer Receipt'")[0]["Font"].ToString());
						list.Add(item133);
					}
					if (Operators.CompareString(parameter.Name, "CustomerReceiptSize", TextCompare: false) == 0)
					{
						ReportParameter item134 = new ReportParameter("CustomerReceiptSize", all.Select("[Label]='Customer Receipt'")[0]["Size"].ToString() + "pt");
						list.Add(item134);
					}
					if (Operators.CompareString(parameter.Name, "CustomerReceiptBold", TextCompare: false) == 0)
					{
						ReportParameter item135 = new ReportParameter("CustomerReceiptBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Receipt'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item135);
					}
					if (Operators.CompareString(parameter.Name, "CustomerReceiptItalic", TextCompare: false) == 0)
					{
						ReportParameter item136 = new ReportParameter("CustomerReceiptItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Customer Receipt'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item136);
					}
					if (Operators.CompareString(parameter.Name, "NetBalanceVisibility", TextCompare: false) == 0)
					{
						ReportParameter item137 = new ReportParameter("NetBalanceVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Balance'")[0]["Visibility"]))));
						list.Add(item137);
					}
					if (Operators.CompareString(parameter.Name, "NetBalanceFont", TextCompare: false) == 0)
					{
						ReportParameter item138 = new ReportParameter("NetBalanceFont", all.Select("[Label]='Net Balance'")[0]["Font"].ToString());
						list.Add(item138);
					}
					if (Operators.CompareString(parameter.Name, "NetBalanceSize", TextCompare: false) == 0)
					{
						ReportParameter item139 = new ReportParameter("NetBalanceSize", all.Select("[Label]='Net Balance'")[0]["Size"].ToString() + "pt");
						list.Add(item139);
					}
					if (Operators.CompareString(parameter.Name, "NetBalanceBold", TextCompare: false) == 0)
					{
						ReportParameter item140 = new ReportParameter("NetBalanceBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Balance'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item140);
					}
					if (Operators.CompareString(parameter.Name, "NetBalanceItalic", TextCompare: false) == 0)
					{
						ReportParameter item141 = new ReportParameter("NetBalanceItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Net Balance'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item141);
					}
					if (Operators.CompareString(parameter.Name, "SalespersonNameVisibility", TextCompare: false) == 0)
					{
						ReportParameter item142 = new ReportParameter("SalespersonNameVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sales Person Name'")[0]["Visibility"]))));
						list.Add(item142);
					}
					if (Operators.CompareString(parameter.Name, "SalespersonNameFont", TextCompare: false) == 0)
					{
						ReportParameter item143 = new ReportParameter("SalespersonNameFont", all.Select("[Label]='Sales Person Name'")[0]["Font"].ToString());
						list.Add(item143);
					}
					if (Operators.CompareString(parameter.Name, "SalespersonNameSize", TextCompare: false) == 0)
					{
						ReportParameter item144 = new ReportParameter("SalespersonNameSize", all.Select("[Label]='Sales Person Name'")[0]["Size"].ToString() + "pt");
						list.Add(item144);
					}
					if (Operators.CompareString(parameter.Name, "SalespersonNameBold", TextCompare: false) == 0)
					{
						ReportParameter item145 = new ReportParameter("SalespersonNameBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sales Person Name'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item145);
					}
					if (Operators.CompareString(parameter.Name, "SalespersonNameItalic", TextCompare: false) == 0)
					{
						ReportParameter item146 = new ReportParameter("SalespersonNameItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Sales Person Name'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item146);
					}
					if (Operators.CompareString(parameter.Name, "CommentsVisibility", TextCompare: false) == 0)
					{
						ReportParameter item147 = new ReportParameter("CommentsVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Comments'")[0]["Visibility"]))));
						list.Add(item147);
					}
					if (Operators.CompareString(parameter.Name, "CommentsFont", TextCompare: false) == 0)
					{
						ReportParameter item148 = new ReportParameter("CommentsFont", all.Select("[Label]='Comments'")[0]["Font"].ToString());
						list.Add(item148);
					}
					if (Operators.CompareString(parameter.Name, "CommentsSize", TextCompare: false) == 0)
					{
						ReportParameter item149 = new ReportParameter("CommentsSize", all.Select("[Label]='Comments'")[0]["Size"].ToString() + "pt");
						list.Add(item149);
					}
					if (Operators.CompareString(parameter.Name, "CommentsBold", TextCompare: false) == 0)
					{
						ReportParameter item150 = new ReportParameter("CommentsBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Comments'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item150);
					}
					if (Operators.CompareString(parameter.Name, "CommentsItalic", TextCompare: false) == 0)
					{
						ReportParameter item151 = new ReportParameter("CommentsItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Comments'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item151);
					}
					if (Operators.CompareString(parameter.Name, "FooterVisibility", TextCompare: false) == 0)
					{
						ReportParameter item152 = new ReportParameter("FooterVisibility", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Footer'")[0]["Visibility"]))));
						list.Add(item152);
					}
					if (Operators.CompareString(parameter.Name, "FooterFont", TextCompare: false) == 0)
					{
						ReportParameter item153 = new ReportParameter("FooterFont", all.Select("[Label]='Footer'")[0]["Font"].ToString());
						list.Add(item153);
					}
					if (Operators.CompareString(parameter.Name, "FooterSize", TextCompare: false) == 0)
					{
						ReportParameter item154 = new ReportParameter("FooterSize", all.Select("[Label]='Footer'")[0]["Size"].ToString() + "pt");
						list.Add(item154);
					}
					if (Operators.CompareString(parameter.Name, "FooterBold", TextCompare: false) == 0)
					{
						ReportParameter item155 = new ReportParameter("FooterBold", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Footer'")[0]["Bold"])), "Bold", "Default").ToString());
						list.Add(item155);
					}
					if (Operators.CompareString(parameter.Name, "FooterItalic", TextCompare: false) == 0)
					{
						ReportParameter item156 = new ReportParameter("FooterItalic", Interaction.IIf(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(all.Select("[Label]='Footer'")[0]["Italic"])), "Italic", "Default").ToString());
						list.Add(item156);
					}
					if (Operators.CompareString(parameter.Name, "NumberToWord", TextCompare: false) == 0)
					{
						ReportParameter item157 = new ReportParameter("NumberToWord", AmountInWords);
						list.Add(item157);
					}
					else if (Operators.CompareString(parameter.Name, "HideDetail", TextCompare: false) == 0)
					{
						ReportParameter item158 = new ReportParameter("HideDetail", Conversions.ToString(HideDetail));
						list.Add(item158);
					}
					else if (Operators.CompareString(parameter.Name, "PrdImagePath", TextCompare: false) == 0)
					{
						ReportParameter item159 = new ReportParameter("PrdImagePath", Application.StartupPath + "\\Images\\Products\\".ToString());
						list.Add(item159);
					}
					else if (Operators.CompareString(parameter.Name, "User_ID", TextCompare: false) == 0)
					{
						ReportParameter item160 = new ReportParameter("User_ID", ModUtlVariables.gObjUserInfo.UserID.ToString());
						list.Add(item160);
					}
					else if (Operators.CompareString(parameter.Name, "EnforceCustomerLimit", TextCompare: false) == 0)
					{
						ReportParameter item161 = new ReportParameter("EnforceCustomerLimit", Interaction.IIf(string.IsNullOrEmpty(global::Utility.Utility.GetSystemConfigurationValue("EnforceCustomerInfo").ToString().Trim()), 0, global::Utility.Utility.GetSystemConfigurationValue("EnforceCustomerInfo").ToString()).ToString());
						list.Add(item161);
					}
					else if (Operators.CompareString(parameter.Name, "ImagePath", TextCompare: false) == 0)
					{
						if (ModUtlVariables.IsSecondryPrinter)
						{
							ReportParameter item162 = new ReportParameter("ImagePath", ModUtlVariables.gstrReportPath + "\\Sales Reports\\Sales Invoices\\SecondryLogo\\");
							list.Add(item162);
						}
						else
						{
							ReportParameter item163 = new ReportParameter("ImagePath", ModUtlVariables.gstrReportPath + "\\Sales Reports\\Sales Invoices\\");
							list.Add(item163);
						}
					}
					else if (Operators.CompareString(parameter.Name, "PrintCustomerInfoOnSalesReceipt", TextCompare: false) == 0)
					{
						if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
						{
							bool flag = Conversions.ToBoolean(Interaction.IIf((Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PrintCustomer''sInfoOnSalesReceipt").ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PrintCustomer''sInfoOnSalesReceipt").ToString()), false, Conversions.ToBoolean(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PrintCustomer''sInfoOnSalesReceipt").ToString())));
							ReportParameter item164 = new ReportParameter("PrintCustomerInfoOnSalesReceipt", Conversions.ToString(flag));
							list.Add(item164);
						}
						else
						{
							ReportParameter item165 = new ReportParameter("PrintCustomerInfoOnSalesReceipt", Conversions.ToString(Value: true));
							list.Add(item165);
						}
					}
					else if (Operators.CompareString(parameter.Name, "SR22QRCode", TextCompare: false) == 0)
					{
						string qRCodeStringForSR = getQRCodeStringForSR22(InvoiceId, ShopId);
						QRCodeEncoder qRCodeEncoder = new QRCodeEncoder();
						Bitmap instance = qRCodeEncoder.Encode(qRCodeStringForSR);
						object obj = new MemoryStream();
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(obj),
							ImageFormat.Png
						};
						object[] arguments = array;
						bool[] array2 = new bool[2] { true, false };
						NewLateBinding.LateCall(instance, null, "Save", arguments, null, null, array2, IgnoreReturn: true);
						if (array2[0])
						{
							obj = RuntimeHelpers.GetObjectValue(array[0]);
						}
						object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ToArray", new object[0], null, null, null));
						ReportParameter item166 = new ReportParameter("SR22QRCode", Convert.ToBase64String((byte[])objectValue));
						list.Add(item166);
					}
					else if (Operators.CompareString(parameter.Name, "QRFBRInvoice", TextCompare: false) == 0)
					{
						string fBRInvoiceNo = getFBRInvoiceNo(InvoiceId, ShopId);
						fBRInvoiceNo = Conversions.ToString(Interaction.IIf(Operators.CompareString(fBRInvoiceNo, "9999999-SYNCED", TextCompare: false) == 0, "", fBRInvoiceNo));
						QRCodeEncoder qRCodeEncoder2 = new QRCodeEncoder();
						Bitmap instance2 = qRCodeEncoder2.Encode(fBRInvoiceNo);
						object obj2 = new MemoryStream();
						object[] array3 = new object[2]
						{
							RuntimeHelpers.GetObjectValue(obj2),
							ImageFormat.Png
						};
						object[] arguments2 = array3;
						bool[] array2 = new bool[2] { true, false };
						NewLateBinding.LateCall(instance2, null, "Save", arguments2, null, null, array2, IgnoreReturn: true);
						if (array2[0])
						{
							obj2 = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj2, null, "ToArray", new object[0], null, null, null));
						ReportParameter item167 = new ReportParameter("QRFBRInvoice", Convert.ToBase64String((byte[])objectValue2));
						list.Add(item167);
					}
					else if (Operators.CompareString(parameter.Name, "IsManualFBRItem", TextCompare: false) == 0)
					{
						ReportParameter item168 = new ReportParameter("IsManualFBRItem", Conversions.ToString(Convert.ToInt32(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "FBRPOSServiceFeeItem"))));
						list.Add(item168);
					}
					else if (Operators.CompareString(parameter.Name, "QRFBRInvoice1", TextCompare: false) == 0)
					{
						string fBRInvoiceNo2 = getFBRInvoiceNo(InvoiceId, ShopId, "Desc");
						if (fBRInvoiceNo2 != null)
						{
							fBRInvoiceNo2 = Conversions.ToString(Interaction.IIf(Operators.CompareString(fBRInvoiceNo2, "9999999-SYNCED", TextCompare: false) == 0, "", fBRInvoiceNo2));
							QRCodeEncoder qRCodeEncoder3 = new QRCodeEncoder();
							Bitmap instance3 = qRCodeEncoder3.Encode(fBRInvoiceNo2);
							object obj3 = new MemoryStream();
							object[] array3 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(obj3),
								ImageFormat.Png
							};
							object[] arguments3 = array3;
							bool[] array2 = new bool[2] { true, false };
							NewLateBinding.LateCall(instance3, null, "Save", arguments3, null, null, array2, IgnoreReturn: true);
							if (array2[0])
							{
								obj3 = RuntimeHelpers.GetObjectValue(array3[0]);
							}
							object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj3, null, "ToArray", new object[0], null, null, null));
							ReportParameter item169 = new ReportParameter("QRFBRInvoice1", Convert.ToBase64String((byte[])objectValue3));
							list.Add(item169);
							ReportParameter item170 = new ReportParameter("FBRInvoiceNo1", fBRInvoiceNo2);
							list.Add(item170);
						}
						else
						{
							ReportParameter item171 = new ReportParameter("QRFBRInvoice1", "");
							list.Add(item171);
							ReportParameter item172 = new ReportParameter("FBRInvoiceNo1", "");
							list.Add(item172);
						}
					}
					else if (Operators.CompareString(parameter.Name, "QRFBRInvoice2", TextCompare: false) == 0)
					{
						string fBRInvoiceNo3 = getFBRInvoiceNo(InvoiceId, ShopId, "Asc");
						if (fBRInvoiceNo3 != null)
						{
							fBRInvoiceNo3 = Conversions.ToString(Interaction.IIf(Operators.CompareString(fBRInvoiceNo3, "9999999-SYNCED", TextCompare: false) == 0, "", fBRInvoiceNo3));
							QRCodeEncoder qRCodeEncoder4 = new QRCodeEncoder();
							Bitmap instance4 = qRCodeEncoder4.Encode(fBRInvoiceNo3);
							object obj4 = new MemoryStream();
							object[] array3 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(obj4),
								ImageFormat.Png
							};
							object[] arguments4 = array3;
							bool[] array2 = new bool[2] { true, false };
							NewLateBinding.LateCall(instance4, null, "Save", arguments4, null, null, array2, IgnoreReturn: true);
							if (array2[0])
							{
								obj4 = RuntimeHelpers.GetObjectValue(array3[0]);
							}
							object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj4, null, "ToArray", new object[0], null, null, null));
							ReportParameter item173 = new ReportParameter("QRFBRInvoice2", Convert.ToBase64String((byte[])objectValue4));
							list.Add(item173);
							ReportParameter item174 = new ReportParameter("FBRInvoiceNo2", fBRInvoiceNo3);
							list.Add(item174);
						}
						else
						{
							ReportParameter item175 = new ReportParameter("QRFBRInvoice2", "");
							list.Add(item175);
							ReportParameter item176 = new ReportParameter("FBRInvoiceNo2", "");
							list.Add(item176);
						}
					}
					else if (Operators.CompareString(parameter.Name, "ServiceFee", TextCompare: false) == 0)
					{
						FBRServiceFee = Conversions.ToInteger(getTaxDetail(InvoiceId, ShopId));
						ReportParameter item177 = new ReportParameter("ServiceFee", Conversions.ToString(FBRServiceFee));
						list.Add(item177);
					}
					else if (Operators.CompareString(parameter.Name, "BillBarCode", TextCompare: false) == 0)
					{
						BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
						barcodeProfessional.AutoSize = true;
						barcodeProfessional.Symbology = Symbology.Code128;
						barcodeProfessional.BarHeight = 0.4000000059604645;
						barcodeProfessional.Width = 1.0;
						string text2 = new string('0', checked(6 - Strings.Len(InvoiceId))) + Conversions.ToString(InvoiceId);
						barcodeProfessional.Code = text2.ToString();
						barcodeProfessional.DisplayCode = false;
						ReportParameter item178 = new ReportParameter("BillBarCode", Convert.ToBase64String(barcodeProfessional.GetBarcodeImage(ImageFormat.Png)));
						list.Add(item178);
					}
					else if (Operators.CompareString(parameter.Name, "GenericBarcode", TextCompare: false) == 0)
					{
						BarcodeProfessional barcodeProfessional2 = new BarcodeProfessional();
						barcodeProfessional2.AutoSize = true;
						barcodeProfessional2.Symbology = Symbology.Code128;
						barcodeProfessional2.BarHeight = 0.4000000059604645;
						barcodeProfessional2.Width = 1.0;
						string text3 = genericBarcodeString;
						barcodeProfessional2.Code = text3.ToString();
						barcodeProfessional2.DisplayCode = false;
						ReportParameter item179 = new ReportParameter("GenericBarcode", Convert.ToBase64String(barcodeProfessional2.GetBarcodeImage(ImageFormat.Png)));
						list.Add(item179);
					}
					else if (Operators.CompareString(parameter.Name, "NetCashSales", TextCompare: false) == 0)
					{
						BarcodeProfessional barcodeProfessional3 = new BarcodeProfessional();
						barcodeProfessional3.AutoSize = true;
						barcodeProfessional3.Symbology = Symbology.Code128;
						barcodeProfessional3.BarHeight = 0.4000000059604645;
						barcodeProfessional3.Width = 1.0;
						string text4 = genericBarcodeString;
						barcodeProfessional3.Code = text4.ToString();
						barcodeProfessional3.DisplayCode = false;
						ReportParameter item180 = new ReportParameter("NetCashSales", Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(paramlist["NetCashSales"])), 2));
						list.Add(item180);
					}
					else if (Operators.CompareString(parameter.Name, "CustomerCreditSales", TextCompare: false) == 0)
					{
						BarcodeProfessional barcodeProfessional4 = new BarcodeProfessional();
						barcodeProfessional4.AutoSize = true;
						barcodeProfessional4.Symbology = Symbology.Code128;
						barcodeProfessional4.BarHeight = 0.4000000059604645;
						barcodeProfessional4.Width = 1.0;
						string text5 = genericBarcodeString;
						barcodeProfessional4.Code = text5.ToString();
						barcodeProfessional4.DisplayCode = false;
						ReportParameter item181 = new ReportParameter("CustomerCreditSales", Conversions.ToString(Convert.ToDouble(RuntimeHelpers.GetObjectValue(paramlist["CustomerCreditSales"]))));
						list.Add(item181);
					}
					else if (Operators.CompareString(parameter.Name, "CreditCardSales", TextCompare: false) == 0)
					{
						BarcodeProfessional barcodeProfessional5 = new BarcodeProfessional();
						barcodeProfessional5.AutoSize = true;
						barcodeProfessional5.Symbology = Symbology.Code128;
						barcodeProfessional5.BarHeight = 0.4000000059604645;
						barcodeProfessional5.Width = 1.0;
						string text6 = genericBarcodeString;
						barcodeProfessional5.Code = text6.ToString();
						barcodeProfessional5.DisplayCode = false;
						ReportParameter item182 = new ReportParameter("CreditCardSales", Conversions.ToString(Convert.ToDouble(RuntimeHelpers.GetObjectValue(paramlist["CreditCardSales"]))));
						list.Add(item182);
					}
					else if (Operators.CompareString(parameter.Name, "Table", TextCompare: false) == 0)
					{
						ReportParameter item183 = new ReportParameter("Table", TableName);
						list.Add(item183);
					}
					else if (Operators.CompareString(parameter.Name, "DeliveryMan", TextCompare: false) == 0)
					{
						HomeDeliveryMan = Conversions.ToString(Interaction.IIf(Operators.CompareString(HomeDeliveryMan, string.Empty, TextCompare: false) == 0, "--Select--", HomeDeliveryMan));
						ReportParameter item184 = new ReportParameter("DeliveryMan", HomeDeliveryMan);
						list.Add(item184);
					}
					else if (Operators.CompareString(parameter.Name, "QtyRound", TextCompare: false) == 0)
					{
						ReportParameter item185 = new ReportParameter("QtyRound", Conversions.ToString(global::Utility.Utility.gintQtyRound));
						list.Add(item185);
					}
					else if (Operators.CompareString(parameter.Name, "ResturantType", TextCompare: false) == 0)
					{
						ReportParameter item186 = new ReportParameter("ResturantType", ResturantType);
						list.Add(item186);
					}
					else if (Operators.CompareString(parameter.Name, "PrintRelatedItems", TextCompare: false) == 0)
					{
						ReportParameter item187 = new ReportParameter("PrintRelatedItems", Conversions.ToString(Convert.ToBoolean(RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gblnRestaurant_Sales & ModUtlVariables.gblnIsTouchViewSales, true, false)))));
						list.Add(item187);
					}
					else if (Operators.CompareString(parameter.Name, "EnteredUser", TextCompare: false) == 0)
					{
						ReportParameter item188 = new ReportParameter("EnteredUser", ModUtlVariables.gObjUserInfo.UserName);
						list.Add(item188);
					}
					else if (Operators.CompareString(parameter.Name, "ServiceCharges", TextCompare: false) == 0)
					{
						double num = 0.0;
						try
						{
							if (ModUtlVariables.gblnRestaurant_Sales & (Operators.CompareString(InvoiceType, "Kitchen Invoice", TextCompare: false) != 0))
							{
								string strSql = ((Operators.CompareString(InvoiceType, "ProvisionalBill", TextCompare: false) != 0) ? ("select isnull(si.Unit_price,0) as ServiceCharge from tblSalesLineItems si where  si.sale_id = " + Conversions.ToString(InvoiceId) + " and si.shop_id = " + Conversions.ToString(ShopId) + " and si.Product_Item_ID = " + global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem") + " and si.qty <> 0 ") : ((TableID != 0) ? ("select isnull(si.Unit_price,0) as ServiceCharge from tblSalesLineItemsHolding si inner join tblSalesHolding s on s.Sale_id = si.sale_id and s.shop_id = si.shop_id  where  s.TableId = " + Conversions.ToString(TableID) + " and s.shop_id = " + Conversions.ToString(ShopId) + " and si.Product_Item_ID = " + global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem") + " ") : ("select isnull(si.Unit_price,0) as ServiceCharge from tblSalesLineItemsHolding si inner join tblSalesHolding s on s.Sale_id = si.sale_id and s.shop_id = si.shop_id  where  s.sale_id = " + Conversions.ToString(InvoiceId) + " and s.shop_id = " + Conversions.ToString(ShopId) + " and si.Product_Item_ID = " + global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem") + " ")));
								DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
								num = ((dataRow != null) ? Conversions.ToDouble(dataRow["ServiceCharge"]) : 0.0);
							}
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							ProjectData.ClearProjectError();
						}
						ReportParameter item189 = new ReportParameter("ServiceCharges", Conversions.ToString(num));
						list.Add(item189);
					}
					else if (Operators.CompareString(parameter.Name, "AmountRound", TextCompare: false) == 0)
					{
						ReportParameter item190 = new ReportParameter("AmountRound", Conversions.ToString(global::Utility.Utility.gintAmountRound));
						list.Add(item190);
					}
					else if (Operators.CompareString(parameter.Name, "ShowCustomerLedger", TextCompare: false) == 0)
					{
						bool flag2 = Conversions.ToBoolean(Interaction.IIf((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintCustomerLedger").ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("PrintCustomerLedger").ToString()), false, Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("PrintCustomerLedger").ToString())));
						ReportParameter item191 = new ReportParameter("ShowCustomerLedger", Conversions.ToString(flag2));
						list.Add(item191);
					}
					else if (Operators.CompareString(parameter.Name, "ApplyUrduFont", TextCompare: false) == 0)
					{
						bool flag3 = Conversions.ToBoolean(Interaction.IIf((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyUrduFont").ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("ApplyUrduFont").ToString()), false, Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ApplyUrduFont").ToString())));
						ReportParameter item192 = new ReportParameter("ApplyUrduFont", Conversions.ToString(flag3));
						list.Add(item192);
					}
					else if (Operators.CompareString(parameter.Name, "ShowTagPrice", TextCompare: false) == 0)
					{
						if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
						{
							bool flag4 = Conversions.ToBoolean(Interaction.IIf((Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsShowTagPrice").ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsShowTagPrice").ToString()), false, Conversions.ToBoolean(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsShowTagPrice").ToString())));
							ReportParameter item193 = new ReportParameter("ShowTagPrice", Conversions.ToString(flag4));
							list.Add(item193);
						}
						else
						{
							ReportParameter item194 = new ReportParameter("ShowTagPrice", Conversions.ToString(Value: true));
							list.Add(item194);
						}
					}
					else if (Operators.CompareString(parameter.Name, "ShowTenderInformation", TextCompare: false) == 0)
					{
						bool flag5 = Conversions.ToBoolean(Interaction.IIf((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowTenderInformation").ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("ShowTenderInformation").ToString()), false, Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ShowTenderInformation").ToString())));
						ReportParameter item195 = new ReportParameter("ShowTenderInformation", Conversions.ToString(flag5));
						list.Add(item195);
					}
					else if (Operators.CompareString(parameter.Name, "PointsLedger", TextCompare: false) == 0)
					{
						ReportParameter item196 = new ReportParameter("PointsLedger", Conversions.ToString(PointsLedger));
						list.Add(item196);
					}
					else if (Operators.CompareString(parameter.Name, "ShowDuplicate", TextCompare: false) == 0)
					{
						if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DuplicateInvoice").ToUpper(), "TRUE", TextCompare: false) == 0) & (Mode == 1))
						{
							ReportParameter item197 = new ReportParameter("ShowDuplicate", Conversions.ToString(Value: true));
							list.Add(item197);
						}
						else
						{
							ReportParameter item198 = new ReportParameter("ShowDuplicate", Conversions.ToString(Value: false));
							list.Add(item198);
						}
					}
					else if (Operators.CompareString(parameter.Name, "IsPriceIncludesVat", TextCompare: false) == 0)
					{
						bool flag6 = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						object obj5 = 0;
						if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
						{
							obj5 = ((ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT") != null) ? ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT").ToString() : "0");
							flag6 = (Operators.ConditionalCompareObjectEqual(obj5, "0", TextCompare: false) ? Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)) : (Operators.ConditionalCompareObjectEqual(obj5, "1", TextCompare: false) ? true : false));
						}
						ReportParameter item199 = new ReportParameter("IsPriceIncludesVat", Conversions.ToString(flag6));
						list.Add(item199);
					}
				}
				ReportViewer1.LocalReport.SetParameters(list);
			}
			if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
			{
				FlagId = 0;
			}
			else
			{
				FlagId = 1;
			}
			if (!InvConSTr.Contains("Initial Catalog"))
			{
				InvConSTr = global::Utility.Utility.SymmetricEncryption.Decrypt(InvConSTr, "f");
			}
			DataTable dataTable = new DataTable();
			if (Operators.CompareString(text, "Sales Invoices\\3inchDualInvoiceForMalaysia.rdlc", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("exec spSalesTaxInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter.Fill(dataTable2);
				ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable2);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter("exec spTaxSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
				DataTable dataTable3 = new DataTable();
				sqlDataAdapter2.Fill(dataTable3);
				ReportDataSource reportDataSource = new ReportDataSource();
				reportDataSource = new ReportDataSource("newCandelaDataset_spTaxSummary", dataTable3);
				ReportViewer1.LocalReport.DataSources.Add(reportDataSource);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagement", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPOSCashManagment ", paramlist["POSCashID"]), ","), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopIDPOS"]))), "")), InvConSTr);
				DataTable dataTable4 = new DataTable();
				sqlDataAdapter3.Fill(dataTable4);
				ReportDataSource1 = new ReportDataSource("DataSet2", dataTable4);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				DateTime dateTime = default(DateTime);
				DateTime dateTime2 = default(DateTime);
				string text7 = default(string);
				if (dataTable4.Rows.Count > 0)
				{
					dateTime = Conversions.ToDate(dataTable4.Rows[0]["OpeningTime"]);
					dateTime2 = Conversions.ToDate(dataTable4.Rows[0]["End_Date"]);
					text7 = Conversions.ToString(dataTable4.Rows[0]["POSCode"]);
				}
				SqlDataAdapter sqlDataAdapter4 = new SqlDataAdapter("exec spPOSCashTenders " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopIDPOS"]))) + ",'" + paramlist["POSCode"].ToString() + "','" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "'", InvConSTr);
				DataTable dataTable5 = new DataTable();
				sqlDataAdapter4.Fill(dataTable5);
				ReportDataSource reportDataSource2 = new ReportDataSource();
				reportDataSource2 = new ReportDataSource("DataSet3", dataTable5);
				ReportViewer1.LocalReport.DataSources.Add(reportDataSource2);
				SqlDataAdapter sqlDataAdapter5 = new SqlDataAdapter("exec spPOSSaleDetails '" + text7 + "'," + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopIDPOS"]))) + ",'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "'", InvConSTr);
				DataTable dataTable6 = new DataTable();
				sqlDataAdapter5.Fill(dataTable6);
				ReportDataSource reportDataSource3 = new ReportDataSource();
				reportDataSource3 = new ReportDataSource("DataSet4", dataTable6);
				ReportViewer1.LocalReport.DataSources.Add(reportDataSource3);
				SqlDataAdapter sqlDataAdapter6 = new SqlDataAdapter("exec spPOSLineItemDetail '" + text7 + "'," + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopIDPOS"]))) + ",'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "'", InvConSTr);
				DataTable dataTable7 = new DataTable();
				sqlDataAdapter6.Fill(dataTable7);
				ReportDataSource reportDataSource4 = new ReportDataSource();
				reportDataSource4 = new ReportDataSource("DataSet5", dataTable7);
				ReportViewer1.LocalReport.DataSources.Add(reportDataSource4);
			}
			else if (Operators.CompareString(InvoiceType, "STRReportGRN", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter7 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec uspSelectSTRReportGRN '", paramlist["BatchNo"]), "', "), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["shopId"])))), InvConSTr);
				DataTable dataTable8 = new DataTable();
				sqlDataAdapter7.Fill(dataTable8);
				ReportDataSource1 = new ReportDataSource("DataSet1", dataTable8);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
			}
			else if (Operators.CompareString(InvoiceType, "CustomerLedger3inch", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter8 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec uspCustomerLedgerReport '", paramlist["CustomerCode"]), "', '"), paramlist["SFrom"]), "', '"), paramlist["STo"]), "'")), InvConSTr);
				DataTable dataTable9 = new DataTable();
				sqlDataAdapter8.Fill(dataTable9);
				ReportDataSource1 = new ReportDataSource("DataSet1", dataTable9);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
			}
			else if (Operators.CompareString(InvoiceType, "DailyZ01Report", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter9 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec uspSelectZ1SalesValue '", paramlist["startDate"]), "','"), paramlist["endDate"]), "',"), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["shopId"]))), "")), InvConSTr);
				DataTable dataTable10 = new DataTable();
				sqlDataAdapter9.Fill(dataTable10);
				ReportDataSource1 = new ReportDataSource("DataSet0", dataTable10);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
				SqlDataAdapter sqlDataAdapter10 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec uspSelectZ1GiftCardSales '", paramlist["startDate"]), "','"), paramlist["endDate"]), "',"), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["shopId"]))), "")), InvConSTr);
				DataTable dataTable11 = new DataTable();
				sqlDataAdapter10.Fill(dataTable11);
				ReportDataSource1 = new ReportDataSource("DataSet1", dataTable11);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
				SqlDataAdapter sqlDataAdapter11 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec uspSelectz1TenderDetails '", paramlist["startDate"]), "','"), paramlist["endDate"]), "',"), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["shopId"]))), "")), InvConSTr);
				DataTable dataTable12 = new DataTable();
				sqlDataAdapter11.Fill(dataTable12);
				ReportDataSource1 = new ReportDataSource("DataSet2", dataTable12);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				ReportViewer1.Update();
				ReportViewer1.RefreshReport();
			}
			else if (Operators.CompareString(InvoiceType, "POSCashManagementSkimmed", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter12 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPOSCashManagmentSkimmed ", paramlist["POSCashIDSkimmed"]), ","), Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopIDSkimmed"]))), "")), InvConSTr);
				DataTable dataTable13 = new DataTable();
				sqlDataAdapter12.Fill(dataTable13);
				ReportDataSource1 = new ReportDataSource("DataSet5", dataTable13);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
			}
			else if ((Operators.CompareString(InvoiceType, "CustomerOrder3inch", TextCompare: false) == 0) | (Operators.CompareString(InvoiceType, "CustomerOrder3inchEnhanced", TextCompare: false) == 0))
			{
				SqlDataAdapter sqlDataAdapter13 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spSaleAdvanceOrder ", paramlist["RefNo"]), ","), paramlist["ShopID"]), "")), InvConSTr);
				DataTable dataTable14 = new DataTable();
				sqlDataAdapter13.Fill(dataTable14);
				ReportDataSource1 = new ReportDataSource("DataSetCustomerOrder", dataTable14);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				SqlDataAdapter sqlDataAdapter14 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec SpAdvanceOrderDetail ", paramlist["RefNo"]), ","), paramlist["ShopID"]), "")), InvConSTr);
				DataTable dataTable15 = new DataTable();
				sqlDataAdapter14.Fill(dataTable15);
				ReportDataSource reportDataSource5 = new ReportDataSource();
				reportDataSource5 = new ReportDataSource("DataSetAdvanceOrderDetail", dataTable15);
				ReportViewer1.LocalReport.DataSources.Add(reportDataSource5);
			}
			else if (Operators.CompareString(InvoiceType, "CustomerCash3Inch", TextCompare: false) == 0)
			{
				SqlDataAdapter sqlDataAdapter15 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec SpCustomerRecept ", paramlist["ReceiptNoCust"]), ","), paramlist["ShopIDCust"]), ","), paramlist["Transaction_type"]), "")), InvConSTr);
				DataTable dataTable16 = new DataTable();
				sqlDataAdapter15.Fill(dataTable16);
				ReportDataSource1 = new ReportDataSource("newCandelaDataset_CustomerCash", dataTable16);
				ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
			}
			else if (Operators.CompareString(InvoiceType, "AccountTransactionsReport", TextCompare: false) != 0)
			{
				if (Operators.CompareString(InvoiceType, "strRequestReport3inch", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter16 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec SpStrRequestReport ", paramlist["STRID"]), ","), paramlist["ShopID"]), "")), InvConSTr);
					DataTable dataTable17 = new DataTable();
					sqlDataAdapter16.Fill(dataTable17);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset_CustomerCash", dataTable17);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "Supplier3Inch", TextCompare: false) == 0)
				{
					DataTable dataSourceValue = new DataTable();
					ReportDataSource1 = new ReportDataSource("DataSet1", dataSourceValue);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "CustomerOrderNew", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter17 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select * from vwCustomerOrderAndAlterationPrintInfo where ref_no=", paramlist["RefNoCustOrder"]), "")), InvConSTr);
					DataTable dataTable18 = new DataTable();
					sqlDataAdapter17.Fill(dataTable18);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset_CustomerOrderNew", dataTable18);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					SqlDataAdapter sqlDataAdapter18 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Select tbldefCustomerOrderCustomFields.CustomFieldID , LabelName , LabelGroup , Detail.Order_ID as Order_ID, isnull(Detail.FieldData,'') As FieldData  from tbldefCustomerOrderCustomFields left outer join ( select tblCustomFieldsDetail.FieldData , tblCustomFieldsDetail.Order_ID, CustomFieldID From tblCustomFieldsDetail Where Shop_ID = ", paramlist["ShopIDCustOrder"]), " AND tblCustomFieldsDetail.Order_ID = "), paramlist["RefNoCustOrder"]), ""), ") Detail on tbldefCustomerOrderCustomFields.CustomFieldID  = Detail.CustomFieldID"), " order by sortOrder")), InvConSTr);
					DataTable dataTable19 = new DataTable();
					sqlDataAdapter18.Fill(dataTable19);
					ReportDataSource reportDataSource6 = new ReportDataSource();
					reportDataSource6 = new ReportDataSource("DataSet2", dataTable19);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource6);
					SqlDataAdapter sqlDataAdapter19 = new SqlDataAdapter(" select * from tblDefCustomerOrderCustomFields", InvConSTr);
					DataTable dataTable20 = new DataTable();
					sqlDataAdapter19.Fill(dataTable20);
					ReportDataSource reportDataSource7 = new ReportDataSource();
					reportDataSource7 = new ReportDataSource("DataSet3", dataTable20);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource7);
				}
				else if (Operators.CompareString(InvoiceType, "PurchaseOrder3Inch", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter20 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPurchaseOrder ", paramlist["FlagPO"]), ",'"), paramlist["PoIdsPO"].ToString()), "',"), paramlist["ShopIdPO"]), ",'"), paramlist["UserTypePO"].ToString()), "'")), InvConSTr);
					DataTable dataTable21 = new DataTable();
					sqlDataAdapter20.Fill(dataTable21);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset_spPurchaseOrder", dataTable21);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "PurchaseOrder3InchWithoutRate", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter21 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPurchaseOrder ", paramlist["FlagPO"]), ",'"), paramlist["PoIdsPO"].ToString()), "',"), paramlist["ShopIdPO"]), ",'"), paramlist["UserTypePO"].ToString()), "'")), InvConSTr);
					DataTable dataTable22 = new DataTable();
					sqlDataAdapter21.Fill(dataTable22);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset_spPurchaseOrder", dataTable22);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if ((Operators.CompareString(InvoiceType, "SalesByTourArrival", TextCompare: false) == 0) | (Operators.CompareString(InvoiceType, "rptTourCompanyMonthly", TextCompare: false) == 0))
				{
					ReportDataSource1 = new ReportDataSource("DataSet1", datatabletoDisplay);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "CompanyCommissionRetailTourismReceipt", TextCompare: false) == 0)
				{
					ReportDataSource1 = new ReportDataSource("DataSet1", datatabletoDisplay);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "POSDayEndClosing", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter22 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_shopCahManagment ", paramlist["ShopID"]), ","), paramlist["ShopCashId"]), "")), InvConSTr);
					DataTable dataTable23 = new DataTable();
					sqlDataAdapter22.Fill(dataTable23);
					ReportDataSource1 = new ReportDataSource("DataSet1", dataTable23);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					DateTime dateTime3 = default(DateTime);
					DateTime dateTime4 = default(DateTime);
					if (dataTable23.Rows.Count > 0)
					{
						dateTime3 = Conversions.ToDate(dataTable23.Rows[0]["Start_time"]);
						dateTime4 = Conversions.ToDate(dataTable23.Rows[0]["End_time"]);
					}
					SqlDataAdapter sqlDataAdapter23 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spShopCashTenders ", paramlist["ShopID"]), ",'"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss")), "',"), paramlist["ShopCashId"]), "")), InvConSTr);
					DataTable dataTable24 = new DataTable();
					sqlDataAdapter23.Fill(dataTable24);
					ReportDataSource reportDataSource8 = new ReportDataSource();
					reportDataSource8 = new ReportDataSource("DataSet2", dataTable24);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource8);
					SqlDataAdapter sqlDataAdapter24 = new SqlDataAdapter("exec spPOSCashDetails " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopCashId"]))) + "," + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopID"]))) + ",'" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dateTime4.ToString("yyyy-MM-dd HH:mm:ss") + "'", InvConSTr);
					DataTable dataTable25 = new DataTable();
					sqlDataAdapter24.Fill(dataTable25);
					ReportDataSource reportDataSource9 = new ReportDataSource();
					reportDataSource9 = new ReportDataSource("DataSet3", dataTable25);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource9);
					SqlDataAdapter sqlDataAdapter25 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spShopReceiptTenders ", paramlist["ShopID"]), ",'"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable26 = new DataTable();
					sqlDataAdapter25.Fill(dataTable26);
					ReportDataSource reportDataSource10 = new ReportDataSource();
					reportDataSource10 = new ReportDataSource("DataSet4", dataTable26);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource10);
					SqlDataAdapter sqlDataAdapter26 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPOSTaxSummary ", paramlist["ShopID"]), ",'"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss")), "','"), paramlist["ShopCashId"]), "'")), InvConSTr);
					DataTable dataTable27 = new DataTable();
					sqlDataAdapter26.Fill(dataTable27);
					ReportDataSource reportDataSource11 = new ReportDataSource();
					reportDataSource11 = new ReportDataSource("DataSet5", dataTable27);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource11);
					SqlDataAdapter sqlDataAdapter27 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spExpenses ", paramlist["ShopID"]), ",'"), dateTime3.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime4.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable28 = new DataTable();
					sqlDataAdapter27.Fill(dataTable28);
					ReportDataSource reportDataSource12 = new ReportDataSource();
					reportDataSource11 = new ReportDataSource("DataSet6", dataTable28);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource11);
				}
				else if (Operators.CompareString(InvoiceType, "POSDayEndClosingMalaysia", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter28 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_shopCahManagment ", paramlist["ShopID"]), ","), paramlist["ShopCashId"]), "")), InvConSTr);
					DataTable dataTable29 = new DataTable();
					sqlDataAdapter28.Fill(dataTable29);
					ReportDataSource1 = new ReportDataSource("DataSet1", dataTable29);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					DateTime dateTime5 = default(DateTime);
					DateTime dateTime6 = default(DateTime);
					if (dataTable29.Rows.Count > 0)
					{
						dateTime5 = Conversions.ToDate(dataTable29.Rows[0]["Start_time"]);
						dateTime6 = Conversions.ToDate(dataTable29.Rows[0]["End_time"]);
					}
					SqlDataAdapter sqlDataAdapter29 = new SqlDataAdapter("exec spPOSCashDetails " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopCashId"]))) + "," + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(paramlist["ShopID"]))) + ",'" + dateTime5.ToString("yyyy-MM-dd HH:mm:ss") + "','" + dateTime6.ToString("yyyy-MM-dd HH:mm:ss") + "'", InvConSTr);
					DataTable dataTable30 = new DataTable();
					sqlDataAdapter29.Fill(dataTable30);
					ReportDataSource reportDataSource13 = new ReportDataSource();
					reportDataSource13 = new ReportDataSource("DataSet3", dataTable30);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource13);
					SqlDataAdapter sqlDataAdapter30 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spShopReceiptTenders ", paramlist["ShopID"]), ",'"), dateTime5.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime6.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable31 = new DataTable();
					sqlDataAdapter30.Fill(dataTable31);
					ReportDataSource reportDataSource14 = new ReportDataSource();
					reportDataSource14 = new ReportDataSource("DataSet4", dataTable31);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource14);
					SqlDataAdapter sqlDataAdapter31 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPOSVatSummary ", paramlist["ShopID"]), ",'"), dateTime5.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime6.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable32 = new DataTable();
					sqlDataAdapter31.Fill(dataTable32);
					ReportDataSource reportDataSource15 = new ReportDataSource();
					reportDataSource15 = new ReportDataSource("DataSet5", dataTable32);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource15);
					SqlDataAdapter sqlDataAdapter32 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spExpenses ", paramlist["ShopID"]), ",'"), dateTime5.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime6.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable33 = new DataTable();
					sqlDataAdapter32.Fill(dataTable33);
					ReportDataSource reportDataSource16 = new ReportDataSource();
					reportDataSource15 = new ReportDataSource("DataSet6", dataTable33);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource15);
					SqlDataAdapter sqlDataAdapter33 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spCreditCardSales ", paramlist["ShopID"]), ",'"), dateTime5.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime6.ToString("yyyy-MM-dd HH:mm:ss")), "','"), paramlist["ShopCashId"]), "'")), InvConSTr);
					DataTable dataTable34 = new DataTable();
					sqlDataAdapter33.Fill(dataTable34);
					ReportDataSource reportDataSource17 = new ReportDataSource();
					reportDataSource17 = new ReportDataSource("DataSet7", dataTable34);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource17);
					SqlDataAdapter sqlDataAdapter34 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spMemeberTypeDiscount ", paramlist["ShopID"]), ",'"), dateTime5.ToString("yyyy-MM-dd HH:mm:ss")), "','"), dateTime6.ToString("yyyy-MM-dd HH:mm:ss")), "'")), InvConSTr);
					DataTable dataTable35 = new DataTable();
					sqlDataAdapter34.Fill(dataTable35);
					ReportDataSource reportDataSource18 = new ReportDataSource();
					reportDataSource18 = new ReportDataSource("DataSet8", dataTable35);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource18);
				}
				else if (Operators.CompareString(InvoiceType, "Purchase3InchGRN", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter35 = new SqlDataAdapter(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec spPurchase_GRN ", paramlist["Flag"]), ","), paramlist["PoIds"]), ","), paramlist["ShopID"]), "")), InvConSTr);
					DataTable dataTable36 = new DataTable();
					sqlDataAdapter35.Fill(dataTable36);
					ReportDataSource1 = new ReportDataSource("DataSet1", dataTable36);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "STR3InchNew", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter36 = new SqlDataAdapter("select * from vwstrnew", InvConSTr);
					DataTable dataTable37 = new DataTable();
					sqlDataAdapter36.Fill(dataTable37);
					ReportDataSource1 = new ReportDataSource("DataSet1", dataTable37);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(InvoiceType, "RetailTourismReceipt", TextCompare: false) == 0)
				{
					string text8;
					if (RetailTransactionFor.Contains("Leader"))
					{
						text8 = "Select mas.id as TourId,'" + RetailTransactionFor + "' + CONVERT(VARCHAR(15), startdate, 103) + ' to ' + CONVERT(VARCHAR(15), enddate, 103) as TourCommentsInfo,case when  isnull(lea.license,'')<>'' then '('+lea.license+') ' + lea.name else lea.name end as [To],tourcode as TourCode,";
						text8 += "CONVERT(VARCHAR(15), mas.EnteredDate, 103) as TourEnteredDate,comp.code as CompanyCode,comp.name as CompanyName,LeaderCommission as CommisionPer,LeaderCommissionAmount as CommissionAmmount";
						text8 = text8 + " from tbltourmaster mas inner join tblDefTourCompanies comp on mas.companyid=comp.id Inner join tblDefTourLeaders lea on mas.leaderid=lea.id  where mas.id=" + Conversions.ToString(TourId) + " and mas.shopid=" + Conversions.ToString(tourShopid);
					}
					else if (RetailTransactionFor.Contains("Guide"))
					{
						text8 = "Select mas.id as TourId,'" + RetailTransactionFor + "' + CONVERT(VARCHAR(15), startdate, 103) + ' to ' + CONVERT(VARCHAR(15), enddate, 103) as TourCommentsInfo,case when  isnull(gui.license,'')<>'' then '('+gui.license+') ' + gui.name else gui.name end as [To],tourcode as TourCode,";
						text8 += "CONVERT(VARCHAR(15), mas.EnteredDate, 103) as TourEnteredDate,comp.code as CompanyCode,comp.name as CompanyName,GuideCommission as CommisionPer,GuideCommissionAmount as CommissionAmmount";
						text8 = text8 + " from tbltourmaster mas inner join tblDefTourCompanies comp on mas.companyid=comp.id Inner join tblDefTourGuides gui on mas.guideid=gui.id   where mas.id=" + Conversions.ToString(TourId) + " and mas.shopid=" + Conversions.ToString(tourShopid);
					}
					else if (RetailTransactionFor.Contains("Driver"))
					{
						text8 = "Select mas.id as TourId,'" + RetailTransactionFor + "' + CONVERT(VARCHAR(15), startdate, 101) + ' to ' + CONVERT(VARCHAR(15), enddate, 103) as TourCommentsInfo,case when  isnull(Dri.license,'')<>'' then '('+dri.license+') ' + dri.name else dri.name end as [To],tourcode as TourCode,";
						text8 += "CONVERT(VARCHAR(15), mas.EnteredDate, 103) as TourEnteredDate,comp.code as CompanyCode,comp.name as CompanyName,DriverCommission as CommisionPer,DriverCommissionAmount as CommissionAmmount";
						text8 = text8 + " from tbltourmaster mas inner join tblDefTourCompanies comp on mas.companyid=comp.id Inner join tblDefTourBusDrivers dri on mas.driverid=dri.id  where mas.id=" + Conversions.ToString(TourId) + " and mas.shopid=" + Conversions.ToString(tourShopid);
					}
					else if (RetailTransactionFor.Contains("Transport"))
					{
						text8 = "Select mas.id as TourId,'" + RetailTransactionFor + "' + CONVERT(VARCHAR(15), startdate, 101) + ' to ' + CONVERT(VARCHAR(15), enddate, 103) as TourCommentsInfo,case when isnull(vehiclenumber,'')<>'' and isnull(VehicleDriverName,'')<>'' then '('+vehiclenumber+') ' + VehicleDriverName ELSE CASE WHEN isnull(vehiclenumber,'')<>'' THEN vehiclenumber ELSE VehicleDriverName END END AS [To],tourcode as TourCode,";
						text8 += "CONVERT(VARCHAR(15), mas.EnteredDate, 103) as TourEnteredDate,comp.code as CompanyCode,comp.name as CompanyName,TransportCommission as CommisionPer,VehicleCommissionAmount as CommissionAmmount";
						text8 = text8 + " from tbltourmaster mas inner join tblDefTourCompanies comp on mas.companyid=comp.id where mas.id=" + Conversions.ToString(TourId) + " and mas.shopid=" + Conversions.ToString(tourShopid);
					}
					else
					{
						text8 = "Select mas.id as TourId,'" + RetailTransactionFor + "' + CONVERT(VARCHAR(15), startdate, 103) + ' to ' + CONVERT(VARCHAR(10), enddate, 103) as TourCommentsInfo,'('+comp.code+')' +comp.name  as [To],tourcode as TourCode,";
						text8 += "CONVERT(VARCHAR(15), mas.EnteredDate, 103) as TourEnteredDate,comp.code as CompanyCode,comp.name as CompanyName,DriverCommission as CommisionPer,DriverCommissionAmount as CommissionAmmount";
						text8 = text8 + " from tbltourmaster mas inner join tblDefTourCompanies comp on mas.companyid=comp.id  where mas.id=" + Conversions.ToString(TourId) + " and mas.shopid=" + Conversions.ToString(tourShopid);
					}
					SqlDataAdapter sqlDataAdapter37 = new SqlDataAdapter(text8, InvConSTr);
					DataTable dataTable38 = new DataTable();
					sqlDataAdapter37.Fill(dataTable38);
					ReportDataSource1 = new ReportDataSource("DataSet1", dataTable38);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
				}
				else if (Operators.CompareString(text, "Sales Invoices\\3inchDualInvoiceForMalaysia (With full Product Name).rdlc", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter38 = new SqlDataAdapter("exec spSalesTaxInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
					DataTable dataTable39 = new DataTable();
					sqlDataAdapter38.Fill(dataTable39);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable39);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					SqlDataAdapter sqlDataAdapter39 = new SqlDataAdapter("exec spTaxSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
					DataTable dataTable40 = new DataTable();
					sqlDataAdapter39.Fill(dataTable40);
					ReportDataSource reportDataSource19 = new ReportDataSource();
					reportDataSource19 = new ReportDataSource("newCandelaDataset_spTaxSummary", dataTable40);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource19);
					ReportViewer1.Update();
					ReportViewer1.RefreshReport();
				}
				else if (Operators.CompareString(text, "Sales Invoices\\3inchinvoicePriceandQtywithTenderSummary.rdlc", TextCompare: false) == 0)
				{
					SqlDataAdapter sqlDataAdapter40 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
					DataTable dataTable41 = new DataTable();
					sqlDataAdapter40.Fill(dataTable41);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable41);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					SqlDataAdapter sqlDataAdapter41 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
					DataTable dataTable42 = new DataTable();
					sqlDataAdapter41.Fill(dataTable42);
					ReportDataSource reportDataSource20 = new ReportDataSource();
					reportDataSource20 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable42);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource20);
					ReportViewer1.Update();
					ReportViewer1.RefreshReport();
				}
				else if ((Operators.CompareString(text, "Sales Invoices\\rptinvoice3inchwithdiscount.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptinvoice3inchwithdiscountandCustomerLedger.rdlc", TextCompare: false) == 0))
				{
					SqlDataAdapter sqlDataAdapter42 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + ", " + Conversions.ToString(InvoiceId) + ", " + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", SQLHelper.CON_STR);
					sqlDataAdapter42.Fill(dataTable);
					ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable);
					ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
					SqlDataAdapter sqlDataAdapter43 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
					DataTable dataTable43 = new DataTable();
					sqlDataAdapter43.Fill(dataTable43);
					ReportDataSource reportDataSource21 = new ReportDataSource();
					reportDataSource21 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable43);
					ReportViewer1.LocalReport.DataSources.Add(reportDataSource21);
					ReportViewer1.Update();
					ReportViewer1.RefreshReport();
				}
				else
				{
					switch (text)
					{
					case "Sales Invoices\\3inchinvoicePriceandQtywithTenderSummary (With full Product Name).rdlc":
					{
						SqlDataAdapter sqlDataAdapter70 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
						DataTable dataTable68 = new DataTable();
						sqlDataAdapter70.Fill(dataTable68);
						ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable68);
						ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
						SqlDataAdapter sqlDataAdapter71 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
						DataTable dataTable69 = new DataTable();
						sqlDataAdapter71.Fill(dataTable69);
						ReportDataSource reportDataSource33 = new ReportDataSource();
						reportDataSource33 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable69);
						ReportViewer1.LocalReport.DataSources.Add(reportDataSource33);
						ReportViewer1.Update();
						ReportViewer1.RefreshReport();
						break;
					}
					case "rptSalesStickers.rdlc":
					{
						SqlDataAdapter sqlDataAdapter69 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
						DataTable dataTable67 = new DataTable();
						sqlDataAdapter69.Fill(dataTable67);
						ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable67);
						ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
						ReportViewer1.Update();
						ReportViewer1.RefreshReport();
						break;
					}
					case "Sales Invoices\\rptinvoice3inchPriceandQtyArabic.rdlc":
					{
						SqlDataAdapter sqlDataAdapter76 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
						DataTable dataTable74 = new DataTable();
						sqlDataAdapter76.Fill(dataTable74);
						ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable74);
						ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
						SqlDataAdapter sqlDataAdapter77 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
						DataTable dataTable75 = new DataTable();
						sqlDataAdapter77.Fill(dataTable75);
						ReportDataSource reportDataSource36 = new ReportDataSource();
						reportDataSource36 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable75);
						ReportViewer1.LocalReport.DataSources.Add(reportDataSource36);
						ReportViewer1.Update();
						ReportViewer1.RefreshReport();
						break;
					}
					case "Sales Invoices\\rptinvoice3inchPriceandQtyArabic (With full Product Name).rdlc":
					{
						SqlDataAdapter sqlDataAdapter74 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
						DataTable dataTable72 = new DataTable();
						sqlDataAdapter74.Fill(dataTable72);
						ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable72);
						ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
						SqlDataAdapter sqlDataAdapter75 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
						DataTable dataTable73 = new DataTable();
						sqlDataAdapter75.Fill(dataTable73);
						ReportDataSource reportDataSource35 = new ReportDataSource();
						reportDataSource35 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable73);
						ReportViewer1.LocalReport.DataSources.Add(reportDataSource35);
						ReportViewer1.Update();
						ReportViewer1.RefreshReport();
						break;
					}
					case "Sales Invoices\\rptInvoice5InchWithDiscPercnt.rdlc":
					{
						SqlDataAdapter sqlDataAdapter72 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
						DataTable dataTable70 = new DataTable();
						sqlDataAdapter72.Fill(dataTable70);
						ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable70);
						ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
						SqlDataAdapter sqlDataAdapter73 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
						DataTable dataTable71 = new DataTable();
						sqlDataAdapter73.Fill(dataTable71);
						ReportDataSource reportDataSource34 = new ReportDataSource();
						reportDataSource34 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable71);
						ReportViewer1.LocalReport.DataSources.Add(reportDataSource34);
						ReportViewer1.Update();
						ReportViewer1.RefreshReport();
						break;
					}
					default:
						if ((Operators.CompareString(text, "Sales Invoices\\rptInvoiceA4.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptA4GiftInvoice.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptInvoiceA4WithCustomerLedgerTendersAndTagPrice.rdlc", TextCompare: false) == 0))
						{
							SqlDataAdapter sqlDataAdapter44 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable44 = new DataTable();
							sqlDataAdapter44.Fill(dataTable44);
							ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable44);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							SqlDataAdapter sqlDataAdapter45 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable45 = new DataTable();
							sqlDataAdapter45.Fill(dataTable45);
							ReportDataSource reportDataSource22 = new ReportDataSource();
							reportDataSource22 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable45);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource22);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						switch (text)
						{
						case "Sales Invoices\\rptInvoice3InchWithPriceQty(Product Based).rdlc":
						{
							SqlDataAdapter sqlDataAdapter66 = new SqlDataAdapter("exec spProductBasedReceipts " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable64 = new DataTable();
							sqlDataAdapter66.Fill(dataTable64);
							ReportDataSource reportDataSource31 = new ReportDataSource();
							reportDataSource31 = new ReportDataSource("newCandelaDataset_spProductBasedReceipts", dataTable64);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource31);
							break;
						}
						case "Sales Invoices\\rptInvoice3InchWithPriceQty(Product Based) (With full Product Name).rdlc":
						{
							SqlDataAdapter sqlDataAdapter65 = new SqlDataAdapter("exec spProductBasedReceipts " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable63 = new DataTable();
							sqlDataAdapter65.Fill(dataTable63);
							ReportDataSource reportDataSource30 = new ReportDataSource();
							reportDataSource30 = new ReportDataSource("newCandelaDataset_spProductBasedReceipts", dataTable63);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource30);
							break;
						}
						case "Sales Invoices\\rptInvoice3InchWithPromoPointsLC.rdlc":
						{
							SqlDataAdapter sqlDataAdapter59 = new SqlDataAdapter("exec spLoyaltyClubReceipts " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable57 = new DataTable();
							sqlDataAdapter59.Fill(dataTable57);
							ReportDataSource reportDataSource26 = new ReportDataSource();
							reportDataSource26 = new ReportDataSource("newCandelaDataset_spLoyaltyClubReceipts", dataTable57);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource26);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "Sales Invoices\\rptInvoiceA4-WholeInvoice.rdlc":
						{
							SqlDataAdapter sqlDataAdapter67 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable65 = new DataTable();
							sqlDataAdapter67.Fill(dataTable65);
							ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable65);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							SqlDataAdapter sqlDataAdapter68 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable66 = new DataTable();
							sqlDataAdapter68.Fill(dataTable66);
							ReportDataSource reportDataSource32 = new ReportDataSource();
							reportDataSource32 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable66);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource32);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "Sales Invoices\\rptInvoice3InchWithTagPriceQtyAndDiscount.rdlc":
						{
							SqlDataAdapter sqlDataAdapter61 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable59 = new DataTable();
							sqlDataAdapter61.Fill(dataTable59);
							ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable59);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							SqlDataAdapter sqlDataAdapter62 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable60 = new DataTable();
							sqlDataAdapter62.Fill(dataTable60);
							ReportDataSource reportDataSource28 = new ReportDataSource();
							reportDataSource28 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable60);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource28);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "Sales Invoices\\rptInvoice3InchWithPromoPointsLC (With full Product Name).rdlc":
						{
							SqlDataAdapter sqlDataAdapter60 = new SqlDataAdapter("exec spLoyaltyClubReceipts " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable58 = new DataTable();
							sqlDataAdapter60.Fill(dataTable58);
							ReportDataSource reportDataSource27 = new ReportDataSource();
							reportDataSource27 = new ReportDataSource("newCandelaDataset_spLoyaltyClubReceipts", dataTable58);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource27);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "CurrentInventoryReport.rdlc":
						{
							DataTable dataSourceValue5 = (DataTable)paramlist["DataTable"];
							ReportDataSource1 = new ReportDataSource("vwStockReport", dataSourceValue5);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "rptShopSaleReport.rdlc":
						{
							DataTable dataSourceValue2 = (DataTable)paramlist["DataTable"];
							ReportDataSource1 = new ReportDataSource("vwSaleWiseReport", dataSourceValue2);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "rptProductWiseSaleSummaryReport.rdlc":
						{
							DataTable dataSourceValue3 = (DataTable)paramlist["DataTable"];
							ReportDataSource1 = new ReportDataSource("vwSaleWiseReport", dataSourceValue3);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "rptShopSaleReportSummary.rdlc":
						{
							DataTable dataSourceValue4 = (DataTable)paramlist["DataTable"];
							ReportDataSource1 = new ReportDataSource("vwSaleWiseReport", dataSourceValue4);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						case "Sales Invoices\\rptInvoice5InchWithDiscPercnt&Tagprice.rdlc":
						{
							SqlDataAdapter sqlDataAdapter63 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							DataTable dataTable61 = new DataTable();
							sqlDataAdapter63.Fill(dataTable61);
							ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable61);
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							SqlDataAdapter sqlDataAdapter64 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
							DataTable dataTable62 = new DataTable();
							sqlDataAdapter64.Fill(dataTable62);
							ReportDataSource reportDataSource29 = new ReportDataSource();
							reportDataSource29 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable62);
							ReportViewer1.LocalReport.DataSources.Add(reportDataSource29);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						default:
						{
							if ((ModUtlVariables.gblnRestaurant_Sales && ((Operators.CompareString(text, "Sales Invoices\\rptKitchenBill.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptKitchenSummary.rdlc", TextCompare: false) == 0))) ? true : false)
							{
								SqlDataAdapter sqlDataAdapter46 = new SqlDataAdapter("exec sp_PrdItemKitchenWise " + Conversions.ToString(TableID) + "," + Conversions.ToString(KitchenID) + "," + Conversions.ToString(InvoiceId) + "", InvConSTr);
								DataTable dataTable46 = new DataTable();
								sqlDataAdapter46.Fill(dataTable46);
								ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable46);
								ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
								ReportViewer1.Update();
								ReportViewer1.RefreshReport();
								break;
							}
							if ((ModUtlVariables.gblnRestaurant_Sales && ((Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill5Inch.rdlc", TextCompare: false) == 0))) ? true : false)
							{
								if (Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill.rdlc", TextCompare: false) == 0)
								{
									try
									{
										SqlDataAdapter sqlDataAdapter47 = new SqlDataAdapter("exec spSalesInvoiceRestaurant " + Conversions.ToString(TableID) + "," + Conversions.ToString(ShopId) + " ," + Conversions.ToString(InvoiceId) + "", SQLHelper.CON_STR);
										DataTable dataTable47 = new DataTable();
										sqlDataAdapter47.Fill(dataTable47);
										ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceRestaurant", dataTable47);
										ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
										ReportViewer1.Update();
										ReportViewer1.RefreshReport();
									}
									catch (Exception ex9)
									{
										ProjectData.SetProjectError(ex9);
										Exception ex10 = ex9;
										throw ex10;
									}
								}
								else
								{
									ReportDataSource1.Name = "CandelaKELDataSet_spSalesInvoiceRestaurant";
									ReportDataSource1.Value = spsaleinvoicerestaurantbindingsource;
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									ReportViewer1.LocalReport.EnableExternalImages = true;
									SpSalesInvoiceRestaurantTableAdapter.Connection.ConnectionString = InvConSTr;
									SpSalesInvoiceRestaurantTableAdapter.Fill(CandelaKELDataSet.spSalesInvoiceRestaurant, Conversions.ToString(TableID), Conversions.ToString(ShopId));
								}
								break;
							}
							if ((global::Utility.Utility.blnIsLoyaltyClubOn && Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) != 0) ? true : false)
							{
								if ((Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice5InchWithDisc_LC.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyLC (With full Product Name).rdlc", TextCompare: false) == 0))
								{
									SqlDataAdapter sqlDataAdapter48 = new SqlDataAdapter("exec spSalesInvoiceNewLC " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
									DataTable dataTable48 = new DataTable();
									sqlDataAdapter48.Fill(dataTable48);
									ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable48);
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									SqlDataAdapter sqlDataAdapter49 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
									DataTable dataTable49 = new DataTable();
									sqlDataAdapter49.Fill(dataTable49);
									ReportDataSource reportDataSource23 = new ReportDataSource();
									reportDataSource23 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable49);
									ReportViewer1.LocalReport.DataSources.Add(reportDataSource23);
									ReportViewer1.Update();
									ReportViewer1.RefreshReport();
								}
								else if (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC.rdlc", TextCompare: false) == 0)
								{
									SqlDataAdapter sqlDataAdapter50 = new SqlDataAdapter("exec spSalesInvoiceNewLC " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
									DataTable dataTable50 = new DataTable();
									sqlDataAdapter50.Fill(dataTable50);
									ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable50);
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									SqlDataAdapter sqlDataAdapter51 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
									DataTable dataTable51 = new DataTable();
									sqlDataAdapter51.Fill(dataTable51);
									ReportDataSource reportDataSource24 = new ReportDataSource();
									reportDataSource24 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable51);
									ReportViewer1.LocalReport.DataSources.Add(reportDataSource24);
									ReportViewer1.Update();
									ReportViewer1.RefreshReport();
								}
								else if (Operators.CompareString(text, "Loyalty Club Reports\\rptInvoice3InchWithPriceQtyTenderLC (With full Product Name).rdlc", TextCompare: false) == 0)
								{
									SqlDataAdapter sqlDataAdapter52 = new SqlDataAdapter("exec spSalesInvoiceNewLC " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
									DataTable dataTable52 = new DataTable();
									sqlDataAdapter52.Fill(dataTable52);
									ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable52);
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									SqlDataAdapter sqlDataAdapter53 = new SqlDataAdapter("exec SPSaleTenderSummary " + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
									DataTable dataTable53 = new DataTable();
									sqlDataAdapter53.Fill(dataTable53);
									ReportDataSource reportDataSource25 = new ReportDataSource();
									reportDataSource25 = new ReportDataSource("newCandelaDataset_SPSaleTenderSummary", dataTable53);
									ReportViewer1.LocalReport.DataSources.Add(reportDataSource25);
									ReportViewer1.Update();
									ReportViewer1.RefreshReport();
								}
								else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Use_Old_Dataset_For_Invoice_Printing").ToUpper(), "TRUE", TextCompare: false) == 0))
								{
									spSalesInvoiceNewTableAdapter.Connection.ConnectionString = InvConSTr;
									spSalesInvoiceNewTableAdapter.Fill(CandelaKELDataSet.spSalesInvoiceNew, FlagId, Conversions.ToString(InvoiceId), Conversions.ToString(ShopId), Mode);
								}
								else if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0) & ModUtlGlobalFunctions.HomeDeliveryModule() & IsHomeDeliveryReceipt())
								{
									SqlDataAdapter sqlDataAdapter54 = new SqlDataAdapter("exec spHomeDeliveryDetail " + Conversions.ToString(FlagId) + ", " + Conversions.ToString(InvoiceId) + ", " + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
									sqlDataAdapter54.Fill(dataTable);
									ReportDataSource1 = new ReportDataSource("newCandelaDataset_spHomeDeliveryDetail", dataTable);
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									ReportViewer1.Update();
									ReportViewer1.RefreshReport();
								}
								else
								{
									SqlDataAdapter sqlDataAdapter55 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + ", " + Conversions.ToString(InvoiceId) + ", " + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", SQLHelper.CON_STR);
									sqlDataAdapter55.Fill(dataTable);
									ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable);
									ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
									ReportViewer1.Update();
									ReportViewer1.RefreshReport();
								}
								break;
							}
							if (Operators.CompareString(InvoiceType, "NPBill", TextCompare: false) == 0)
							{
								SqlDataAdapter sqlDataAdapter56 = new SqlDataAdapter("exec spBillInvoiceNew " + Conversions.ToString(FlagId) + "," + Conversions.ToString(InvoiceId) + "," + Conversions.ToString(ShopId) + "", InvConSTr);
								DataTable dataTable54 = new DataTable();
								sqlDataAdapter56.Fill(dataTable54);
								ReportDataSource1 = new ReportDataSource("newCandelaDataset", dataTable54);
								ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
								ReportViewer1.Update();
								ReportViewer1.RefreshReport();
								break;
							}
							if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Use_Old_Dataset_For_Invoice_Printing").ToUpper(), "TRUE", TextCompare: false) == 0) & !GiftInvoice)
							{
								spSalesInvoiceNewTableAdapter.Connection.ConnectionString = InvConSTr;
								spSalesInvoiceNewTableAdapter.Fill(CandelaKELDataSet.spSalesInvoiceNew, FlagId, Conversions.ToString(InvoiceId), Conversions.ToString(ShopId), Mode);
								break;
							}
							if ((Operators.CompareString(ModUtlVariables.InvoiceName, "SR-01 Custom Receipt", TextCompare: false) == 0) & ModUtlGlobalFunctions.HomeDeliveryModule() & IsHomeDeliveryReceipt())
							{
								SqlDataAdapter sqlDataAdapter57 = new SqlDataAdapter("exec spHomeDeliveryDetail " + Conversions.ToString(FlagId) + ", " + Conversions.ToString(InvoiceId) + ", " + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
								sqlDataAdapter57.Fill(dataTable);
								ReportDataSource1 = new ReportDataSource("newCandelaDataset_spHomeDeliveryDetail", dataTable);
								ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
								ReportViewer1.Update();
								ReportViewer1.RefreshReport();
								break;
							}
							SqlDataAdapter sqlDataAdapter58 = new SqlDataAdapter("exec spSalesInvoiceNew " + Conversions.ToString(FlagId) + ", " + Conversions.ToString(InvoiceId) + ", " + Conversions.ToString(ShopId) + "," + Conversions.ToString(Mode) + "", InvConSTr);
							sqlDataAdapter58.Fill(dataTable);
							if (ModUtlVariables.gblnRestaurant_Sales)
							{
								DataTable dataTable55 = dataTable.Copy();
								DataTable dataTable56 = dataTable.Clone();
								DataRow[] array4 = default(DataRow[]);
								foreach (DataRow row in dataTable55.Rows)
								{
									if (dataTable56.Rows.Count > 0)
									{
										array4 = dataTable56.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Code =  '", row["Product_Code"]), "'")));
									}
									else
									{
										double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable55.Compute("SUM(qty)", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Code =  '", row["Product_Code"]), "'")))));
										double num3 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable55.Compute("SUM(product_discount_amount)", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Code =  '", row["Product_Code"]), "'")))));
										DataRow dataRow3 = dataTable56.NewRow();
										dataRow3 = row;
										dataRow3["qty"] = num2;
										dataRow3["product_discount_amount"] = num3;
										dataTable56.ImportRow(dataRow3);
									}
									if (array4 != null && array4.Length == 0)
									{
										double num4 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable55.Compute("SUM(qty)", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Code =  '", row["Product_Code"]), "'")))));
										double num5 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable55.Compute("SUM(product_discount_amount)", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Code =  '", row["Product_Code"]), "'")))));
										DataRow dataRow4 = dataTable56.NewRow();
										dataRow4 = row;
										dataRow4["qty"] = num4;
										dataRow4["product_discount_amount"] = num5;
										dataTable56.ImportRow(dataRow4);
									}
								}
								DataView defaultView = dataTable56.DefaultView;
								defaultView.RowFilter = "NOT(qty = 0)";
								dataTable56 = defaultView.ToTable();
								if (dataTable56.Rows.Count > 0)
								{
									ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable56);
								}
								else
								{
									ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable);
								}
							}
							else
							{
								ReportDataSource1 = new ReportDataSource("newCandelaDataset_spSalesInvoiceNew", dataTable);
							}
							ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1);
							ReportViewer1.Update();
							ReportViewer1.RefreshReport();
							break;
						}
						}
						break;
					}
				}
			}
			if ((dataTable.Rows.Count > 0 && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowLogoOnInvoice"), "True", TextCompare: false) == 0) ? true : false)
			{
				string text9 = "";
				text9 = ((!ModUtlVariables.IsSecondryPrinter) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\logo.jpg") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\SecondryLogo\\logo.jpg"));
				if (!File.Exists(text9))
				{
					dataTable.Columns["ShowInvoiceLogo"].ReadOnly = false;
					foreach (DataRow row2 in dataTable.Rows)
					{
						row2["ShowInvoiceLogo"] = "False";
					}
				}
			}
			if (IsSendReceiptasEmail)
			{
				IsErrorOccoured = false;
				ExportToPDF();
				txtEmailTo.Text = CustomerEmailAddress;
				txtSubject.Text = "Sale Receipt";
				txtMessageBody.Text = "Sale Receipt as on " + Conversions.ToString(DateTime.Now);
				if ((!isUserCheckedPreviewCheck && !Print) ? true : false)
				{
					SendEmail();
					Close();
					return;
				}
			}
			if (!Print)
			{
				Visible = true;
				WindowState = FormWindowState.Maximized;
			}
			ReportViewer1.Update();
			ReportViewer1.RefreshReport();
			InvoiceType = "";
			if (Print)
			{
				SQLReportUtils sQLReportUtils = new SQLReportUtils();
				if ((((ModUtlVariables.gblnRestaurant_Sales && Operators.CompareString(text, "Sales Invoices\\rptKitchenBill.rdlc", TextCompare: false) == 0) ? 1 : 0) | ((ModUtlVariables.gblnRestaurant_Sales && ((Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill5Inch.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill.rdlc", TextCompare: false) == 0))) ? 1 : 0)) != 0)
				{
					sQLReportUtils.Print(ReportViewer1.LocalReport, SQLReportUtils.Orientation.Portrait, Copies, PrinterName);
				}
				else
				{
					sQLReportUtils.Print(ReportViewer1.LocalReport, SQLReportUtils.Orientation.Portrait, Copies);
				}
				Print = false;
				if (IsSendReceiptasEmail & !IsErrorOccoured)
				{
					SendEmail();
				}
				Close();
			}
			else if (IsSendReceiptasEmail & !IsErrorOccoured)
			{
				SendEmail();
			}
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			Interaction.MsgBox(ex12.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PrintToolStripButton_Click(object sender, EventArgs e)
	{
		try
		{
			SQLReportUtils sQLReportUtils = new SQLReportUtils();
			sQLReportUtils.Print(ReportViewer1.LocalReport, SQLReportUtils.Orientation.Portrait, Copies);
			Print = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lblEmail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			ExportToPDF();
			Application.DoEvents();
			GroupBox1.Visible = true;
			GroupBox2.Visible = false;
			whatsapp1.Visible = false;
			Application.DoEvents();
			txtEmailTo.Focus();
			Application.DoEvents();
			txtSubject.Text = Text;
			Application.DoEvents();
			txtMessageBody.Text = Text + " as on " + Conversions.ToString(DateTime.Now);
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				btnLoadEmailAddresses.Visible = true;
			}
			else
			{
				btnLoadEmailAddresses.Visible = false;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtEmailTo.Text = string.Empty;
			txtSubject.Text = string.Empty;
			txtMessageBody.Text = null;
			StrEMails = string.Empty;
			GroupBox1.Visible = false;
			GroupBox2.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	public void BuildEmail()
	{
		try
		{
			StrEMails = txtEmailTo.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (StrEMails.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailAddValidation"));
				txtEmailTo.Focus();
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
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3") || Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MailServerPassword"), string.Empty, TextCompare: false) != 0)
			{
				return true;
			}
			ModUtlGlobalFunctions.ShowErrorMessage("Problem found in SMTP Server configuration, Please Configure Email Settings in System Configuration");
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

	public void SendEmail()
	{
		try
		{
			Application.DoEvents();
			BuildEmail();
			Application.DoEvents();
			if (!IsValidate())
			{
				Application.DoEvents();
				return;
			}
			Application.DoEvents();
			DialogResult dialogResult = DialogResult.Yes;
			if (!IsSendReceiptasEmail)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssuranceSendEmail"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				global::Utility.Utility.SendMail(StrEMails, "", StrEMails, txtSubject.Text, txtMessageBody.Text, Conversions.ToString(Interaction.IIf(strFilename.Trim().Length > 0, strFilename.Trim(), "")), IS_HTMLFormat: false);
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				Application.DoEvents();
				if (!IsSendReceiptasEmail)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmailSentSucc"));
				}
				ReSetControls();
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			if (!IsSendReceiptasEmail)
			{
				whatsapp1.Visible = false;
			}
		}
	}

	private void btnSendMail_Click(object sender, EventArgs e)
	{
		SendEmail();
	}

	public void ExportToPDF()
	{
		object obj = global::Utility.Utility.GetSystemConfigurationValue("ReportExportPathforEmail");
		try
		{
			if (Text.Contains("/"))
			{
				Text = Text.Replace("/", "&");
			}
			if (Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
			{
				strFilename = "c:\\" + Text + ".pdf";
				if (IsSendReceiptasEmail)
				{
					obj = "c:\\";
				}
			}
			else if (IsSendReceiptasEmail)
			{
				if (Directory.Exists(Conversions.ToString(obj)))
				{
					strFilename = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.AddObject(Operators.AddObject("", obj), ""), Text), ".pdf"));
				}
				else
				{
					try
					{
						Directory.CreateDirectory(Conversions.ToString(obj));
						strFilename = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.AddObject(Operators.AddObject("", obj), ""), Text), ".pdf"));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						IsErrorOccoured = true;
						ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Path '", obj), "' doesn't exist. Please enter correct 'Report Export Path' at 'System Configuration > General' tab")));
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
			else
			{
				strFilename = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.AddObject(Operators.AddObject("", obj), ""), Text), ".pdf"));
			}
			if (IsSendReceiptasEmail)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Conversions.ToString(obj));
				if ((FileSystem.GetAttr(Conversions.ToString(obj)) & FileAttribute.ReadOnly) == FileAttribute.ReadOnly)
				{
					IsErrorOccoured = true;
					ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Path '", obj), "' is read-only, System can't write data, please check it")));
					return;
				}
			}
			LocalReport localReport = ReportViewer1.LocalReport;
			string mimeType = null;
			string encoding = null;
			string fileNameExtension = null;
			string[] streams = null;
			Warning[] warnings = null;
			byte[] array = localReport.Render("PDF", "", out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
			FileStream fileStream = new FileStream(strFilename, FileMode.Create);
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (IsSendReceiptasEmail)
			{
				if (ex4.ToString().Contains("System.UnauthorizedAccessException"))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Path '", obj), "' is read-only, System can't write data, please check it")));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.ToString());
				}
				IsErrorOccoured = true;
			}
			else
			{
				MessageBox.Show(ex4.ToString());
			}
			ProjectData.ClearProjectError();
		}
	}

	public void WhatsappDownloadRecipt(string fileName)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
		saveFileDialog.FilterIndex = 0;
		saveFileDialog.RestoreDirectory = true;
		saveFileDialog.FileName = fileName;
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string path = Path.ChangeExtension(saveFileDialog.FileName, ".pdf");
		try
		{
			string mimeType = string.Empty;
			string encoding = string.Empty;
			string fileNameExtension = string.Empty;
			string[] streams = null;
			Warning[] warnings = null;
			string deviceInfo = "<DeviceInfo><OutputFormat>PDF</OutputFormat></DeviceInfo>";
			byte[] array = ReportViewer1.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
			if ((array != null && array.Length > 0) ? true : false)
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Create))
				{
					fileStream.Write(array, 0, array.Length);
				}
				MessageBox.Show("PDF file saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show("Failed to generate the PDF file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occurred while saving the PDF file: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private bool IsHomeDeliveryReceipt()
	{
		try
		{
			string commandText = " Select OrderID from tblHomeDeliveryMaster where SaleID = " + Conversions.ToString(InvoiceId) + " AND ShopID = " + Conversions.ToString(ShopId) + " ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string getFBRInvoiceNo(int saleID, int SHopID)
	{
		string result = default(string);
		try
		{
			string commandText = " Select isnull(FBRInvoiceNO,'') as fbrNumber from tblsales where Sale_ID = " + Conversions.ToString(InvoiceId) + " AND Shop_ID = " + Conversions.ToString(SHopID) + " ";
			result = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string getFBRInvoiceNo(int saleID, int SHopID, string orderBy)
	{
		string result = default(string);
		try
		{
			result = Conversions.ToString(SQLHelper.ExecuteScaler(commandText: (Operators.CompareString(orderBy, "Asc", TextCompare: false) != 0) ? (" Select top 1 isnull(FBRInvoiceNO,'') as fbrNumber from tblFBRsales where Sale_ID = " + Conversions.ToString(InvoiceId) + " AND Shop_ID = " + Conversions.ToString(SHopID) + " AND isnull(vat,0) <> 0  ") : (" Select top 1 isnull(FBRInvoiceNO,'') as fbrNumber from tblFBRsales where Sale_ID = " + Conversions.ToString(InvoiceId) + " AND Shop_ID = " + Conversions.ToString(SHopID) + " AND isnull(vat,0) = 0  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public object getTaxDetail(int saleID, int SHopID)
	{
		checked
		{
			object result = default(object);
			try
			{
				int num = 0;
				string commandText = " Select top(1) isnull(pro_vat,0) as Vat from tblsaleslineitems where Sale_ID = " + Conversions.ToString(InvoiceId) + " AND Shop_ID = " + Conversions.ToString(SHopID) + " AND isnull(pro_vat,0) = 0 ";
				using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					num = (sqlDataReader.HasRows ? (num + 1) : 0);
				}
				commandText = " Select top(1) isnull(pro_vat,0) as Vat from tblsaleslineitems where Sale_ID = " + Conversions.ToString(InvoiceId) + " AND Shop_ID = " + Conversions.ToString(SHopID) + " AND isnull(pro_vat,0) <> 0 ";
				using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					if (sqlDataReader2.HasRows)
					{
						num++;
					}
				}
				result = num;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void BackgroundWorkerSendEmail_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			SendEmail();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public string getQRCodeStringForSR22(int saleID, int SHopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DataTable dataTable = new DataTable();
			string cmdText = "DECLARE @PrintShopName nvarchar(5),        @CompanyName nvarchar(250),        @STN nvarchar(250) IF EXISTS (SELECT    *  FROM tblrcmsConfiguration  WHERE config_name = 'Print_Shop_Name_On_Invoice')BEGIN  SELECT    @PrintShopName = config_value  FROM tblrcmsConfiguration  WHERE config_name = 'Print_Shop_Name_On_Invoice'END ELSE BEGIN  SET @PrintShopName = 'False' END IF @PrintShopName = 'True' BEGIN  SET @CompanyName = (SELECT    shop_name  FROM tblDefShops  WHERE shop_id = " + Conversions.ToString(SHopID) + ")END ELSE BEGIN  SET @CompanyName = (SELECT    config_value  FROM tblRCMSConfiguration  WHERE (config_name = 'Invoice_Company_Name'))END SET @STN = (SELECT  STN_no FROM tblDefShops WHERE shop_id = " + Conversions.ToString(SHopID) + ")SELECT  @CompanyName SellerName, @STN STN ,sale_date as SaleDate,CONVERT(numeric(18, 2), vat) vat,CONVERT(numeric(18, 2), NT_amount) TotalWithVAT FROM tblSales WHERE sale_id = " + Conversions.ToString(saleID) + " AND shop_id = " + Conversions.ToString(SHopID);
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Transaction = sqlTransaction;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			sqlTransaction.Commit();
			string seller = Conversions.ToString(dataTable.Rows[0]["SellerName"]);
			string taxNo = Conversions.ToString(dataTable.Rows[0]["STN"]);
			string dateTime = Strings.Format(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["SaleDate"])), "yyyy-MM-dd HH:mm:ss");
			double total = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["TotalWithVAT"]));
			double tax = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["vat"]));
			TLVCls tLVCls = new TLVCls(seller, taxNo, dateTime, total, tax);
			return tLVCls.ToBase64().ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void whatsapp1_Click(object sender, EventArgs e)
	{
		whatsappInput.Text = "Enter Your Phone Number";
		whatsappInput.ForeColor = Color.Gray;
		string phoneNumber = ModUtlVariables.phoneNumber;
		string whatsappmessage = ModUtlVariables.whatsappmessage;
		string[] array = new string[13]
		{
			"+92", "03", "+93", "+60", "+65", "92", "+91", "+994", "+971", "+966",
			"+974", "+965", "+1"
		};
		if (string.IsNullOrEmpty(phoneNumber))
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			GroupBox1.Visible = false;
			GroupBox2.Visible = true;
			GroupBox2.BringToFront();
			ModUtlGlobalFunctions.EndProgressBar(this);
			whatsappInput.Focus();
		}
		if (string.IsNullOrEmpty(phoneNumber))
		{
			return;
		}
		bool flag = false;
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (phoneNumber.StartsWith(value))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			MessageBox.Show("Please enter a valid phone number with a valid country code.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			GroupBox1.Visible = false;
			GroupBox2.Visible = true;
			GroupBox2.BringToFront();
			ModUtlGlobalFunctions.EndProgressBar(this);
			whatsappInput.Focus();
		}
		else
		{
			string text = "https://wa.me/" + phoneNumber + "?text=" + Uri.EscapeDataString(whatsappmessage);
			string fileName = ModUtlVariables.WhatsappreceiptFileName + ".jpg";
			WhatsappDownloadRecipt(fileName);
			if (!string.IsNullOrEmpty(text))
			{
				Process.Start(text);
				ReSetControls();
			}
		}
	}

	private void whatsappcancel_Click(object sender, EventArgs e)
	{
		whatsappInput.Text = "Enter Your Phone Number";
		whatsappInput.ForeColor = Color.Gray;
		ReSetControls();
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		whatsappInput.Text = "Enter Your Phone Number";
		whatsappInput.ForeColor = Color.Gray;
		cbocountrycode.Items.Add(new CountryCode("PAKISTAN", "+92"));
		cbocountrycode.Items.Add(new CountryCode("AFGHANISTAN", "+93"));
		cbocountrycode.Items.Add(new CountryCode("UAE", "+971"));
		cbocountrycode.Items.Add(new CountryCode("SAUDI ARABIA", "+966"));
		cbocountrycode.Items.Add(new CountryCode("UNITED STATES", "+1"));
		cbocountrycode.Items.Add(new CountryCode("MALAYSIA", "+60"));
		cbocountrycode.Items.Add(new CountryCode("SINGAPORE", "+65"));
		cbocountrycode.SelectedIndex = 0;
	}

	private void cbocountrycode_SelectedIndexChanged(object sender, EventArgs e)
	{
		CountryCode countryCode = (CountryCode)cbocountrycode.SelectedItem;
		string code = countryCode.Code;
	}

	private void WhatsappInput_GotFocus(object sender, EventArgs e)
	{
		if (Operators.CompareString(whatsappInput.Text, "Enter Your Phone Number", TextCompare: false) == 0)
		{
			whatsappInput.Text = "";
			whatsappInput.ForeColor = Color.Black;
		}
	}

	private void WhatsappInput_LostFocus(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(whatsappInput.Text))
		{
			whatsappInput.Text = "Enter Your Phone Number";
			whatsappInput.ForeColor = Color.Gray;
		}
	}

	private void sendwhatsapp_Click(object sender, EventArgs e)
	{
		SendWhatsAppMessage();
	}

	private void whatsappInput_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsDigit(e.KeyChar) && e.KeyChar != '\r' && !char.IsControl(e.KeyChar)) ? true : false)
		{
			MessageBox.Show("Please enter a numeric value.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			e.Handled = true;
		}
		else if (e.KeyChar == '\r')
		{
			e.Handled = true;
			SendWhatsAppMessage();
		}
	}

	private void SendWhatsAppMessage()
	{
		string text = whatsappInput.Text;
		if (string.IsNullOrWhiteSpace(text) | (Operators.CompareString(text, "Enter Your Phone Number", TextCompare: false) == 0))
		{
			MessageBox.Show("Whatsapp number is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			whatsappInput.Focus();
			return;
		}
		CountryCode countryCode = (CountryCode)cbocountrycode.SelectedItem;
		string code = countryCode.Code;
		string whatsappmessage = ModUtlVariables.whatsappmessage;
		text = code + text;
		string text2 = "https://wa.me/" + text + "?text=" + Uri.EscapeDataString(whatsappmessage);
		string fileName = ModUtlVariables.WhatsappreceiptFileName + ".jpg";
		WhatsappDownloadRecipt(fileName);
		if (!string.IsNullOrEmpty(text2))
		{
			Process.Start(text2);
			ReSetControls();
		}
	}
}
