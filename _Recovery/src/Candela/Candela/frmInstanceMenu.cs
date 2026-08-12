using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInstanceMenu : Form
{
	public enum Orientation
	{
		Landscape,
		Portrait
	}

	public enum rptFormat
	{
		Excel,
		PDF,
		Image
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnRptReplicationError")]
	private Button _btnRptReplicationError;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("Button13")]
	private Button _Button13;

	[AccessedThroughProperty("Button15")]
	private Button _Button15;

	[AccessedThroughProperty("Button16")]
	private Button _Button16;

	[AccessedThroughProperty("btnFindSSBErrorFromXML")]
	private Button _btnFindSSBErrorFromXML;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button21")]
	private Button _Button21;

	[AccessedThroughProperty("Button22")]
	private Button _Button22;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("btnfrmPoTemplate")]
	private Button _btnfrmPoTemplate;

	[AccessedThroughProperty("Button24")]
	private Button _Button24;

	[AccessedThroughProperty("Button25")]
	private Button _Button25;

	[AccessedThroughProperty("Button26")]
	private Button _Button26;

	[AccessedThroughProperty("Button27")]
	private Button _Button27;

	[AccessedThroughProperty("btnStockShuffeling")]
	private Button _btnStockShuffeling;

	[AccessedThroughProperty("btnReindex")]
	private Button _btnReindex;

	[AccessedThroughProperty("Button28")]
	private Button _Button28;

	[AccessedThroughProperty("Button29")]
	private Button _Button29;

	[AccessedThroughProperty("Button30")]
	private Button _Button30;

	[AccessedThroughProperty("Button31")]
	private Button _Button31;

	[AccessedThroughProperty("Button32")]
	private Button _Button32;

	[AccessedThroughProperty("btnLangScript")]
	private Button _btnLangScript;

	[AccessedThroughProperty("Button33")]
	private Button _Button33;

	[AccessedThroughProperty("Button34")]
	private Button _Button34;

	[AccessedThroughProperty("btnDeletion")]
	private Button _btnDeletion;

	[AccessedThroughProperty("Button35")]
	private Button _Button35;

	[AccessedThroughProperty("Button36")]
	private Button _Button36;

	[AccessedThroughProperty("Button37")]
	private Button _Button37;

	[AccessedThroughProperty("Button38")]
	private Button _Button38;

	[AccessedThroughProperty("btnWCFShop")]
	private Button _btnWCFShop;

	[AccessedThroughProperty("Button39")]
	private Button _Button39;

	[AccessedThroughProperty("Button40")]
	private Button _Button40;

	[AccessedThroughProperty("Button41")]
	private Button _Button41;

	[AccessedThroughProperty("Button42")]
	private Button _Button42;

	[AccessedThroughProperty("Button43")]
	private Button _Button43;

	[AccessedThroughProperty("Button44")]
	private Button _Button44;

	[AccessedThroughProperty("Button45")]
	private Button _Button45;

	[AccessedThroughProperty("Button46")]
	private Button _Button46;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("btnCandelaRestaurant")]
	private Button _btnCandelaRestaurant;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

	[AccessedThroughProperty("Button23")]
	private Button _Button23;

	[AccessedThroughProperty("dtpDel")]
	private DateTimePicker _dtpDel;

	[AccessedThroughProperty("btnDataDeletion")]
	private Button _btnDataDeletion;

	[AccessedThroughProperty("Button47")]
	private Button _Button47;

	[AccessedThroughProperty("Button48")]
	private Button _Button48;

	[AccessedThroughProperty("Button49")]
	private Button _Button49;

	[AccessedThroughProperty("Button50")]
	private Button _Button50;

	[AccessedThroughProperty("Button51")]
	private Button _Button51;

	[AccessedThroughProperty("btnRegisterTourCompany")]
	private Button _btnRegisterTourCompany;

	[AccessedThroughProperty("btnRegisterTourLeader")]
	private Button _btnRegisterTourLeader;

	[AccessedThroughProperty("btnRegisterTourGuide")]
	private Button _btnRegisterTourGuide;

	[AccessedThroughProperty("btnRegisterTourDriver")]
	private Button _btnRegisterTourDriver;

	[AccessedThroughProperty("btnRegisterTourTransport")]
	private Button _btnRegisterTourTransport;

	[AccessedThroughProperty("btnR3Report")]
	private Button _btnR3Report;

	[AccessedThroughProperty("Button52")]
	private Button _Button52;

	private NameValueCollection mobjControlListForCompany;

	private NameValueCollection mobjControlListForTourLeader;

	private NameValueCollection mobjControlListForTourGuide;

	private NameValueCollection mobjControlListForTourDriver;

	private NameValueCollection mobjControlListForR3Report;

	private NameValueCollection mobjControlListForTourTransport;

	private string CCMresponce;

	public string InvoicePrinter;

	public string InvoiceType;

	public bool Print;

	public int Copies;

	public int InvoiceId;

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

	public int saleID;

	private int currentPageIndex;

	private string tmpFileName;

	private List<Stream> streamList;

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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Button btnRptReplicationError
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRptReplicationError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRptReplicationError_Click;
			if (_btnRptReplicationError != null)
			{
				_btnRptReplicationError.Click -= value2;
			}
			_btnRptReplicationError = value;
			if (_btnRptReplicationError != null)
			{
				_btnRptReplicationError.Click += value2;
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

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button6_Click;
			if (_Button6 != null)
			{
				_Button6.Click -= value2;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.Click += value2;
			}
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button7_Click;
			if (_Button7 != null)
			{
				_Button7.Click -= value2;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.Click += value2;
			}
		}
	}

	internal virtual Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button10_Click;
			if (_Button10 != null)
			{
				_Button10.Click -= value2;
			}
			_Button10 = value;
			if (_Button10 != null)
			{
				_Button10.Click += value2;
			}
		}
	}

	internal virtual Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button12_Click;
			if (_Button12 != null)
			{
				_Button12.Click -= value2;
			}
			_Button12 = value;
			if (_Button12 != null)
			{
				_Button12.Click += value2;
			}
		}
	}

	internal virtual Button Button13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button13_Click;
			if (_Button13 != null)
			{
				_Button13.Click -= value2;
			}
			_Button13 = value;
			if (_Button13 != null)
			{
				_Button13.Click += value2;
			}
		}
	}

	internal virtual Button Button15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button15_Click;
			if (_Button15 != null)
			{
				_Button15.Click -= value2;
			}
			_Button15 = value;
			if (_Button15 != null)
			{
				_Button15.Click += value2;
			}
		}
	}

	internal virtual Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button16_Click;
			if (_Button16 != null)
			{
				_Button16.Click -= value2;
			}
			_Button16 = value;
			if (_Button16 != null)
			{
				_Button16.Click += value2;
			}
		}
	}

	internal virtual Button btnFindSSBErrorFromXML
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFindSSBErrorFromXML;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFindSSBErrorFromXML_Click;
			if (_btnFindSSBErrorFromXML != null)
			{
				_btnFindSSBErrorFromXML.Click -= value2;
			}
			_btnFindSSBErrorFromXML = value;
			if (_btnFindSSBErrorFromXML != null)
			{
				_btnFindSSBErrorFromXML.Click += value2;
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

	internal virtual Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button17_Click;
			if (_Button17 != null)
			{
				_Button17.Click -= value2;
			}
			_Button17 = value;
			if (_Button17 != null)
			{
				_Button17.Click += value2;
			}
		}
	}

	internal virtual Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button18_Click;
			if (_Button18 != null)
			{
				_Button18.Click -= value2;
			}
			_Button18 = value;
			if (_Button18 != null)
			{
				_Button18.Click += value2;
			}
		}
	}

	internal virtual Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button19_Click;
			if (_Button19 != null)
			{
				_Button19.Click -= value2;
			}
			_Button19 = value;
			if (_Button19 != null)
			{
				_Button19.Click += value2;
			}
		}
	}

	internal virtual Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button21_Click;
			if (_Button21 != null)
			{
				_Button21.Click -= value2;
			}
			_Button21 = value;
			if (_Button21 != null)
			{
				_Button21.Click += value2;
			}
		}
	}

	internal virtual Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button22_Click;
			if (_Button22 != null)
			{
				_Button22.Click -= value2;
			}
			_Button22 = value;
			if (_Button22 != null)
			{
				_Button22.Click += value2;
			}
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

	internal virtual Button btnfrmPoTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnfrmPoTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnfrmPoTemplate_Click;
			if (_btnfrmPoTemplate != null)
			{
				_btnfrmPoTemplate.Click -= value2;
			}
			_btnfrmPoTemplate = value;
			if (_btnfrmPoTemplate != null)
			{
				_btnfrmPoTemplate.Click += value2;
			}
		}
	}

	internal virtual Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button24_Click;
			if (_Button24 != null)
			{
				_Button24.Click -= value2;
			}
			_Button24 = value;
			if (_Button24 != null)
			{
				_Button24.Click += value2;
			}
		}
	}

	internal virtual Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button25_Click;
			if (_Button25 != null)
			{
				_Button25.Click -= value2;
			}
			_Button25 = value;
			if (_Button25 != null)
			{
				_Button25.Click += value2;
			}
		}
	}

	internal virtual Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button26_Click;
			if (_Button26 != null)
			{
				_Button26.Click -= value2;
			}
			_Button26 = value;
			if (_Button26 != null)
			{
				_Button26.Click += value2;
			}
		}
	}

	internal virtual Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button27_Click;
			if (_Button27 != null)
			{
				_Button27.Click -= value2;
			}
			_Button27 = value;
			if (_Button27 != null)
			{
				_Button27.Click += value2;
			}
		}
	}

	internal virtual Button btnStockShuffeling
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStockShuffeling;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStockShuffeling_Click;
			if (_btnStockShuffeling != null)
			{
				_btnStockShuffeling.Click -= value2;
			}
			_btnStockShuffeling = value;
			if (_btnStockShuffeling != null)
			{
				_btnStockShuffeling.Click += value2;
			}
		}
	}

	internal virtual Button btnReindex
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReindex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReindex_Click;
			if (_btnReindex != null)
			{
				_btnReindex.Click -= value2;
			}
			_btnReindex = value;
			if (_btnReindex != null)
			{
				_btnReindex.Click += value2;
			}
		}
	}

	internal virtual Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button28_Click;
			if (_Button28 != null)
			{
				_Button28.Click -= value2;
			}
			_Button28 = value;
			if (_Button28 != null)
			{
				_Button28.Click += value2;
			}
		}
	}

	internal virtual Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button29_Click;
			if (_Button29 != null)
			{
				_Button29.Click -= value2;
			}
			_Button29 = value;
			if (_Button29 != null)
			{
				_Button29.Click += value2;
			}
		}
	}

	internal virtual Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button30_Click;
			if (_Button30 != null)
			{
				_Button30.Click -= value2;
			}
			_Button30 = value;
			if (_Button30 != null)
			{
				_Button30.Click += value2;
			}
		}
	}

	internal virtual Button Button31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button31_Click;
			if (_Button31 != null)
			{
				_Button31.Click -= value2;
			}
			_Button31 = value;
			if (_Button31 != null)
			{
				_Button31.Click += value2;
			}
		}
	}

	internal virtual Button Button32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button32_Click;
			if (_Button32 != null)
			{
				_Button32.Click -= value2;
			}
			_Button32 = value;
			if (_Button32 != null)
			{
				_Button32.Click += value2;
			}
		}
	}

	internal virtual Button btnLangScript
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLangScript;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLangScript_Click;
			if (_btnLangScript != null)
			{
				_btnLangScript.Click -= value2;
			}
			_btnLangScript = value;
			if (_btnLangScript != null)
			{
				_btnLangScript.Click += value2;
			}
		}
	}

	internal virtual Button Button33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button33_Click;
			if (_Button33 != null)
			{
				_Button33.Click -= value2;
			}
			_Button33 = value;
			if (_Button33 != null)
			{
				_Button33.Click += value2;
			}
		}
	}

	internal virtual Button Button34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button34_Click;
			if (_Button34 != null)
			{
				_Button34.Click -= value2;
			}
			_Button34 = value;
			if (_Button34 != null)
			{
				_Button34.Click += value2;
			}
		}
	}

	internal virtual Button btnDeletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeletion_Click;
			if (_btnDeletion != null)
			{
				_btnDeletion.Click -= value2;
			}
			_btnDeletion = value;
			if (_btnDeletion != null)
			{
				_btnDeletion.Click += value2;
			}
		}
	}

	internal virtual Button Button35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button35_Click;
			if (_Button35 != null)
			{
				_Button35.Click -= value2;
			}
			_Button35 = value;
			if (_Button35 != null)
			{
				_Button35.Click += value2;
			}
		}
	}

	internal virtual Button Button36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button36_Click_1;
			if (_Button36 != null)
			{
				_Button36.Click -= value2;
			}
			_Button36 = value;
			if (_Button36 != null)
			{
				_Button36.Click += value2;
			}
		}
	}

	internal virtual Button Button37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button37_Click;
			if (_Button37 != null)
			{
				_Button37.Click -= value2;
			}
			_Button37 = value;
			if (_Button37 != null)
			{
				_Button37.Click += value2;
			}
		}
	}

	internal virtual Button Button38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button38_Click;
			if (_Button38 != null)
			{
				_Button38.Click -= value2;
			}
			_Button38 = value;
			if (_Button38 != null)
			{
				_Button38.Click += value2;
			}
		}
	}

	internal virtual Button btnWCFShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWCFShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnWCFShop_Click;
			if (_btnWCFShop != null)
			{
				_btnWCFShop.Click -= value2;
			}
			_btnWCFShop = value;
			if (_btnWCFShop != null)
			{
				_btnWCFShop.Click += value2;
			}
		}
	}

	internal virtual Button Button39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button39_Click;
			if (_Button39 != null)
			{
				_Button39.Click -= value2;
			}
			_Button39 = value;
			if (_Button39 != null)
			{
				_Button39.Click += value2;
			}
		}
	}

	internal virtual Button Button40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button40_Click;
			if (_Button40 != null)
			{
				_Button40.Click -= value2;
			}
			_Button40 = value;
			if (_Button40 != null)
			{
				_Button40.Click += value2;
			}
		}
	}

	internal virtual Button Button41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button41_Click;
			if (_Button41 != null)
			{
				_Button41.Click -= value2;
			}
			_Button41 = value;
			if (_Button41 != null)
			{
				_Button41.Click += value2;
			}
		}
	}

	internal virtual Button Button42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button42_Click;
			if (_Button42 != null)
			{
				_Button42.Click -= value2;
			}
			_Button42 = value;
			if (_Button42 != null)
			{
				_Button42.Click += value2;
			}
		}
	}

	internal virtual Button Button43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button43_Click;
			if (_Button43 != null)
			{
				_Button43.Click -= value2;
			}
			_Button43 = value;
			if (_Button43 != null)
			{
				_Button43.Click += value2;
			}
		}
	}

	internal virtual Button Button44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button44_Click;
			if (_Button44 != null)
			{
				_Button44.Click -= value2;
			}
			_Button44 = value;
			if (_Button44 != null)
			{
				_Button44.Click += value2;
			}
		}
	}

	internal virtual Button Button45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button45_Click;
			if (_Button45 != null)
			{
				_Button45.Click -= value2;
			}
			_Button45 = value;
			if (_Button45 != null)
			{
				_Button45.Click += value2;
			}
		}
	}

	internal virtual Button Button46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button46_Click;
			if (_Button46 != null)
			{
				_Button46.Click -= value2;
			}
			_Button46 = value;
			if (_Button46 != null)
			{
				_Button46.Click += value2;
			}
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click_1;
			if (_Button3 != null)
			{
				_Button3.Click -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += value2;
			}
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button4_Click_1;
			if (_Button4 != null)
			{
				_Button4.Click -= value2;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += value2;
			}
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button8 = value;
		}
	}

	internal virtual Button btnCandelaRestaurant
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCandelaRestaurant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCandelaRestaurant_Click;
			if (_btnCandelaRestaurant != null)
			{
				_btnCandelaRestaurant.Click -= value2;
			}
			_btnCandelaRestaurant = value;
			if (_btnCandelaRestaurant != null)
			{
				_btnCandelaRestaurant.Click += value2;
			}
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button9_Click_1;
			if (_Button9 != null)
			{
				_Button9.Click -= value2;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.Click += value2;
			}
		}
	}

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button11_Click_1;
			if (_Button11 != null)
			{
				_Button11.Click -= value2;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.Click += value2;
			}
		}
	}

	internal virtual Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button14_Click_1;
			if (_Button14 != null)
			{
				_Button14.Click -= value2;
			}
			_Button14 = value;
			if (_Button14 != null)
			{
				_Button14.Click += value2;
			}
		}
	}

	internal virtual Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button20_Click_1;
			if (_Button20 != null)
			{
				_Button20.Click -= value2;
			}
			_Button20 = value;
			if (_Button20 != null)
			{
				_Button20.Click += value2;
			}
		}
	}

	internal virtual Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button23_Click_1;
			if (_Button23 != null)
			{
				_Button23.Click -= value2;
			}
			_Button23 = value;
			if (_Button23 != null)
			{
				_Button23.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDel
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDel = value;
		}
	}

	internal virtual Button btnDataDeletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDataDeletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDataDeletion_Click;
			if (_btnDataDeletion != null)
			{
				_btnDataDeletion.Click -= value2;
			}
			_btnDataDeletion = value;
			if (_btnDataDeletion != null)
			{
				_btnDataDeletion.Click += value2;
			}
		}
	}

	internal virtual Button Button47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button47_Click;
			if (_Button47 != null)
			{
				_Button47.Click -= value2;
			}
			_Button47 = value;
			if (_Button47 != null)
			{
				_Button47.Click += value2;
			}
		}
	}

	internal virtual Button Button48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button48 = value;
		}
	}

	internal virtual Button Button49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button49_Click;
			if (_Button49 != null)
			{
				_Button49.Click -= value2;
			}
			_Button49 = value;
			if (_Button49 != null)
			{
				_Button49.Click += value2;
			}
		}
	}

	internal virtual Button Button50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button50_Click;
			if (_Button50 != null)
			{
				_Button50.Click -= value2;
			}
			_Button50 = value;
			if (_Button50 != null)
			{
				_Button50.Click += value2;
			}
		}
	}

	internal virtual Button Button51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button51_Click;
			if (_Button51 != null)
			{
				_Button51.Click -= value2;
			}
			_Button51 = value;
			if (_Button51 != null)
			{
				_Button51.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourCompany_Click;
			if (_btnRegisterTourCompany != null)
			{
				_btnRegisterTourCompany.Click -= value2;
			}
			_btnRegisterTourCompany = value;
			if (_btnRegisterTourCompany != null)
			{
				_btnRegisterTourCompany.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourLeader_Click;
			if (_btnRegisterTourLeader != null)
			{
				_btnRegisterTourLeader.Click -= value2;
			}
			_btnRegisterTourLeader = value;
			if (_btnRegisterTourLeader != null)
			{
				_btnRegisterTourLeader.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourGuide_Click;
			if (_btnRegisterTourGuide != null)
			{
				_btnRegisterTourGuide.Click -= value2;
			}
			_btnRegisterTourGuide = value;
			if (_btnRegisterTourGuide != null)
			{
				_btnRegisterTourGuide.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourDriver_Click;
			if (_btnRegisterTourDriver != null)
			{
				_btnRegisterTourDriver.Click -= value2;
			}
			_btnRegisterTourDriver = value;
			if (_btnRegisterTourDriver != null)
			{
				_btnRegisterTourDriver.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourTransport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourTransport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourTransport_Click;
			if (_btnRegisterTourTransport != null)
			{
				_btnRegisterTourTransport.Click -= value2;
			}
			_btnRegisterTourTransport = value;
			if (_btnRegisterTourTransport != null)
			{
				_btnRegisterTourTransport.Click += value2;
			}
		}
	}

	internal virtual Button btnR3Report
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnR3Report;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnR3Report_Click;
			if (_btnR3Report != null)
			{
				_btnR3Report.Click -= value2;
			}
			_btnR3Report = value;
			if (_btnR3Report != null)
			{
				_btnR3Report.Click += value2;
			}
		}
	}

	internal virtual Button Button52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button52_Click;
			if (_Button52 != null)
			{
				_Button52.Click -= value2;
			}
			_Button52 = value;
			if (_Button52 != null)
			{
				_Button52.Click += value2;
			}
		}
	}

	public frmInstanceMenu()
	{
		base.Load += frmInstanceMenu_Load;
		__ENCAddToList(this);
		InvoicePrinter = string.Empty;
		Print = false;
		Copies = 1;
		InvoiceId = 1;
		FlagId = 1;
		ShopId = 2;
		Initialize = false;
		InvConSTr = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
		AmountInWords = string.Empty;
		HideDetail = false;
		ReportDataSource1 = new ReportDataSource();
		blnLoyalityClubON = false;
		Mode = 0;
		TableID = 5;
		KitchenID = 1;
		PrinterName = "HP LaserJet Professional P1102 on rasif";
		TableName = string.Empty;
		tmpFileName = string.Empty;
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
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.btnRptReplicationError = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Button51 = new System.Windows.Forms.Button();
		this.Button49 = new System.Windows.Forms.Button();
		this.Button48 = new System.Windows.Forms.Button();
		this.dtpDel = new System.Windows.Forms.DateTimePicker();
		this.btnDataDeletion = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button46 = new System.Windows.Forms.Button();
		this.Button45 = new System.Windows.Forms.Button();
		this.Button44 = new System.Windows.Forms.Button();
		this.Button43 = new System.Windows.Forms.Button();
		this.Button42 = new System.Windows.Forms.Button();
		this.Button40 = new System.Windows.Forms.Button();
		this.Button38 = new System.Windows.Forms.Button();
		this.Button36 = new System.Windows.Forms.Button();
		this.Button35 = new System.Windows.Forms.Button();
		this.btnDeletion = new System.Windows.Forms.Button();
		this.Button34 = new System.Windows.Forms.Button();
		this.Button32 = new System.Windows.Forms.Button();
		this.Button31 = new System.Windows.Forms.Button();
		this.Button30 = new System.Windows.Forms.Button();
		this.Button29 = new System.Windows.Forms.Button();
		this.btnReindex = new System.Windows.Forms.Button();
		this.btnStockShuffeling = new System.Windows.Forms.Button();
		this.Button27 = new System.Windows.Forms.Button();
		this.Button25 = new System.Windows.Forms.Button();
		this.Button22 = new System.Windows.Forms.Button();
		this.Button21 = new System.Windows.Forms.Button();
		this.Button19 = new System.Windows.Forms.Button();
		this.btnFindSSBErrorFromXML = new System.Windows.Forms.Button();
		this.Button16 = new System.Windows.Forms.Button();
		this.Button15 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.btnLangScript = new System.Windows.Forms.Button();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Button13 = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Button28 = new System.Windows.Forms.Button();
		this.Button17 = new System.Windows.Forms.Button();
		this.Button18 = new System.Windows.Forms.Button();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.btnfrmPoTemplate = new System.Windows.Forms.Button();
		this.Button24 = new System.Windows.Forms.Button();
		this.Button26 = new System.Windows.Forms.Button();
		this.Button33 = new System.Windows.Forms.Button();
		this.Button37 = new System.Windows.Forms.Button();
		this.btnWCFShop = new System.Windows.Forms.Button();
		this.Button39 = new System.Windows.Forms.Button();
		this.Button41 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.btnCandelaRestaurant = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button14 = new System.Windows.Forms.Button();
		this.Button20 = new System.Windows.Forms.Button();
		this.Button23 = new System.Windows.Forms.Button();
		this.Button47 = new System.Windows.Forms.Button();
		this.Button50 = new System.Windows.Forms.Button();
		this.btnRegisterTourCompany = new System.Windows.Forms.Button();
		this.btnRegisterTourLeader = new System.Windows.Forms.Button();
		this.btnRegisterTourGuide = new System.Windows.Forms.Button();
		this.btnRegisterTourDriver = new System.Windows.Forms.Button();
		this.btnRegisterTourTransport = new System.Windows.Forms.Button();
		this.btnR3Report = new System.Windows.Forms.Button();
		this.Button52 = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(15, 32);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(119, 36);
		button2.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Customer Messaging";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(803, 234);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(119, 36);
		button4.Size = size;
		this.Button2.TabIndex = 1;
		this.Button2.Text = "Prepare SSB Server";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button2.Visible = false;
		System.Windows.Forms.Button button5 = this.btnRptReplicationError;
		location = new System.Drawing.Point(12, 59);
		button5.Location = location;
		this.btnRptReplicationError.Name = "btnRptReplicationError";
		System.Windows.Forms.Button button6 = this.btnRptReplicationError;
		size = new System.Drawing.Size(119, 36);
		button6.Size = size;
		this.btnRptReplicationError.TabIndex = 3;
		this.btnRptReplicationError.Text = "J-06 Replcation Error Log";
		this.btnRptReplicationError.UseVisualStyleBackColor = true;
		this.btnRptReplicationError.Visible = false;
		this.GroupBox1.Controls.Add(this.Button51);
		this.GroupBox1.Controls.Add(this.Button49);
		this.GroupBox1.Controls.Add(this.Button48);
		this.GroupBox1.Controls.Add(this.dtpDel);
		this.GroupBox1.Controls.Add(this.btnDataDeletion);
		this.GroupBox1.Controls.Add(this.Button4);
		this.GroupBox1.Controls.Add(this.Button3);
		this.GroupBox1.Controls.Add(this.Button46);
		this.GroupBox1.Controls.Add(this.Button45);
		this.GroupBox1.Controls.Add(this.Button44);
		this.GroupBox1.Controls.Add(this.Button43);
		this.GroupBox1.Controls.Add(this.Button42);
		this.GroupBox1.Controls.Add(this.Button40);
		this.GroupBox1.Controls.Add(this.Button38);
		this.GroupBox1.Controls.Add(this.Button36);
		this.GroupBox1.Controls.Add(this.Button35);
		this.GroupBox1.Controls.Add(this.btnDeletion);
		this.GroupBox1.Controls.Add(this.Button34);
		this.GroupBox1.Controls.Add(this.Button32);
		this.GroupBox1.Controls.Add(this.Button31);
		this.GroupBox1.Controls.Add(this.Button30);
		this.GroupBox1.Controls.Add(this.Button29);
		this.GroupBox1.Controls.Add(this.btnReindex);
		this.GroupBox1.Controls.Add(this.btnStockShuffeling);
		this.GroupBox1.Controls.Add(this.Button27);
		this.GroupBox1.Controls.Add(this.Button25);
		this.GroupBox1.Controls.Add(this.Button22);
		this.GroupBox1.Controls.Add(this.Button21);
		this.GroupBox1.Controls.Add(this.Button19);
		this.GroupBox1.Controls.Add(this.btnFindSSBErrorFromXML);
		this.GroupBox1.Controls.Add(this.Button16);
		this.GroupBox1.Controls.Add(this.Button15);
		this.GroupBox1.Controls.Add(this.Button12);
		this.GroupBox1.Controls.Add(this.Button10);
		this.GroupBox1.Controls.Add(this.Button7);
		this.GroupBox1.Controls.Add(this.Button6);
		this.GroupBox1.Controls.Add(this.Button1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 202);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(735, 309);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Loyality Club forms";
		this.GroupBox1.Visible = false;
		System.Windows.Forms.Button button7 = this.Button51;
		location = new System.Drawing.Point(643, 283);
		button7.Location = location;
		this.Button51.Name = "Button51";
		System.Windows.Forms.Button button8 = this.Button51;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.Button51.TabIndex = 53;
		this.Button51.Text = "Button51";
		this.Button51.UseVisualStyleBackColor = true;
		this.Button51.Visible = false;
		System.Windows.Forms.Button button9 = this.Button49;
		location = new System.Drawing.Point(44, 217);
		button9.Location = location;
		this.Button49.Name = "Button49";
		System.Windows.Forms.Button button10 = this.Button49;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.Button49.TabIndex = 52;
		this.Button49.Text = "Product List";
		this.Button49.UseVisualStyleBackColor = true;
		this.Button49.Visible = false;
		System.Windows.Forms.Button button11 = this.Button48;
		location = new System.Drawing.Point(26, 255);
		button11.Location = location;
		this.Button48.Name = "Button48";
		System.Windows.Forms.Button button12 = this.Button48;
		size = new System.Drawing.Size(75, 23);
		button12.Size = size;
		this.Button48.TabIndex = 52;
		this.Button48.Text = "JSON";
		this.Button48.UseVisualStyleBackColor = true;
		this.Button48.Visible = false;
		this.dtpDel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDel;
		location = new System.Drawing.Point(0, 174);
		dateTimePicker.Location = location;
		this.dtpDel.Name = "dtpDel";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDel;
		size = new System.Drawing.Size(119, 20);
		dateTimePicker2.Size = size;
		this.dtpDel.TabIndex = 43;
		this.dtpDel.Visible = false;
		System.Windows.Forms.Button button13 = this.btnDataDeletion;
		location = new System.Drawing.Point(15, 102);
		button13.Location = location;
		this.btnDataDeletion.Name = "btnDataDeletion";
		System.Windows.Forms.Button button14 = this.btnDataDeletion;
		size = new System.Drawing.Size(119, 56);
		button14.Size = size;
		this.btnDataDeletion.TabIndex = 42;
		this.btnDataDeletion.Text = "dataDeletion";
		this.btnDataDeletion.UseVisualStyleBackColor = true;
		this.btnDataDeletion.Visible = false;
		System.Windows.Forms.Button button15 = this.Button4;
		location = new System.Drawing.Point(140, 74);
		button15.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button16 = this.Button4;
		size = new System.Drawing.Size(119, 36);
		button16.Size = size;
		this.Button4.TabIndex = 41;
		this.Button4.Text = "Sales Tax Report";
		this.Button4.UseVisualStyleBackColor = true;
		this.Button4.Visible = false;
		System.Windows.Forms.Button button17 = this.Button3;
		location = new System.Drawing.Point(140, 32);
		button17.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button18 = this.Button3;
		size = new System.Drawing.Size(119, 36);
		button18.Size = size;
		this.Button3.TabIndex = 40;
		this.Button3.Text = "Closing Voucher";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button3.Visible = false;
		System.Windows.Forms.Button button19 = this.Button46;
		location = new System.Drawing.Point(622, 175);
		button19.Location = location;
		this.Button46.Name = "Button46";
		System.Windows.Forms.Button button20 = this.Button46;
		size = new System.Drawing.Size(82, 42);
		button20.Size = size;
		this.Button46.TabIndex = 39;
		this.Button46.Text = "test report";
		this.Button46.UseVisualStyleBackColor = true;
		this.Button46.Visible = false;
		System.Windows.Forms.Button button21 = this.Button45;
		location = new System.Drawing.Point(622, 116);
		button21.Location = location;
		this.Button45.Name = "Button45";
		System.Windows.Forms.Button button22 = this.Button45;
		size = new System.Drawing.Size(82, 42);
		button22.Size = size;
		this.Button45.TabIndex = 38;
		this.Button45.Text = "Auto DB Backup";
		this.Button45.UseVisualStyleBackColor = true;
		this.Button45.Visible = false;
		System.Windows.Forms.Button button23 = this.Button44;
		location = new System.Drawing.Point(619, 74);
		button23.Location = location;
		this.Button44.Name = "Button44";
		System.Windows.Forms.Button button24 = this.Button44;
		size = new System.Drawing.Size(97, 36);
		button24.Size = size;
		this.Button44.TabIndex = 37;
		this.Button44.Text = "Restaurant Report";
		this.Button44.UseVisualStyleBackColor = true;
		this.Button44.Visible = false;
		System.Windows.Forms.Button button25 = this.Button43;
		location = new System.Drawing.Point(619, 32);
		button25.Location = location;
		this.Button43.Name = "Button43";
		System.Windows.Forms.Button button26 = this.Button43;
		size = new System.Drawing.Size(97, 36);
		button26.Size = size;
		this.Button43.TabIndex = 37;
		this.Button43.Text = "Restaurant";
		this.Button43.UseVisualStyleBackColor = true;
		this.Button43.Visible = false;
		System.Windows.Forms.Button button27 = this.Button42;
		location = new System.Drawing.Point(612, 236);
		button27.Location = location;
		this.Button42.Name = "Button42";
		System.Windows.Forms.Button button28 = this.Button42;
		size = new System.Drawing.Size(82, 42);
		button28.Size = size;
		this.Button42.TabIndex = 36;
		this.Button42.Text = "Print Invoice";
		this.Button42.UseVisualStyleBackColor = true;
		this.Button42.Visible = false;
		System.Windows.Forms.Button button29 = this.Button40;
		location = new System.Drawing.Point(548, 281);
		button29.Location = location;
		this.Button40.Name = "Button40";
		System.Windows.Forms.Button button30 = this.Button40;
		size = new System.Drawing.Size(78, 42);
		button30.Size = size;
		this.Button40.TabIndex = 35;
		this.Button40.Text = "Verify STR";
		this.Button40.UseVisualStyleBackColor = true;
		this.Button40.Visible = false;
		System.Windows.Forms.Button button31 = this.Button38;
		location = new System.Drawing.Point(501, 242);
		button31.Location = location;
		this.Button38.Name = "Button38";
		System.Windows.Forms.Button button32 = this.Button38;
		size = new System.Drawing.Size(105, 36);
		button32.Size = size;
		this.Button38.TabIndex = 34;
		this.Button38.Text = "C-17 Assembly Product";
		this.Button38.UseVisualStyleBackColor = true;
		this.Button38.Visible = false;
		System.Windows.Forms.Button button33 = this.Button36;
		location = new System.Drawing.Point(501, 200);
		button33.Location = location;
		this.Button36.Name = "Button36";
		System.Windows.Forms.Button button34 = this.Button36;
		size = new System.Drawing.Size(105, 36);
		button34.Size = size;
		this.Button36.TabIndex = 33;
		this.Button36.Text = "Shop Type";
		this.Button36.UseVisualStyleBackColor = true;
		this.Button36.Visible = false;
		System.Windows.Forms.Button button35 = this.Button35;
		location = new System.Drawing.Point(501, 158);
		button35.Location = location;
		this.Button35.Name = "Button35";
		System.Windows.Forms.Button button36 = this.Button35;
		size = new System.Drawing.Size(105, 36);
		button36.Size = size;
		this.Button35.TabIndex = 33;
		this.Button35.Text = "Group Line Items";
		this.Button35.UseVisualStyleBackColor = true;
		this.Button35.Visible = false;
		System.Windows.Forms.Button button37 = this.btnDeletion;
		location = new System.Drawing.Point(501, 116);
		button37.Location = location;
		this.btnDeletion.Name = "btnDeletion";
		System.Windows.Forms.Button button38 = this.btnDeletion;
		size = new System.Drawing.Size(105, 36);
		button38.Size = size;
		this.btnDeletion.TabIndex = 32;
		this.btnDeletion.Text = "Deletion";
		this.btnDeletion.UseVisualStyleBackColor = true;
		this.btnDeletion.Visible = false;
		System.Windows.Forms.Button button39 = this.Button34;
		location = new System.Drawing.Point(501, 74);
		button39.Location = location;
		this.Button34.Name = "Button34";
		System.Windows.Forms.Button button40 = this.Button34;
		size = new System.Drawing.Size(105, 36);
		button40.Size = size;
		this.Button34.TabIndex = 31;
		this.Button34.Text = "Export Product";
		this.Button34.UseVisualStyleBackColor = true;
		this.Button34.Visible = false;
		System.Windows.Forms.Button button41 = this.Button32;
		location = new System.Drawing.Point(390, 284);
		button41.Location = location;
		this.Button32.Name = "Button32";
		System.Windows.Forms.Button button42 = this.Button32;
		size = new System.Drawing.Size(152, 36);
		button42.Size = size;
		this.Button32.TabIndex = 29;
		this.Button32.Text = "System Configuration Report";
		this.Button32.UseVisualStyleBackColor = true;
		this.Button32.Visible = false;
		System.Windows.Forms.Button button43 = this.Button31;
		location = new System.Drawing.Point(390, 242);
		button43.Location = location;
		this.Button31.Name = "Button31";
		System.Windows.Forms.Button button44 = this.Button31;
		size = new System.Drawing.Size(105, 36);
		button44.Size = size;
		this.Button31.TabIndex = 28;
		this.Button31.Text = "C-66 Below Cost sales report";
		this.Button31.UseVisualStyleBackColor = true;
		this.Button31.Visible = false;
		System.Windows.Forms.Button button45 = this.Button30;
		location = new System.Drawing.Point(390, 200);
		button45.Location = location;
		this.Button30.Name = "Button30";
		System.Windows.Forms.Button button46 = this.Button30;
		size = new System.Drawing.Size(105, 36);
		button46.Size = size;
		this.Button30.TabIndex = 27;
		this.Button30.Text = "N09-Dispatch Mangment Report";
		this.Button30.UseVisualStyleBackColor = true;
		this.Button30.Visible = false;
		System.Windows.Forms.Button button47 = this.Button29;
		location = new System.Drawing.Point(390, 158);
		button47.Location = location;
		this.Button29.Name = "Button29";
		System.Windows.Forms.Button button48 = this.Button29;
		size = new System.Drawing.Size(105, 36);
		button48.Size = size;
		this.Button29.TabIndex = 26;
		this.Button29.Text = "N07-Total Sale By Campaign";
		this.Button29.UseVisualStyleBackColor = true;
		this.Button29.Visible = false;
		System.Windows.Forms.Button button49 = this.btnReindex;
		location = new System.Drawing.Point(390, 116);
		button49.Location = location;
		this.btnReindex.Name = "btnReindex";
		System.Windows.Forms.Button button50 = this.btnReindex;
		size = new System.Drawing.Size(105, 36);
		button50.Size = size;
		this.btnReindex.TabIndex = 25;
		this.btnReindex.Text = "ReIndex utility";
		this.btnReindex.UseVisualStyleBackColor = true;
		this.btnReindex.Visible = false;
		System.Windows.Forms.Button button51 = this.btnStockShuffeling;
		location = new System.Drawing.Point(265, 284);
		button51.Location = location;
		this.btnStockShuffeling.Name = "btnStockShuffeling";
		System.Windows.Forms.Button button52 = this.btnStockShuffeling;
		size = new System.Drawing.Size(119, 36);
		button52.Size = size;
		this.btnStockShuffeling.TabIndex = 24;
		this.btnStockShuffeling.Text = "Stock Shuffeling";
		this.btnStockShuffeling.UseVisualStyleBackColor = true;
		this.btnStockShuffeling.Visible = false;
		System.Windows.Forms.Button button53 = this.Button27;
		location = new System.Drawing.Point(390, 74);
		button53.Location = location;
		this.Button27.Name = "Button27";
		System.Windows.Forms.Button button54 = this.Button27;
		size = new System.Drawing.Size(105, 36);
		button54.Size = size;
		this.Button27.TabIndex = 23;
		this.Button27.Text = "Customer Points Reports";
		this.Button27.UseVisualStyleBackColor = true;
		this.Button27.Visible = false;
		System.Windows.Forms.Button button55 = this.Button25;
		location = new System.Drawing.Point(140, 284);
		button55.Location = location;
		this.Button25.Name = "Button25";
		System.Windows.Forms.Button button56 = this.Button25;
		size = new System.Drawing.Size(119, 36);
		button56.Size = size;
		this.Button25.TabIndex = 22;
		this.Button25.Text = "Configure Line Item";
		this.Button25.UseVisualStyleBackColor = true;
		this.Button25.Visible = false;
		System.Windows.Forms.Button button57 = this.Button22;
		location = new System.Drawing.Point(265, 242);
		button57.Location = location;
		this.Button22.Name = "Button22";
		System.Windows.Forms.Button button58 = this.Button22;
		size = new System.Drawing.Size(119, 36);
		button58.Size = size;
		this.Button22.TabIndex = 20;
		this.Button22.Text = "N08-Card Status Report";
		this.Button22.UseVisualStyleBackColor = true;
		this.Button22.Visible = false;
		System.Windows.Forms.Button button59 = this.Button21;
		location = new System.Drawing.Point(140, 242);
		button59.Location = location;
		this.Button21.Name = "Button21";
		System.Windows.Forms.Button button60 = this.Button21;
		size = new System.Drawing.Size(119, 36);
		button60.Size = size;
		this.Button21.TabIndex = 19;
		this.Button21.Text = "Card Wise Customer";
		this.Button21.UseVisualStyleBackColor = true;
		this.Button21.Visible = false;
		System.Windows.Forms.Button button61 = this.Button19;
		location = new System.Drawing.Point(390, 32);
		button61.Location = location;
		this.Button19.Name = "Button19";
		System.Windows.Forms.Button button62 = this.Button19;
		size = new System.Drawing.Size(105, 36);
		button62.Size = size;
		this.Button19.TabIndex = 17;
		this.Button19.Text = "C 11-Shop Sale Report";
		this.Button19.UseVisualStyleBackColor = true;
		this.Button19.Visible = false;
		System.Windows.Forms.Button button63 = this.btnFindSSBErrorFromXML;
		location = new System.Drawing.Point(265, 158);
		button63.Location = location;
		this.btnFindSSBErrorFromXML.Name = "btnFindSSBErrorFromXML";
		System.Windows.Forms.Button button64 = this.btnFindSSBErrorFromXML;
		size = new System.Drawing.Size(119, 36);
		button64.Size = size;
		this.btnFindSSBErrorFromXML.TabIndex = 16;
		this.btnFindSSBErrorFromXML.Text = "Troubleshoot XML File";
		this.btnFindSSBErrorFromXML.UseVisualStyleBackColor = true;
		this.btnFindSSBErrorFromXML.Visible = false;
		System.Windows.Forms.Button button65 = this.Button16;
		location = new System.Drawing.Point(265, 200);
		button65.Location = location;
		this.Button16.Name = "Button16";
		System.Windows.Forms.Button button66 = this.Button16;
		size = new System.Drawing.Size(119, 36);
		button66.Size = size;
		this.Button16.TabIndex = 15;
		this.Button16.Text = "Customer Complaint REport";
		this.Button16.UseVisualStyleBackColor = true;
		this.Button16.Visible = false;
		System.Windows.Forms.Button button67 = this.Button15;
		location = new System.Drawing.Point(140, 200);
		button67.Location = location;
		this.Button15.Name = "Button15";
		System.Windows.Forms.Button button68 = this.Button15;
		size = new System.Drawing.Size(119, 36);
		button68.Size = size;
		this.Button15.TabIndex = 14;
		this.Button15.Text = "Customer Profile Report";
		this.Button15.UseVisualStyleBackColor = true;
		this.Button15.Visible = false;
		System.Windows.Forms.Button button69 = this.Button12;
		location = new System.Drawing.Point(140, 158);
		button69.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button70 = this.Button12;
		size = new System.Drawing.Size(119, 36);
		button70.Size = size;
		this.Button12.TabIndex = 11;
		this.Button12.Text = "Export Customer Info";
		this.Button12.UseVisualStyleBackColor = true;
		this.Button12.Visible = false;
		System.Windows.Forms.Button button71 = this.Button10;
		location = new System.Drawing.Point(265, 116);
		button71.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button72 = this.Button10;
		size = new System.Drawing.Size(119, 36);
		button72.Size = size;
		this.Button10.TabIndex = 9;
		this.Button10.Text = "Customer Messaging";
		this.Button10.UseVisualStyleBackColor = true;
		this.Button10.Visible = false;
		System.Windows.Forms.Button button73 = this.Button7;
		location = new System.Drawing.Point(265, 74);
		button73.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button74 = this.Button7;
		size = new System.Drawing.Size(119, 36);
		button74.Size = size;
		this.Button7.TabIndex = 6;
		this.Button7.Text = "Card Status Report And Action";
		this.Button7.UseVisualStyleBackColor = true;
		this.Button7.Visible = false;
		System.Windows.Forms.Button button75 = this.Button6;
		location = new System.Drawing.Point(265, 32);
		button75.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button76 = this.Button6;
		size = new System.Drawing.Size(119, 36);
		button76.Size = size;
		this.Button6.TabIndex = 5;
		this.Button6.Text = "Customer Camplaint";
		this.Button6.UseVisualStyleBackColor = true;
		this.Button6.Visible = false;
		System.Windows.Forms.Button button77 = this.btnLangScript;
		location = new System.Drawing.Point(8, 4);
		button77.Location = location;
		this.btnLangScript.Name = "btnLangScript";
		System.Windows.Forms.Button button78 = this.btnLangScript;
		size = new System.Drawing.Size(105, 36);
		button78.Size = size;
		this.btnLangScript.TabIndex = 30;
		this.btnLangScript.Text = "Lang Script";
		this.btnLangScript.UseVisualStyleBackColor = true;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(11, 419);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(30, 22);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 40;
		this.DataGridView1.Visible = false;
		System.Windows.Forms.Button button79 = this.Button13;
		location = new System.Drawing.Point(15, 19);
		button79.Location = location;
		this.Button13.Name = "Button13";
		System.Windows.Forms.Button button80 = this.Button13;
		size = new System.Drawing.Size(119, 36);
		button80.Size = size;
		this.Button13.TabIndex = 12;
		this.Button13.Text = "Webstore Deployment";
		this.Button13.UseVisualStyleBackColor = true;
		this.Button13.Visible = false;
		this.GroupBox2.Controls.Add(this.Button28);
		this.GroupBox2.Controls.Add(this.Button17);
		this.GroupBox2.Controls.Add(this.Button13);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(137, 17);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(155, 139);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Webstore";
		this.GroupBox2.Visible = false;
		System.Windows.Forms.Button button81 = this.Button28;
		location = new System.Drawing.Point(15, 103);
		button81.Location = location;
		this.Button28.Name = "Button28";
		System.Windows.Forms.Button button82 = this.Button28;
		size = new System.Drawing.Size(119, 33);
		button82.Size = size;
		this.Button28.TabIndex = 18;
		this.Button28.Text = "Data Transfer";
		this.Button28.UseVisualStyleBackColor = true;
		this.Button28.Visible = false;
		System.Windows.Forms.Button button83 = this.Button17;
		location = new System.Drawing.Point(15, 61);
		button83.Location = location;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button84 = this.Button17;
		size = new System.Drawing.Size(119, 36);
		button84.Size = size;
		this.Button17.TabIndex = 12;
		this.Button17.Text = "Webstore Integration";
		this.Button17.UseVisualStyleBackColor = true;
		this.Button17.Visible = false;
		System.Windows.Forms.Button button85 = this.Button18;
		location = new System.Drawing.Point(12, 101);
		button85.Location = location;
		this.Button18.Name = "Button18";
		System.Windows.Forms.Button button86 = this.Button18;
		size = new System.Drawing.Size(119, 36);
		button86.Size = size;
		this.Button18.TabIndex = 14;
		this.Button18.Text = "Candela Training Mode";
		this.Button18.UseVisualStyleBackColor = true;
		this.Button18.Visible = false;
		this.FlowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.FlowLayoutPanel1.Controls.Add(this.btnfrmPoTemplate);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(307, 17);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(200, 55);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 15;
		this.FlowLayoutPanel1.Visible = false;
		System.Windows.Forms.Button button87 = this.btnfrmPoTemplate;
		location = new System.Drawing.Point(3, 3);
		button87.Location = location;
		this.btnfrmPoTemplate.Name = "btnfrmPoTemplate";
		System.Windows.Forms.Button button88 = this.btnfrmPoTemplate;
		size = new System.Drawing.Size(111, 39);
		button88.Size = size;
		this.btnfrmPoTemplate.TabIndex = 0;
		this.btnfrmPoTemplate.Text = "PO Template";
		this.btnfrmPoTemplate.UseVisualStyleBackColor = true;
		this.btnfrmPoTemplate.Visible = false;
		System.Windows.Forms.Button button89 = this.Button24;
		location = new System.Drawing.Point(311, 78);
		button89.Location = location;
		this.Button24.Name = "Button24";
		System.Windows.Forms.Button button90 = this.Button24;
		size = new System.Drawing.Size(178, 36);
		button90.Size = size;
		this.Button24.TabIndex = 16;
		this.Button24.Text = "DayEndClosingReport";
		this.Button24.UseVisualStyleBackColor = true;
		this.Button24.Visible = false;
		System.Windows.Forms.Button button91 = this.Button26;
		location = new System.Drawing.Point(526, 71);
		button91.Location = location;
		this.Button26.Name = "Button26";
		System.Windows.Forms.Button button92 = this.Button26;
		size = new System.Drawing.Size(82, 23);
		button92.Size = size;
		this.Button26.TabIndex = 17;
		this.Button26.Text = "Candela Health";
		this.Button26.UseVisualStyleBackColor = true;
		this.Button26.Visible = false;
		System.Windows.Forms.Button button93 = this.Button33;
		location = new System.Drawing.Point(579, 120);
		button93.Location = location;
		this.Button33.Name = "Button33";
		System.Windows.Forms.Button button94 = this.Button33;
		size = new System.Drawing.Size(137, 42);
		button94.Size = size;
		this.Button33.TabIndex = 18;
		this.Button33.Text = "Check GL Integration";
		this.Button33.UseVisualStyleBackColor = true;
		this.Button33.Visible = false;
		System.Windows.Forms.Button button95 = this.Button37;
		location = new System.Drawing.Point(359, 129);
		button95.Location = location;
		this.Button37.Name = "Button37";
		System.Windows.Forms.Button button96 = this.Button37;
		size = new System.Drawing.Size(159, 33);
		button96.Size = size;
		this.Button37.TabIndex = 19;
		this.Button37.Text = "WebStore Initial Data Prepare";
		this.Button37.UseVisualStyleBackColor = true;
		this.Button37.Visible = false;
		System.Windows.Forms.Button button97 = this.btnWCFShop;
		location = new System.Drawing.Point(556, 17);
		button97.Location = location;
		this.btnWCFShop.Name = "btnWCFShop";
		System.Windows.Forms.Button button98 = this.btnWCFShop;
		size = new System.Drawing.Size(82, 23);
		button98.Size = size;
		this.btnWCFShop.TabIndex = 20;
		this.btnWCFShop.Text = "WCF Shop";
		this.btnWCFShop.UseVisualStyleBackColor = true;
		this.btnWCFShop.Visible = false;
		System.Windows.Forms.Button button99 = this.Button39;
		location = new System.Drawing.Point(644, 17);
		button99.Location = location;
		this.Button39.Name = "Button39";
		System.Windows.Forms.Button button100 = this.Button39;
		size = new System.Drawing.Size(82, 23);
		button100.Size = size;
		this.Button39.TabIndex = 20;
		this.Button39.Text = "WCF HO";
		this.Button39.UseVisualStyleBackColor = true;
		this.Button39.Visible = false;
		System.Windows.Forms.Button button101 = this.Button41;
		location = new System.Drawing.Point(615, 66);
		button101.Location = location;
		this.Button41.Name = "Button41";
		System.Windows.Forms.Button button102 = this.Button41;
		size = new System.Drawing.Size(82, 23);
		button102.Size = size;
		this.Button41.TabIndex = 21;
		this.Button41.Text = "Table Proc";
		this.Button41.UseVisualStyleBackColor = true;
		this.Button41.Visible = false;
		System.Windows.Forms.Button button103 = this.Button5;
		location = new System.Drawing.Point(11, 154);
		button103.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button104 = this.Button5;
		size = new System.Drawing.Size(72, 42);
		button104.Size = size;
		this.Button5.TabIndex = 43;
		this.Button5.Text = "Check CC";
		this.Button5.UseVisualStyleBackColor = true;
		this.Button5.Visible = false;
		System.Windows.Forms.Button button105 = this.Button8;
		location = new System.Drawing.Point(89, 154);
		button105.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button106 = this.Button8;
		size = new System.Drawing.Size(72, 42);
		button106.Size = size;
		this.Button8.TabIndex = 44;
		this.Button8.Text = "Save CC info";
		this.Button8.UseVisualStyleBackColor = true;
		this.Button8.Visible = false;
		System.Windows.Forms.Button button107 = this.btnCandelaRestaurant;
		location = new System.Drawing.Point(402, 173);
		button107.Location = location;
		this.btnCandelaRestaurant.Name = "btnCandelaRestaurant";
		System.Windows.Forms.Button button108 = this.btnCandelaRestaurant;
		size = new System.Drawing.Size(116, 23);
		button108.Size = size;
		this.btnCandelaRestaurant.TabIndex = 45;
		this.btnCandelaRestaurant.Text = "Candela Restaurant";
		this.btnCandelaRestaurant.UseVisualStyleBackColor = true;
		this.btnCandelaRestaurant.Visible = false;
		System.Windows.Forms.Button button109 = this.Button9;
		location = new System.Drawing.Point(167, 154);
		button109.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button110 = this.Button9;
		size = new System.Drawing.Size(76, 42);
		button110.Size = size;
		this.Button9.TabIndex = 46;
		this.Button9.Text = "Sales Transfer";
		this.Button9.UseVisualStyleBackColor = true;
		this.Button9.Visible = false;
		System.Windows.Forms.Button button111 = this.Button11;
		location = new System.Drawing.Point(250, 163);
		button111.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button112 = this.Button11;
		size = new System.Drawing.Size(75, 23);
		button112.Size = size;
		this.Button11.TabIndex = 47;
		this.Button11.Text = "temp";
		this.Button11.UseVisualStyleBackColor = true;
		this.Button11.Visible = false;
		System.Windows.Forms.Button button113 = this.Button14;
		location = new System.Drawing.Point(579, 173);
		button113.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button114 = this.Button14;
		size = new System.Drawing.Size(75, 23);
		button114.Size = size;
		this.Button14.TabIndex = 48;
		this.Button14.Text = "invoice print";
		this.Button14.UseVisualStyleBackColor = true;
		this.Button14.Visible = false;
		System.Windows.Forms.Button button115 = this.Button20;
		location = new System.Drawing.Point(661, 172);
		button115.Location = location;
		this.Button20.Name = "Button20";
		System.Windows.Forms.Button button116 = this.Button20;
		size = new System.Drawing.Size(75, 23);
		button116.Size = size;
		this.Button20.TabIndex = 49;
		this.Button20.Text = "prov bill";
		this.Button20.UseVisualStyleBackColor = true;
		this.Button20.Visible = false;
		System.Windows.Forms.Button button117 = this.Button23;
		location = new System.Drawing.Point(513, 154);
		button117.Location = location;
		this.Button23.Name = "Button23";
		System.Windows.Forms.Button button118 = this.Button23;
		size = new System.Drawing.Size(75, 23);
		button118.Size = size;
		this.Button23.TabIndex = 50;
		this.Button23.Text = "final bill";
		this.Button23.UseVisualStyleBackColor = true;
		this.Button23.Visible = false;
		System.Windows.Forms.Button button119 = this.Button47;
		location = new System.Drawing.Point(615, 95);
		button119.Location = location;
		this.Button47.Name = "Button47";
		System.Windows.Forms.Button button120 = this.Button47;
		size = new System.Drawing.Size(82, 23);
		button120.Size = size;
		this.Button47.TabIndex = 51;
		this.Button47.Text = "Physical Audit";
		this.Button47.UseVisualStyleBackColor = true;
		this.Button47.Visible = false;
		System.Windows.Forms.Button button121 = this.Button50;
		location = new System.Drawing.Point(703, 66);
		button121.Location = location;
		this.Button50.Name = "Button50";
		System.Windows.Forms.Button button122 = this.Button50;
		size = new System.Drawing.Size(75, 23);
		button122.Size = size;
		this.Button50.TabIndex = 52;
		this.Button50.Text = "sale tarnsfer utility";
		this.Button50.UseVisualStyleBackColor = true;
		this.Button50.Visible = false;
		System.Windows.Forms.Button button123 = this.btnRegisterTourCompany;
		location = new System.Drawing.Point(753, 289);
		button123.Location = location;
		this.btnRegisterTourCompany.Name = "btnRegisterTourCompany";
		System.Windows.Forms.Button button124 = this.btnRegisterTourCompany;
		size = new System.Drawing.Size(126, 23);
		button124.Size = size;
		this.btnRegisterTourCompany.TabIndex = 53;
		this.btnRegisterTourCompany.Text = "Tour Company";
		this.btnRegisterTourCompany.UseVisualStyleBackColor = true;
		this.btnRegisterTourCompany.Visible = false;
		System.Windows.Forms.Button button125 = this.btnRegisterTourLeader;
		location = new System.Drawing.Point(753, 318);
		button125.Location = location;
		this.btnRegisterTourLeader.Name = "btnRegisterTourLeader";
		System.Windows.Forms.Button button126 = this.btnRegisterTourLeader;
		size = new System.Drawing.Size(125, 23);
		button126.Size = size;
		this.btnRegisterTourLeader.TabIndex = 54;
		this.btnRegisterTourLeader.Text = "Tour Leader";
		this.btnRegisterTourLeader.UseVisualStyleBackColor = true;
		this.btnRegisterTourLeader.Visible = false;
		System.Windows.Forms.Button button127 = this.btnRegisterTourGuide;
		location = new System.Drawing.Point(753, 347);
		button127.Location = location;
		this.btnRegisterTourGuide.Name = "btnRegisterTourGuide";
		System.Windows.Forms.Button button128 = this.btnRegisterTourGuide;
		size = new System.Drawing.Size(126, 23);
		button128.Size = size;
		this.btnRegisterTourGuide.TabIndex = 55;
		this.btnRegisterTourGuide.Text = "Tour Guide";
		this.btnRegisterTourGuide.UseVisualStyleBackColor = true;
		this.btnRegisterTourGuide.Visible = false;
		System.Windows.Forms.Button button129 = this.btnRegisterTourDriver;
		location = new System.Drawing.Point(753, 377);
		button129.Location = location;
		this.btnRegisterTourDriver.Name = "btnRegisterTourDriver";
		System.Windows.Forms.Button button130 = this.btnRegisterTourDriver;
		size = new System.Drawing.Size(126, 23);
		button130.Size = size;
		this.btnRegisterTourDriver.TabIndex = 56;
		this.btnRegisterTourDriver.Text = "Tour Driver";
		this.btnRegisterTourDriver.UseVisualStyleBackColor = true;
		this.btnRegisterTourDriver.Visible = false;
		System.Windows.Forms.Button button131 = this.btnRegisterTourTransport;
		location = new System.Drawing.Point(753, 406);
		button131.Location = location;
		this.btnRegisterTourTransport.Name = "btnRegisterTourTransport";
		System.Windows.Forms.Button button132 = this.btnRegisterTourTransport;
		size = new System.Drawing.Size(126, 23);
		button132.Size = size;
		this.btnRegisterTourTransport.TabIndex = 57;
		this.btnRegisterTourTransport.Text = "Tour Transport";
		this.btnRegisterTourTransport.UseVisualStyleBackColor = true;
		this.btnRegisterTourTransport.Visible = false;
		System.Windows.Forms.Button button133 = this.btnR3Report;
		location = new System.Drawing.Point(753, 435);
		button133.Location = location;
		this.btnR3Report.Name = "btnR3Report";
		System.Windows.Forms.Button button134 = this.btnR3Report;
		size = new System.Drawing.Size(126, 23);
		button134.Size = size;
		this.btnR3Report.TabIndex = 57;
		this.btnR3Report.Text = "R-03";
		this.btnR3Report.UseVisualStyleBackColor = true;
		this.btnR3Report.Visible = false;
		System.Windows.Forms.Button button135 = this.Button52;
		location = new System.Drawing.Point(753, 17);
		button135.Location = location;
		this.Button52.Name = "Button52";
		System.Windows.Forms.Button button136 = this.Button52;
		size = new System.Drawing.Size(125, 23);
		button136.Size = size;
		this.Button52.TabIndex = 58;
		this.Button52.Text = "Add Help Or Video";
		this.Button52.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(920, 523);
		this.ClientSize = size;
		this.Controls.Add(this.btnR3Report);
		this.Controls.Add(this.Button52);
		this.Controls.Add(this.btnRegisterTourTransport);
		this.Controls.Add(this.btnRegisterTourDriver);
		this.Controls.Add(this.btnRegisterTourGuide);
		this.Controls.Add(this.btnRegisterTourLeader);
		this.Controls.Add(this.btnRegisterTourCompany);
		this.Controls.Add(this.Button50);
		this.Controls.Add(this.Button47);
		this.Controls.Add(this.Button23);
		this.Controls.Add(this.Button20);
		this.Controls.Add(this.Button14);
		this.Controls.Add(this.Button11);
		this.Controls.Add(this.Button9);
		this.Controls.Add(this.btnCandelaRestaurant);
		this.Controls.Add(this.Button8);
		this.Controls.Add(this.Button5);
		this.Controls.Add(this.DataGridView1);
		this.Controls.Add(this.Button41);
		this.Controls.Add(this.Button39);
		this.Controls.Add(this.btnWCFShop);
		this.Controls.Add(this.Button37);
		this.Controls.Add(this.Button33);
		this.Controls.Add(this.Button26);
		this.Controls.Add(this.Button24);
		this.Controls.Add(this.btnLangScript);
		this.Controls.Add(this.FlowLayoutPanel1);
		this.Controls.Add(this.Button18);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnRptReplicationError);
		this.Controls.Add(this.Button2);
		this.Name = "frmInstanceMenu";
		this.Text = "Instance Menu";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmDefMembershipCard);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	public void ShowForm(Form MyForm, bool checkShopSelection = false, bool WelcomeScreen = false)
	{
		try
		{
			Application.DoEvents();
			Cursor = Cursors.WaitCursor;
			foreach (Form openForm in Application.OpenForms)
			{
				if (Operators.CompareString(openForm.Name, MyForm.Name, TextCompare: false) == 0)
				{
					openForm.BringToFront();
					return;
				}
			}
			bool IsForm = true;
			if (Operators.CompareString(MyForm.Name, MyProject.Forms.frmWelcome.Name, TextCompare: false) == 0)
			{
				MyForm.MdiParent = this;
				MyForm.WindowState = FormWindowState.Maximized;
				try
				{
					DataRow[] array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Control Type] = 'FormTitle' AND [Control Name] = 'FormTitle' AND [Form Name] = '" + MyForm.Name + "'");
					if (array != null && array.Length != 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							MyForm.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				MyForm.Show();
				return;
			}
			bool flag = false;
			if (Operators.CompareString(MyForm.Name, MyProject.Forms.frmReplication.Name, TextCompare: false) == 0 || (Operators.CompareString(MyForm.Name, "FrmGroupRights", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) || ModUtlGlobalFunctions.CanUserViewThisForm(MyForm.Name, ref IsForm))
			{
				MyForm.MdiParent = MdiParent;
				Application.DoEvents();
				if (IsForm)
				{
					ModUtlGlobalFunctions.ApplyStyleSheet(MyForm, MyForm.Name);
				}
				else
				{
					ModUtlGlobalFunctions.ApplyStyleSheet(MyForm, MyForm.Name, "Report");
				}
				MyForm.ShowIcon = false;
				MyForm.ControlBox = true;
				MyForm.FormBorderStyle = FormBorderStyle.Sizable;
				MyForm.MaximizeBox = true;
				MyForm.WindowState = FormWindowState.Maximized;
				MyForm.Show();
				Close();
			}
			else if (!WelcomeScreen)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	public void ShowFormWithOutSecurity(Form MyForm, bool checkShopSelection = false, bool WelcomeScreen = false)
	{
		try
		{
			Application.DoEvents();
			Cursor = Cursors.WaitCursor;
			foreach (Form openForm in Application.OpenForms)
			{
				if (Operators.CompareString(openForm.Name, MyForm.Name, TextCompare: false) == 0)
				{
					openForm.BringToFront();
					return;
				}
			}
			bool flag = true;
			if (Operators.CompareString(MyForm.Name, MyProject.Forms.frmWelcome.Name, TextCompare: false) == 0)
			{
				MyForm.MdiParent = this;
				MyForm.WindowState = FormWindowState.Maximized;
				try
				{
					DataRow[] array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Control Type] = 'FormTitle' AND [Control Name] = 'FormTitle' AND [Form Name] = '" + MyForm.Name + "'");
					if (array != null && array.Length != 0)
					{
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							MyForm.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				MyForm.Show();
			}
			else
			{
				MyForm.MdiParent = MdiParent;
				Application.DoEvents();
				ModUtlGlobalFunctions.ApplyStyleSheet(MyForm, MyForm.Name);
				MyForm.ShowIcon = false;
				MyForm.ControlBox = true;
				MyForm.FormBorderStyle = FormBorderStyle.Sizable;
				MyForm.MaximizeBox = true;
				MyForm.WindowState = FormWindowState.Maximized;
				MyForm.Show();
				Close();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			uiCtrlLogin uiCtrlLogin2 = new uiCtrlLogin();
			uiCtrlLogin2.ShowDialog();
			if (uiCtrlLogin2.DialogResult != DialogResult.OK)
			{
				return;
			}
			if (Operators.CompareString(uiCtrlLogin2.txtPwd.Text, "lumensoft", TextCompare: false) == 0)
			{
				if (uiCtrlLogin2.DialogResult == DialogResult.Cancel)
				{
					return;
				}
				MDIParent1 mdiParent = default(MDIParent1);
				foreach (Form openForm in Application.OpenForms)
				{
					if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						mdiParent = (MDIParent1)openForm;
					}
				}
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (Operators.CompareString(openForm2.Name, MyProject.Forms.frmPrepareDBforSSBServer.Name, TextCompare: false) == 0)
					{
						openForm2.BringToFront();
						return;
					}
				}
				frmPrepareDBforSSBServer frmPrepareDBforSSBServer2 = new frmPrepareDBforSSBServer();
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmPrepareDBforSSBServer, "frmPrepareDBforSSBServer");
				frmPrepareDBforSSBServer2.ControlBox = true;
				frmPrepareDBforSSBServer2.FormBorderStyle = FormBorderStyle.Sizable;
				frmPrepareDBforSSBServer2.MaximizeBox = true;
				frmPrepareDBforSSBServer2.WindowState = FormWindowState.Maximized;
				frmPrepareDBforSSBServer2.MdiParent = mdiParent;
				frmPrepareDBforSSBServer2.Show();
			}
			else
			{
				MessageBox.Show("Please enter a correct password.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardApprovalScreen);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnRptReplicationError_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.rptReplicationErrorLog);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCustomerCardActivation);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardDispatchCategory);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCustomerComplaint);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button7_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardStatusReprotAndAction);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button8_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmMembershipPolicy);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button9_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmDispatchManagment);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button10_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCustomerMesseging);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button11_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmMemberConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button12_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmExportCustomerInfo);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button13_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmWebstoreDeployment);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button14_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmMemberPointsBalance);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button15_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmRptCustomerProfile);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button16_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCustomerComplaintRpt);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnFindSSBErrorFromXML_Click(object sender, EventArgs e)
	{
		try
		{
			string prompt = "A password is required.";
			string title = "Title";
			string text = Interaction.InputBox(prompt, title, " ", 150, 150);
			string value = "lumensoft";
			if (!text.Equals(""))
			{
				text = text.TrimStart();
				if (!text.Equals(value))
				{
					MessageBox.Show("Incorrect password.");
					return;
				}
				MDIParent1 mdiParent = default(MDIParent1);
				foreach (Form openForm in Application.OpenForms)
				{
					if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						mdiParent = (MDIParent1)openForm;
					}
				}
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (Operators.CompareString(openForm2.Name, MyProject.Forms.frmFindSSBErrors.Name, TextCompare: false) == 0)
					{
						openForm2.BringToFront();
						return;
					}
				}
				frmFindSSBErrors frmFindSSBErrors2 = new frmFindSSBErrors();
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmFindSSBErrors, "frmFindSSBErrors");
				frmFindSSBErrors2.ControlBox = true;
				frmFindSSBErrors2.FormBorderStyle = FormBorderStyle.Sizable;
				frmFindSSBErrors2.MaximizeBox = true;
				frmFindSSBErrors2.WindowState = FormWindowState.Maximized;
				frmFindSSBErrors2.MdiParent = mdiParent;
				frmFindSSBErrors2.Show();
			}
			else
			{
				MessageBox.Show("Incorrect password.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button17_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmWebstoreIntegration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button18_Click(object sender, EventArgs e)
	{
		try
		{
			frmPracticeSystem frmPracticeSystem2 = new frmPracticeSystem();
			frmPracticeSystem2.MdiParent = MdiParent;
			frmPracticeSystem2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button20_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmMemberWelcome);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button19_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmShopSalewithPointsSystem);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button21_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardwiseCustomerReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button22_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardStatusReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnfrmPoTemplate_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmPoTemplate);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button23_Click(object sender, EventArgs e)
	{
		try
		{
			C11();
			ShowForm(MyProject.Forms.frmMemberCamplaintHistory);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button24_Click(object sender, EventArgs e)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			hashtable.Add("ReportPath", "\\Shop Activiites\\crptPosDayEndClosingReport.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			DataTable dataTable = ShopCashManagmentDAL.GetbyID(1, 2);
			hashtable.Add("DataTable", dataTable);
			global::Utility.Utility.gReportDataTable = dataTable;
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button25_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmConfigureLineItem);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button26_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCheckHealth);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button27_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCustPointsEarnedRedeemdRpt);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnStockShuffeling_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmStockShuffeling);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnReindex_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmReindex);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button28_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmWebstoreDataTransfer.MdiParent = MdiParent;
			MyProject.Forms.frmWebstoreDataTransfer.WindowState = FormWindowState.Maximized;
			MyProject.Forms.frmWebstoreDataTransfer.Show();
			MyProject.Forms.frmWebstoreDataTransfer.BringToFront();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button29_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmSaleByCampaign);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button30_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCardDispatchReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button31_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmBelowCostSalereport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button32_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmSysConfigReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void btnLangScript_Click(object sender, EventArgs e)
	{
		frmLangScript frmLangScript2 = new frmLangScript();
		frmLangScript2.Show();
	}

	private void Button33_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmCheckGLIntegration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Button34_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmExportProdForLoader);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnDeletion_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.DataDeleteUtility);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button35_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmGroupLineItemRights);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button36_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmDataAuditReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button36_Click_1(object sender, EventArgs e)
	{
	}

	private void Button37_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmWebstoreInitialDataPrepare);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button38_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.rptShopSalesAssemlyReport);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnWCFShop_Click(object sender, EventArgs e)
	{
		try
		{
			frmSychDataWCF frmSychDataWCF2 = new frmSychDataWCF();
			frmSychDataWCF2.MdiParent = MdiParent;
			frmSychDataWCF2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button39_Click(object sender, EventArgs e)
	{
		try
		{
			frmSychDataAtHOWCF frmSychDataAtHOWCF2 = new frmSychDataAtHOWCF();
			frmSychDataAtHOWCF2.MdiParent = MdiParent;
			frmSychDataAtHOWCF2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button40_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmVerifySTRUtility);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button41_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmTablesHelp);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button42_Click(object sender, EventArgs e)
	{
		PrintReport(1);
	}

	public void PrintReport(int TableID)
	{
		try
		{
			TableID = 1;
			string strSql = "SELECT DISTINCT tblDefKitchens.KitchenId  FROM         tblSalesLineItemsHolding INNER JOIN  tblSalesHolding ON tblSalesLineItemsHolding.sale_id = tblSalesHolding.Sale_id AND  tblSalesLineItemsHolding.shop_id = tblSalesHolding.shop_id INNER JOIN  tblDefKitchenItems INNER JOIN  tblDefKitchens ON tblDefKitchenItems.KitchenId = tblDefKitchens.KitchenId ON  tblSalesLineItemsHolding.Product_Item_ID = tblDefKitchenItems.ItemId  where tblSalesHolding.tableID=" + Conversions.ToString(TableID) + "";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select PrinterName from tbldefkitchens where kitchenID=", row["KitchenId"]), " ")));
				ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
				reportViewerFor.TableID = TableID;
				reportViewerFor.KitchenID = Conversions.ToInteger(row["KitchenId"]);
				reportViewerFor.HideDetail = false;
				reportViewerFor.PrinterName = Conversions.ToString(dataRow2["PrinterName"]);
				reportViewerFor.Print = true;
				reportViewerFor.InvoiceType = "Kitchen Invoice";
				reportViewerFor.ShowDialog();
				reportViewerFor.HideDetail = false;
				reportViewerFor.Dispose();
			}
			UpdateStatus(TableID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UpdateStatus(int tableID)
	{
		try
		{
			DALReports dALReports = new DALReports();
			string commandText = "update tblSalesLineItemsHolding set kitchenPrintStatus='True' where sale_id in(SELECT     Sale_id FROM         tblSalesHolding WHERE     (TableId = " + Conversions.ToString(tableID) + "))";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button43_Click(object sender, EventArgs e)
	{
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.InvoiceId = 1;
		reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		reportViewerFor.InvoiceType = "ProvisionalBill";
		reportViewerFor.ShowDialog();
	}

	private void Button44_Click(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmRestaurantSalesReport);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button45_Click(object sender, EventArgs e)
	{
		try
		{
			frmAutoBackup frmAutoBackup2 = new frmAutoBackup();
			frmAutoBackup2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button46_Click(object sender, EventArgs e)
	{
		try
		{
			frmMemberpointValueAdjustment frmMemberpointValueAdjustment2 = new frmMemberpointValueAdjustment();
			frmMemberpointValueAdjustment2.MdiParent = MdiParent;
			frmMemberpointValueAdjustment2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void C11()
	{
		string strSql = "Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code],  tbldefproducts.item_name as [Product Name], tbldefsizes.field_name as Size, tbldefCombinitions.field_name as Colors,  isnull(tblsaleslineitems.qty,0) as Quantity,  isnull((tblsaleslineitems.unit_price*tblsaleslineitems.qty),0) as [Sales],   isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Discount,   isnull(tblsaleslineitems.mem_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as [Cust. Discount], isnull(product_mkt_Discount,0) as [Mkt Discount], isnull(product_adj_Discount,0) [Adj Discount],  tblSales.Cash_amt AS [Cash Amt], tblSales.Card_amt as [Credit Card Amt] , tblDefProducts.Product_Pic, adjustment_comments as Comments  ,tblsaleslineitems.Product_Batch_No as [Batch No],  (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card'   when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], tblDefProducts.Technical_details AS [Technical Details], datename(dw,tblsales.sale_date) as [Day],   (ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblSalesLineItems.avg_Cost,0)) AS [Cost],   (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)    * ISNULL(tblSalesLineItems.qty, 0)) + (ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS [Gross Margin]   FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON   tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id          Where(1 = 1)  AND tblsales.shop_id IN(44,35,50,14,15,30,49,16,17,13,3,36,51,32,24,23,25,37,26,4,27,39,45,5,6,7,8,9,10,11,12,52,22,28,29,48,38,18,19,42,41,43,31,46,33,20,34,47,21,2,40)  AND tblDefProductPrice.End_date Is Null  AND  tblDefProducts.line_item_id IN (2,3,6,5)  AND tblDefProductPrice.end_date Is Null  And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '2014-02-11' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '2011-01-01'  Order By tblsales.sale_Date, tblsales.sale_id ";
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		DataGridView1.DataSource = dataTable;
	}

	private void Button3_Click_1(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmShopVoucherGeneration);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button4_Click_1(object sender, EventArgs e)
	{
		try
		{
			ShowForm(MyProject.Forms.frmTaxReport);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnCandelaRestaurant_Click(object sender, EventArgs e)
	{
	}

	private void Button9_Click_1(object sender, EventArgs e)
	{
		try
		{
			ShowFormWithOutSecurity(MyProject.Forms.frmSalesTransfer);
			Cursor = Cursors.Default;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button11_Click_1(object sender, EventArgs e)
	{
		try
		{
			string commandText = "select Config_Value from tblRCMSConfiguration where Config_Name = 'OnlineRegistrationKey'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			sqlDataReader.Read();
			if (sqlDataReader.HasRows && !string.IsNullOrEmpty(sqlDataReader[0].ToString()))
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

	private void Button14_Click_1(object sender, EventArgs e)
	{
		try
		{
			PrintReport1(5);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PrintReport1(int tableID)
	{
		try
		{
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			DataTable kitchenInfo = new SaleAndReturnDAL().GetKitchenInfo(tableID);
			if (kitchenInfo != null)
			{
				foreach (DataRow row in kitchenInfo.Rows)
				{
					DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select PrinterName from tbldefkitchens where kitchenID=", row["KitchenId"]), " ")));
					ReportViewer();
				}
			}
			saleAndReturnDAL.UpdateStatus(tableID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintReport2(int tableID, int shopID, string tableDesc)
	{
		try
		{
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			ReportViewer();
			saleAndReturnDAL.UpdateStatus(tableID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintReport3(int tableID, int shopID, string tableDesc, int copies, int saleID, int mode)
	{
		try
		{
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			ReportViewer();
			saleAndReturnDAL.UpdateStatus(tableID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintProvisionalBill(int tableID)
	{
		try
		{
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			ReportViewer();
			saleAndReturnDAL.UpdateStatus(tableID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void ReportViewer()
	{
		try
		{
			ReportDataSource reportDataSource = new ReportDataSource();
			string text = "";
			ReportViewer reportViewer = new ReportViewer();
			if (Operators.CompareString(InvoiceType, "Kitchen Invoice", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptKitchenBill.rdlc";
				reportViewer.LocalReport.ReportPath = "C:\\VSS\\Candela new\\Candela New\\Candela\\bin\\Debug\\Reports\\Sales Reports\\Sales Invoices\\rptKitchenBill.rdlc";
			}
			else if (Operators.CompareString(InvoiceType, "ProvisionalBill", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptProvisionalBill.rdlc";
				reportViewer.LocalReport.ReportPath = "C:\\VSS\\Candela new\\Candela New\\Candela\\bin\\Debug\\Reports\\Sales Reports\\Sales Invoices\\rptProvisionalBill.rdlc";
			}
			else
			{
				text = "Sales Invoices\\rptInvoice3Inch.rdlc";
				reportViewer.LocalReport.ReportPath = "C:\\VSS\\Candela new\\Candela New\\Candela\\bin\\Debug\\Reports\\Sales Reports\\Sales Invoices\\rptInvoice3Inch.rdlc";
				reportViewer.LocalReport.EnableExternalImages = true;
			}
			if (reportViewer.LocalReport.GetParameters().Count > 0)
			{
				List<ReportParameter> list = new List<ReportParameter>();
				foreach (ReportParameterInfo parameter in reportViewer.LocalReport.GetParameters())
				{
					if (Operators.CompareString(parameter.Name, "HideDetail", TextCompare: false) == 0)
					{
						ReportParameter item = new ReportParameter("HideDetail", Conversions.ToString(HideDetail));
						list.Add(item);
					}
					else if (Operators.CompareString(parameter.Name, "ImagePath", TextCompare: false) == 0)
					{
						ReportParameter item2 = new ReportParameter("ImagePath", "C:\\VSS\\Candela new\\Candela New\\Candela\\bin\\Debug\\Reports\\Sales Reports\\Sales Invoices\\");
						list.Add(item2);
					}
					else if (Operators.CompareString(parameter.Name, "Table", TextCompare: false) == 0)
					{
						ReportParameter item3 = new ReportParameter("Table", TableName);
						list.Add(item3);
					}
				}
				reportViewer.LocalReport.SetParameters(list);
			}
			int num = 1;
			num = ((Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) != 0) ? 1 : 0);
			if (Operators.CompareString(text, "Sales Invoices\\rptKitchenBill.rdlc", TextCompare: false) == 0)
			{
				DataSet dataSet = new DataSet();
				DataTable dataTable = new DAL.DALReports().GetDataTable("exec sp_PrdItemKitchenWise " + Conversions.ToString(TableID) + ", " + Conversions.ToString(KitchenID) + "");
				dataSet.Tables.Add(dataTable);
				dataSet.DataSetName = "CandelaKELDataSet";
				dataTable.TableName = "sp_PrdItemKitchenWise";
				reportDataSource.Name = "CandelaKELDataSet_sp_PrdItemKitchenWise";
				reportDataSource.Value = dataTable;
				reportViewer.LocalReport.DataSources.Add(reportDataSource);
				reportViewer.LocalReport.EnableExternalImages = true;
			}
			else if ((Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill.rdlc", TextCompare: false) == 0) | (Operators.CompareString(text, "Sales Invoices\\rptProvisionalBill5Inch.rdlc", TextCompare: false) == 0))
			{
				DataSet dataSet2 = new DataSet();
				DataTable dataTable2 = new DAL.DALReports().GetDataTable("exec spSalesInvoiceRestaurant " + Conversions.ToString(TableID) + ", " + Conversions.ToString(ShopId) + "");
				dataSet2.Tables.Add(dataTable2);
				dataSet2.DataSetName = "CandelaKELDataSet";
				dataTable2.TableName = "spSalesInvoiceRestaurant";
				reportDataSource.Name = "CandelaKELDataSet_spSalesInvoiceRestaurant";
				reportDataSource.Value = dataTable2;
				reportViewer.LocalReport.DataSources.Add(reportDataSource);
				reportViewer.LocalReport.EnableExternalImages = true;
			}
			else
			{
				DataSet dataSet3 = new DataSet();
				DataTable dataTable3 = new DAL.DALReports().GetDataTable("exec spSalesInvoiceNew " + Conversions.ToString(num) + ", " + Conversions.ToString(saleID) + ", " + Conversions.ToString(ShopId) + ", " + Conversions.ToString(Mode) + "");
				dataSet3.Tables.Add(dataTable3);
				dataSet3.DataSetName = "CandelaKELDataSet";
				dataTable3.TableName = "spSalesInvoiceNew";
				reportDataSource.Name = "CandelaKELDataSet_spSalesInvoiceNew";
				reportDataSource.Value = dataTable3;
				reportViewer.LocalReport.DataSources.Add(reportDataSource);
				reportViewer.LocalReport.EnableExternalImages = true;
			}
			reportViewer.Update();
			reportViewer.RefreshReport();
			Print1(reportViewer.LocalReport, Orientation.Portrait, Copies);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
	{
		tmpFileName = MyProject.Computer.FileSystem.GetTempFileName();
		FileStream fileStream = new FileStream(tmpFileName, FileMode.Create);
		streamList.Add(fileStream);
		return fileStream;
	}

	private void ExportToStream(LocalReport report, Orientation Orientation)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append("<DeviceInfo>");
			stringBuilder2.Append(" <OutputFormat>EMF</OutputFormat>");
			if (Orientation == Orientation.Portrait)
			{
				stringBuilder2.Append(" <PageWidth>" + Conversions.ToString(ModUtlVariables.PageWidth) + "in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>" + Conversions.ToString(ModUtlVariables.PageHieght) + "in</PageHeight>");
			}
			else
			{
				stringBuilder2.Append(" <PageWidth>" + Conversions.ToString(ModUtlVariables.PageHieght) + "in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>" + Conversions.ToString(ModUtlVariables.PageWidth) + "in</PageHeight>");
			}
			stringBuilder2.Append(" <MarginTop>" + Conversions.ToString(ModUtlVariables.TopMargin) + "in</MarginTop>");
			stringBuilder2.Append(" <MarginLeft>" + Conversions.ToString(ModUtlVariables.LeftMargin) + "in</MarginLeft>");
			stringBuilder2.Append(" <MarginRight>" + Conversions.ToString(ModUtlVariables.RightMargin) + "in</MarginRight>");
			stringBuilder2.Append(" <MarginBottom>" + Conversions.ToString(ModUtlVariables.BottomMargin) + "in</MarginBottom>");
			stringBuilder2.Append("</DeviceInfo>");
			stringBuilder2 = null;
			Warning[] warnings = null;
			report.Render("Image", stringBuilder.ToString(), CreateStream, out warnings);
			foreach (Stream stream in streamList)
			{
				stream.Position = 0L;
			}
			stringBuilder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ExportToStream(LocalReport report, Orientation Orientation, string InvoiceType)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append("<DeviceInfo>");
			stringBuilder2.Append(" <OutputFormat>EMF</OutputFormat>");
			if (Orientation == Orientation.Portrait)
			{
				stringBuilder2.Append(" <PageWidth>4in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>10in</PageHeight>");
			}
			stringBuilder2.Append(" <MarginTop>0in</MarginTop>");
			stringBuilder2.Append(" <MarginLeft>0in</MarginLeft>");
			stringBuilder2.Append(" <MarginRight>0in</MarginRight>");
			stringBuilder2.Append(" <MarginBottom>0in</MarginBottom>");
			stringBuilder2.Append("</DeviceInfo>");
			stringBuilder2 = null;
			Warning[] warnings = null;
			report.Render("Image", stringBuilder.ToString(), CreateStream, out warnings);
			foreach (Stream stream in streamList)
			{
				stream.Position = 0L;
			}
			stringBuilder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintPage(object sender, PrintPageEventArgs ev)
	{
		checked
		{
			using Metafile image = new Metafile(streamList[currentPageIndex]);
			currentPageIndex++;
			ev.Graphics.DrawImage(image, ev.PageBounds);
			ev.HasMorePages = currentPageIndex < streamList.Count;
		}
	}

	public void Print1(LocalReport report, Orientation Orientation, int Copies = 1, string PrinterName = "")
	{
		streamList = new List<Stream>();
		if (report.ReportPath.Contains("rptKitchenBill.rdlc"))
		{
			ExportToStream(report, Orientation, "Kitchen Invoice");
		}
		else
		{
			ExportToStream(report, Orientation);
		}
		if (streamList == null || streamList.Count <= 0 || 1 == 0)
		{
			return;
		}
		using PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += PrintPage;
		if (Orientation == Orientation.Portrait)
		{
			printDocument.DefaultPageSettings.Landscape = false;
		}
		else
		{
			printDocument.DefaultPageSettings.Landscape = true;
		}
		if (Operators.CompareString(InvoicePrinter.ToString(), string.Empty, TextCompare: false) != 0)
		{
			printDocument.PrinterSettings.PrinterName = Conversions.ToString(Interaction.IIf(Operators.CompareString(PrinterName, string.Empty, TextCompare: false) != 0, PrinterName, InvoicePrinter));
		}
		printDocument.PrinterSettings.Copies = checked((short)Copies);
		printDocument.Print();
	}

	private void Button20_Click_1(object sender, EventArgs e)
	{
		try
		{
			PrintReport2(1, 2, "Table 1");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button23_Click_1(object sender, EventArgs e)
	{
		try
		{
			PrintReport3(5, 2, "Table 5", 1, 1, 1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDataDeletion_Click(object sender, EventArgs e)
	{
	}

	private void Button47_Click(object sender, EventArgs e)
	{
		PhysicalAuditDAL physicalAuditDAL = new PhysicalAuditDAL();
		object obj = false;
		DateTime physicalAuditDate = Conversions.ToDate("2014-11-6");
		try
		{
			SqlTransaction trans = default(SqlTransaction);
			obj = physicalAuditDAL.PhysicalAudit(physicalAuditDate, 2, trans, ModUtlVariables.gObjUserInfo, ModUtlVariables.ExchangeRate);
			if (!Conversions.ToBoolean(obj))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Error Implementing Physical Audit");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Physical Audit  Date must be greater than last physical date (" + Conversions.ToString(physicalAuditDate.Date) + ")");
			ProjectData.ClearProjectError();
		}
	}

	private string GetJSONString2(DataTable Dt)
	{
		string[] array = new string[9];
		string text = string.Empty;
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				array[num] = Dt.Columns[num].Caption;
				text = text + "\"" + array[num] + "\" : \"" + array[num] + num + "¾\",";
				num++;
				num2 = num;
				num3 = 8;
			}
			while (num2 <= num3);
			text = text.Substring(0, text.Length - 1);
			string text2 = text;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"" + Dt.TableName + "\" : [{");
			int num4 = 0;
			int num5;
			do
			{
				text2 = text2.Replace(Dt.Columns[num4].ColumnName + num4 + "¾", Dt.Rows[0][num4].ToString());
				num4++;
				num5 = num4;
				num3 = 8;
			}
			while (num5 <= num3);
			stringBuilder.Append(text2 + ", LineItems : [{");
			string[] array2 = new string[14];
			string text3 = string.Empty;
			int num6 = 9;
			int num7;
			do
			{
				array2[num6] = Dt.Columns[num6].Caption;
				text3 = text3 + "\"" + array2[num6] + "\" : \"" + array2[num6] + num6 + "¾\",";
				num6++;
				num7 = num6;
				num3 = 13;
			}
			while (num7 <= num3);
			int num8 = Dt.Rows.Count - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				num3 = num8;
				if (num10 > num3)
				{
					break;
				}
				string empty = string.Empty;
				empty = text3.Substring(0, text3.Length - 1);
				string text4 = empty;
				int num11 = 9;
				int num12;
				do
				{
					text4 = text4.Replace(Dt.Columns[num11].ColumnName + num11 + "¾", Dt.Rows[num9][num11].ToString());
					num11++;
					num12 = num11;
					num3 = 13;
				}
				while (num12 <= num3);
				stringBuilder.Append(text4 + "},{");
				num9++;
			}
			stringBuilder = new StringBuilder(stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 2));
			stringBuilder.Append("]}]};");
			return stringBuilder.ToString();
		}
	}

	public List<double> GetProducts()
	{
		ProductDAL productDAL = new ProductDAL();
		List<double> list = new List<double>();
		DateTime? dtDateForRetailPrice = default(DateTime?);
		DataTable productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUList, dtDateForRetailPrice, ShopId);
		double num = 0.0;
		double num2 = 0.0;
		DataRow[] array = productHelpList.Select("[Product Item ID] = 8");
		if (array.Length > 0)
		{
			string text = array[0]["Product Code"].ToString();
			int num3 = Conversions.ToInteger(array[0]["Product Item ID"].ToString());
			num = Conversion.Val(array[0]["Price"].ToString());
			double num4 = Conversion.Val(array[0]["VAT"].ToString());
			string left = array[0]["VAT Type"].ToString();
			switch (Conversions.ToInteger(ShopDAL.GetShopConfigurationValue(ShopId, "PriceIncludesVAT")))
			{
			case 0:
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT", BackEnd: true);
				if (Conversions.ToBoolean(systemConfigurationValue))
				{
					if (Operators.CompareString(left, "Percentage", TextCompare: false) == 0)
					{
						num2 = num - num / (1.0 + num4 / 100.0);
						num -= num2;
						list.Add(num2);
						list.Add(num);
					}
					else if (Operators.CompareString(left, "Value", TextCompare: false) == 0)
					{
						num2 = num4;
						num -= num4;
						list.Add(num2);
						list.Add(num);
					}
				}
				break;
			}
			case 1:
				if (Operators.CompareString(left, "Percentage", TextCompare: false) == 0)
				{
					num2 = num - num / (1.0 + num4 / 100.0);
					num -= num2;
					list.Add(num2);
					list.Add(num);
				}
				else if (Operators.CompareString(left, "Value", TextCompare: false) == 0)
				{
					num2 = num4;
					num -= num4;
					list.Add(num2);
					list.Add(num);
				}
				break;
			case 2:
				if (Operators.CompareString(left, "Percentage", TextCompare: false) == 0)
				{
					num2 = num4 / 100.0 * num;
					list.Add(num2);
					list.Add(num);
				}
				else if (Operators.CompareString(left, "Value", TextCompare: false) == 0)
				{
					num2 = num4;
					list.Add(num2);
					list.Add(num);
				}
				break;
			}
		}
		return list;
	}

	private double CalculateShopBasedVAT(double price, double vat, double discount)
	{
		double num = price - discount;
		return num * 5.0 / 100.0;
	}

	private void Button49_Click(object sender, EventArgs e)
	{
		GetProducts();
	}

	private void Button50_Click(object sender, EventArgs e)
	{
		frmFindSSBErrors frmFindSSBErrors2 = new frmFindSSBErrors();
		frmFindSSBErrors2.Show();
	}

	private bool GetServiceVersion()
	{
		try
		{
			int num = 1002;
			if (!(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("ServiceVer").ToString()) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ServiceVer").ToString(), "", TextCompare: false) == 0) | (global::Utility.Utility.GetSystemConfigurationValue("ServiceVer").ToString() == null)))
			{
				int num2 = Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("ServiceVer").ToString());
				if (num2 == num)
				{
					return true;
				}
				if (num2 > num)
				{
					throw new Exception("Service Version not compatible/Update Service Release");
				}
				if (num2 < num)
				{
					throw new Exception("Service Version not compatible/Update Candela Release");
				}
				throw new Exception("Service Version not compatible");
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

	private void Button51_Click(object sender, EventArgs e)
	{
		GetServiceVersion();
	}

	private void btnRegisterTourCompany_Click(object sender, EventArgs e)
	{
		frmHelpDefNewTourCompany frmHelpDefNewTourCompany2 = new frmHelpDefNewTourCompany();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourCompany2, frmHelpDefNewTourCompany2.Name);
		frmHelpDefNewTourCompany2.ShowDialog();
	}

	private void btnRegisterTourLeader_Click(object sender, EventArgs e)
	{
		frmHelpDefNewTourLeader frmHelpDefNewTourLeader2 = new frmHelpDefNewTourLeader();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourLeader2, frmHelpDefNewTourLeader2.Name);
		frmHelpDefNewTourLeader2.ShowDialog();
	}

	private void btnRegisterTourGuide_Click(object sender, EventArgs e)
	{
		frmHelpDefNewTourGuide frmHelpDefNewTourGuide2 = new frmHelpDefNewTourGuide();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourGuide2, frmHelpDefNewTourGuide2.Name);
		frmHelpDefNewTourGuide2.ShowDialog();
	}

	private void btnRegisterTourDriver_Click(object sender, EventArgs e)
	{
		frmHelpDefNewTourDriver frmHelpDefNewTourDriver2 = new frmHelpDefNewTourDriver();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourDriver2, frmHelpDefNewTourDriver2.Name);
		frmHelpDefNewTourDriver2.ShowDialog();
	}

	private void btnRegisterTourTransport_Click(object sender, EventArgs e)
	{
		frmHelpDefNewTourTransport frmHelpDefNewTourTransport2 = new frmHelpDefNewTourTransport();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourTransport2, frmHelpDefNewTourTransport2.Name);
		frmHelpDefNewTourTransport2.ShowDialog();
	}

	private void btnR3Report_Click(object sender, EventArgs e)
	{
		frmFreeLancerPerformanceReport frmFreeLancerPerformanceReport2 = new frmFreeLancerPerformanceReport();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmFreeLancerPerformanceReport2, frmFreeLancerPerformanceReport2.Name);
		ShowForm(frmFreeLancerPerformanceReport2);
	}

	private void frmInstanceMenu_Load(object sender, EventArgs e)
	{
		mobjControlListForCompany = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourCompany");
		mobjControlListForTourLeader = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourLeader");
		mobjControlListForTourGuide = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourguide");
		mobjControlListForTourDriver = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefBusDriver");
		mobjControlListForR3Report = ModUtlGlobalFunctions.GetFormSecurityControls("frmFreeLancerPerformanceReport");
		mobjControlListForTourTransport = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefRegisterTransport");
		if (mobjControlListForCompany["btnSave"] == null)
		{
			btnRegisterTourCompany.Enabled = false;
		}
		else
		{
			btnRegisterTourCompany.Enabled = true;
		}
		if (mobjControlListForTourLeader["btnSave"] == null)
		{
			btnRegisterTourLeader.Enabled = false;
		}
		else
		{
			btnRegisterTourLeader.Enabled = true;
		}
		if (mobjControlListForTourGuide["btnSave"] == null)
		{
			btnRegisterTourGuide.Enabled = false;
		}
		else
		{
			btnRegisterTourGuide.Enabled = true;
		}
		if (mobjControlListForTourDriver["btnSave"] == null)
		{
			btnRegisterTourDriver.Enabled = false;
		}
		else
		{
			btnRegisterTourDriver.Enabled = true;
		}
		if (mobjControlListForR3Report["View"] == null)
		{
			btnR3Report.Enabled = false;
		}
		else
		{
			btnR3Report.Enabled = true;
		}
		if (mobjControlListForTourTransport["btnSave"] == null)
		{
			btnRegisterTourTransport.Enabled = false;
		}
		else
		{
			btnRegisterTourTransport.Enabled = true;
		}
	}

	private void Button52_Click(object sender, EventArgs e)
	{
		try
		{
			frmVideoHelp frmVideoHelp2 = new frmVideoHelp();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmVideoHelp2, frmVideoHelp2.Name);
			frmVideoHelp2.ShowInTaskbar = false;
			frmVideoHelp2.ShowDialog();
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
