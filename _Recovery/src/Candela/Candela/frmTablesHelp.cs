using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
public class frmTablesHelp : Form, IGeneral
{
	private enum EnumOrderType
	{
		TakeOrder,
		Reservation
	}

	private enum EnumButtonCaption
	{
		Reserve,
		UnReserve
	}

	private enum EnumTableStatus
	{
		Vacant,
		Reserved,
		Billing,
		Busy,
		Total,
		KOT,
		Served,
		Prepared
	}

	private enum EnumGridRecords
	{
		ReserveId,
		PersonName,
		PhoneMobile,
		ReserveStartTime,
		ReserveEndTime,
		NoOfPersons,
		AdvancePayment,
		Remarks
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tmrRefreshTables")]
	private Timer _tmrRefreshTables;

	[AccessedThroughProperty("bgwRefreshTables")]
	private BackgroundWorker _bgwRefreshTables;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("groupBox1")]
	private GroupBox _groupBox1;

	[AccessedThroughProperty("panelTablesSummary")]
	private Panel _panelTablesSummary;

	[AccessedThroughProperty("Panel12")]
	private Panel _Panel12;

	[AccessedThroughProperty("lblTotalSummary")]
	private Label _lblTotalSummary;

	[AccessedThroughProperty("Panel11")]
	private Panel _Panel11;

	[AccessedThroughProperty("lblHallSummary")]
	private Label _lblHallSummary;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("lblTableBusy")]
	private Label _lblTableBusy;

	[AccessedThroughProperty("lblTableBusyTotal")]
	private Label _lblTableBusyTotal;

	[AccessedThroughProperty("Panel8")]
	private Panel _Panel8;

	[AccessedThroughProperty("lblTableBiling")]
	private Label _lblTableBiling;

	[AccessedThroughProperty("lblTableBilingTotal")]
	private Label _lblTableBilingTotal;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("lblTableResrvd")]
	private Label _lblTableResrvd;

	[AccessedThroughProperty("lblTableResrvdTotal")]
	private Label _lblTableResrvdTotal;

	[AccessedThroughProperty("Panel10")]
	private Panel _Panel10;

	[AccessedThroughProperty("lblTableVacant")]
	private Label _lblTableVacant;

	[AccessedThroughProperty("lblTableVacantTotal")]
	private Label _lblTableVacantTotal;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("lblBusy")]
	private Label _lblBusy;

	[AccessedThroughProperty("lblBusyTotal")]
	private Label _lblBusyTotal;

	[AccessedThroughProperty("Panel6")]
	private Panel _Panel6;

	[AccessedThroughProperty("lblBilling")]
	private Label _lblBilling;

	[AccessedThroughProperty("lblBillingCount")]
	private Label _lblBillingCount;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("lblReserve")]
	private Label _lblReserve;

	[AccessedThroughProperty("lblReserveTotal")]
	private Label _lblReserveTotal;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("lblVacant")]
	private Label _lblVacant;

	[AccessedThroughProperty("lblVacantTotal")]
	private Label _lblVacantTotal;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("PanelReservation")]
	private Panel _PanelReservation;

	[AccessedThroughProperty("grdReservations")]
	private GridEX _grdReservations;

	[AccessedThroughProperty("lblHalls")]
	private Label _lblHalls;

	[AccessedThroughProperty("lstVacantTables")]
	private ListBox _lstVacantTables;

	[AccessedThroughProperty("btnSwapTables")]
	private Button _btnSwapTables;

	[AccessedThroughProperty("lblBusyTables")]
	private Label _lblBusyTables;

	[AccessedThroughProperty("lblCombine")]
	private LinkLabel _lblCombine;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("lblSelectedTables")]
	private Label _lblSelectedTables;

	[AccessedThroughProperty("lstSelectedTables")]
	private ListBox _lstSelectedTables;

	[AccessedThroughProperty("lblAvailableTables")]
	private Label _lblAvailableTables;

	[AccessedThroughProperty("lstAvailableTables")]
	private ListBox _lstAvailableTables;

	[AccessedThroughProperty("btnOKRes")]
	private Button _btnOKRes;

	[AccessedThroughProperty("btnCancelRes")]
	private Button _btnCancelRes;

	[AccessedThroughProperty("lblWaiter")]
	private Label _lblWaiter;

	[AccessedThroughProperty("panelOrderInfo")]
	private Panel _panelOrderInfo;

	[AccessedThroughProperty("LstHalls")]
	private ListBox _LstHalls;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("txtNoOfPersons")]
	private TextBox _txtNoOfPersons;

	[AccessedThroughProperty("lblNoOfPerson")]
	private Label _lblNoOfPerson;

	[AccessedThroughProperty("panelOrderType")]
	private Panel _panelOrderType;

	[AccessedThroughProperty("lblReservations")]
	private LinkLabel _lblReservations;

	[AccessedThroughProperty("rdbSwapTables")]
	private RadioButton _rdbSwapTables;

	[AccessedThroughProperty("optReserve")]
	private RadioButton _optReserve;

	[AccessedThroughProperty("optTakeOrder")]
	private RadioButton _optTakeOrder;

	[AccessedThroughProperty("lstWaiters")]
	private ListBox _lstWaiters;

	[AccessedThroughProperty("lstvwTables")]
	private ListView _lstvwTables;

	[AccessedThroughProperty("grpFloorSelection")]
	private GroupBox _grpFloorSelection;

	[AccessedThroughProperty("panel1")]
	private Panel _panel1;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("TablesInfoPnl")]
	private Panel _TablesInfoPnl;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("HallInfoPnl")]
	private Panel _HallInfoPnl;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BtnTablePrevious")]
	private Button _BtnTablePrevious;

	[AccessedThroughProperty("BtnTableNext")]
	private Button _BtnTableNext;

	private Process OSK;

	private DataTable dtAvailableTables;

	private DataTable dtSelectedTables;

	private int ReserveId;

	private NameValueCollection mobjControlList;

	private string currentFocus;

	public bool ViewCombineTbls;

	private string _TableStatus;

	private SaleAndReturn mobjModel;

	private string _TableDesc;

	public string _IstableVacant;

	public int _TableId;

	private int _TableOrderType;

	private int _TableNoOfPersons;

	private string _TableCustomerName;

	private int _TableSalePersonId;

	private string _TableSalePersonName;

	private int _TableFloorId;

	private string _AdditionalTables;

	private int _ParentForm;

	public int CurrentPageNo;

	public int TotalTablesCount;

	public System.Drawing.Size WinScreenSize;

	public int PageSizeForTable;

	internal virtual Timer tmrRefreshTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrRefreshTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrRefreshTables_Tick;
			if (_tmrRefreshTables != null)
			{
				_tmrRefreshTables.Tick -= value2;
			}
			_tmrRefreshTables = value;
			if (_tmrRefreshTables != null)
			{
				_tmrRefreshTables.Tick += value2;
			}
		}
	}

	internal virtual BackgroundWorker bgwRefreshTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwRefreshTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_bgwRefreshTables = value;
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

	private GroupBox groupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _groupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = groupBox1_Paint;
			if (_groupBox1 != null)
			{
				_groupBox1.Paint -= value2;
			}
			_groupBox1 = value;
			if (_groupBox1 != null)
			{
				_groupBox1.Paint += value2;
			}
		}
	}

	internal virtual Panel panelTablesSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _panelTablesSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_panelTablesSummary = value;
		}
	}

	internal virtual Panel Panel12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel12 = value;
		}
	}

	internal virtual Label lblTotalSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalSummary = value;
		}
	}

	internal virtual Panel Panel11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel11 = value;
		}
	}

	internal virtual Label lblHallSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHallSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHallSummary = value;
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual Label lblTableBusy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableBusy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableBusy = value;
		}
	}

	internal virtual Label lblTableBusyTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableBusyTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableBusyTotal = value;
		}
	}

	internal virtual Panel Panel8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel8 = value;
		}
	}

	internal virtual Label lblTableBiling
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableBiling;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableBiling = value;
		}
	}

	internal virtual Label lblTableBilingTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableBilingTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableBilingTotal = value;
		}
	}

	internal virtual Panel Panel9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel9 = value;
		}
	}

	internal virtual Label lblTableResrvd
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableResrvd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableResrvd = value;
		}
	}

	internal virtual Label lblTableResrvdTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableResrvdTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableResrvdTotal = value;
		}
	}

	internal virtual Panel Panel10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel10 = value;
		}
	}

	internal virtual Label lblTableVacant
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableVacant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableVacant = value;
		}
	}

	internal virtual Label lblTableVacantTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTableVacantTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTableVacantTotal = value;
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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual Label lblBusy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBusy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBusy = value;
		}
	}

	internal virtual Label lblBusyTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBusyTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBusyTotal = value;
		}
	}

	internal virtual Panel Panel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel6 = value;
		}
	}

	internal virtual Label lblBilling
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBilling;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBilling = value;
		}
	}

	internal virtual Label lblBillingCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBillingCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBillingCount = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual Label lblReserve
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReserve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReserve = value;
		}
	}

	internal virtual Label lblReserveTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReserveTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReserveTotal = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Label lblVacant
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVacant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVacant = value;
		}
	}

	internal virtual Label lblVacantTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVacantTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVacantTotal = value;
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

	internal virtual Panel PanelReservation
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelReservation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelReservation = value;
		}
	}

	internal virtual GridEX grdReservations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdReservations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdReservations_DoubleClick;
			if (_grdReservations != null)
			{
				_grdReservations.DoubleClick -= value2;
			}
			_grdReservations = value;
			if (_grdReservations != null)
			{
				_grdReservations.DoubleClick += value2;
			}
		}
	}

	internal virtual Label lblHalls
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHalls;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHalls = value;
		}
	}

	internal virtual ListBox lstVacantTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstVacantTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstVacantTables = value;
		}
	}

	internal virtual Button btnSwapTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSwapTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSwapTables_Click;
			if (_btnSwapTables != null)
			{
				_btnSwapTables.Click -= value2;
			}
			_btnSwapTables = value;
			if (_btnSwapTables != null)
			{
				_btnSwapTables.Click += value2;
			}
		}
	}

	internal virtual Label lblBusyTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBusyTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBusyTables = value;
		}
	}

	internal virtual LinkLabel lblCombine
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCombine;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblCombine_LinkClicked;
			if (_lblCombine != null)
			{
				_lblCombine.LinkClicked -= value2;
			}
			_lblCombine = value;
			if (_lblCombine != null)
			{
				_lblCombine.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnRemove
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRemove_Click;
			if (_btnRemove != null)
			{
				_btnRemove.Click -= value2;
			}
			_btnRemove = value;
			if (_btnRemove != null)
			{
				_btnRemove.Click += value2;
			}
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual Label lblSelectedTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedTables = value;
		}
	}

	internal virtual ListBox lstSelectedTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSelectedTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSelectedTables = value;
		}
	}

	internal virtual Label lblAvailableTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAvailableTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAvailableTables = value;
		}
	}

	internal virtual ListBox lstAvailableTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAvailableTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAvailableTables = value;
		}
	}

	internal virtual Button btnOKRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOKRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOKRes_Click;
			if (_btnOKRes != null)
			{
				_btnOKRes.Click -= value2;
			}
			_btnOKRes = value;
			if (_btnOKRes != null)
			{
				_btnOKRes.Click += value2;
			}
		}
	}

	internal virtual Button btnCancelRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelRes_Click;
			if (_btnCancelRes != null)
			{
				_btnCancelRes.Click -= value2;
			}
			_btnCancelRes = value;
			if (_btnCancelRes != null)
			{
				_btnCancelRes.Click += value2;
			}
		}
	}

	internal virtual Label lblWaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWaiter = value;
		}
	}

	internal virtual Panel panelOrderInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _panelOrderInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_panelOrderInfo = value;
		}
	}

	internal virtual ListBox LstHalls
	{
		[DebuggerNonUserCode]
		get
		{
			return _LstHalls;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstHalls_SelectedIndexChanged;
			if (_LstHalls != null)
			{
				_LstHalls.SelectedIndexChanged -= value2;
			}
			_LstHalls = value;
			if (_LstHalls != null)
			{
				_LstHalls.SelectedIndexChanged += value2;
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
			EventHandler value2 = txtName_GotFocus;
			if (_txtName != null)
			{
				_txtName.GotFocus -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.GotFocus += value2;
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

	internal virtual TextBox txtNoOfPersons
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfPersons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtNoOfPersons_GotFocus;
			EventHandler value3 = txtNoOfPersons_TextChanged;
			if (_txtNoOfPersons != null)
			{
				_txtNoOfPersons.GotFocus -= value2;
				_txtNoOfPersons.TextChanged -= value3;
			}
			_txtNoOfPersons = value;
			if (_txtNoOfPersons != null)
			{
				_txtNoOfPersons.GotFocus += value2;
				_txtNoOfPersons.TextChanged += value3;
			}
		}
	}

	internal virtual Label lblNoOfPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoOfPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoOfPerson = value;
		}
	}

	internal virtual Panel panelOrderType
	{
		[DebuggerNonUserCode]
		get
		{
			return _panelOrderType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_panelOrderType = value;
		}
	}

	internal virtual LinkLabel lblReservations
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReservations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReserved_Click;
			if (_lblReservations != null)
			{
				_lblReservations.Click -= value2;
			}
			_lblReservations = value;
			if (_lblReservations != null)
			{
				_lblReservations.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdbSwapTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbSwapTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbSwapTables_CheckedChanged;
			if (_rdbSwapTables != null)
			{
				_rdbSwapTables.CheckedChanged -= value2;
			}
			_rdbSwapTables = value;
			if (_rdbSwapTables != null)
			{
				_rdbSwapTables.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optReserve
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReserve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbSwapTables_CheckedChanged;
			if (_optReserve != null)
			{
				_optReserve.CheckedChanged -= value2;
			}
			_optReserve = value;
			if (_optReserve != null)
			{
				_optReserve.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optTakeOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _optTakeOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbSwapTables_CheckedChanged;
			if (_optTakeOrder != null)
			{
				_optTakeOrder.CheckedChanged -= value2;
			}
			_optTakeOrder = value;
			if (_optTakeOrder != null)
			{
				_optTakeOrder.CheckedChanged += value2;
			}
		}
	}

	internal virtual ListBox lstWaiters
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstWaiters;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstWaiters = value;
		}
	}

	private ListView lstvwTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstvwTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstvwTables = value;
		}
	}

	private GroupBox grpFloorSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFloorSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = grpFloorSelection_Paint;
			if (_grpFloorSelection != null)
			{
				_grpFloorSelection.Paint -= value2;
			}
			_grpFloorSelection = value;
			if (_grpFloorSelection != null)
			{
				_grpFloorSelection.Paint += value2;
			}
		}
	}

	private Panel panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_panel1 = value;
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual Panel TablesInfoPnl
	{
		[DebuggerNonUserCode]
		get
		{
			return _TablesInfoPnl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TablesInfoPnl = value;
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

	internal virtual Panel HallInfoPnl
	{
		[DebuggerNonUserCode]
		get
		{
			return _HallInfoPnl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HallInfoPnl = value;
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

	internal virtual Button BtnTablePrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnTablePrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnTablePrevious_Click;
			if (_BtnTablePrevious != null)
			{
				_BtnTablePrevious.Click -= value2;
			}
			_BtnTablePrevious = value;
			if (_BtnTablePrevious != null)
			{
				_BtnTablePrevious.Click += value2;
			}
		}
	}

	internal virtual Button BtnTableNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnTableNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnTableNext_Click;
			if (_BtnTableNext != null)
			{
				_BtnTableNext.Click -= value2;
			}
			_BtnTableNext = value;
			if (_BtnTableNext != null)
			{
				_BtnTableNext.Click += value2;
			}
		}
	}

	public string TableStatus
	{
		get
		{
			return _TableStatus;
		}
		set
		{
			_TableStatus = value;
		}
	}

	public string TableDesc
	{
		get
		{
			return _TableDesc;
		}
		set
		{
			_TableDesc = value;
		}
	}

	public string IstableVacant
	{
		get
		{
			return _IstableVacant;
		}
		set
		{
			_IstableVacant = value;
		}
	}

	public int TableId
	{
		get
		{
			return _TableId;
		}
		set
		{
			_TableId = value;
		}
	}

	public int TableOrderType
	{
		get
		{
			return _TableOrderType;
		}
		set
		{
			_TableOrderType = value;
		}
	}

	public int TableNoOfPersons
	{
		get
		{
			return _TableNoOfPersons;
		}
		set
		{
			_TableNoOfPersons = value;
		}
	}

	public string TableCustomerName
	{
		get
		{
			return _TableCustomerName;
		}
		set
		{
			_TableCustomerName = value;
		}
	}

	public int TableSalePersonId
	{
		get
		{
			return _TableSalePersonId;
		}
		set
		{
			_TableSalePersonId = value;
		}
	}

	public string TableSalePersonName
	{
		get
		{
			return _TableSalePersonName;
		}
		set
		{
			_TableSalePersonName = value;
		}
	}

	public int TableFloorId
	{
		get
		{
			return _TableFloorId;
		}
		set
		{
			_TableFloorId = value;
		}
	}

	public string AdditionalTables
	{
		get
		{
			return _AdditionalTables;
		}
		set
		{
			_AdditionalTables = value;
		}
	}

	public new int ParentForm
	{
		get
		{
			return _ParentForm;
		}
		set
		{
			_ParentForm = value;
		}
	}

	public frmTablesHelp()
	{
		base.Load += frmTablesHelp_Load;
		base.Click += frmTablesHelp_Click;
		base.FormClosing += frmTablesHelp_FormClosing;
		base.KeyDown += frmTablesHelp_KeyDown;
		__ENCAddToList(this);
		dtAvailableTables = new DataTable();
		dtSelectedTables = new DataTable();
		ReserveId = 0;
		ViewCombineTbls = false;
		_TableStatus = "";
		_TableDesc = "";
		_IstableVacant = "";
		_TableId = 0;
		_TableFloorId = -1;
		_ParentForm = 1;
		CurrentPageNo = 0;
		TotalTablesCount = 0;
		PageSizeForTable = 0;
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
		this.tmrRefreshTables = new System.Windows.Forms.Timer(this.components);
		this.bgwRefreshTables = new System.ComponentModel.BackgroundWorker();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.btnOSK = new System.Windows.Forms.Button();
		this.BtnTablePrevious = new System.Windows.Forms.Button();
		this.BtnTableNext = new System.Windows.Forms.Button();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.panelTablesSummary = new System.Windows.Forms.Panel();
		this.Panel12 = new System.Windows.Forms.Panel();
		this.lblTotalSummary = new System.Windows.Forms.Label();
		this.Panel11 = new System.Windows.Forms.Panel();
		this.lblHallSummary = new System.Windows.Forms.Label();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.lblTableBusy = new System.Windows.Forms.Label();
		this.lblTableBusyTotal = new System.Windows.Forms.Label();
		this.Panel8 = new System.Windows.Forms.Panel();
		this.lblTableBiling = new System.Windows.Forms.Label();
		this.lblTableBilingTotal = new System.Windows.Forms.Label();
		this.Panel9 = new System.Windows.Forms.Panel();
		this.lblTableResrvd = new System.Windows.Forms.Label();
		this.lblTableResrvdTotal = new System.Windows.Forms.Label();
		this.Panel10 = new System.Windows.Forms.Panel();
		this.lblTableVacant = new System.Windows.Forms.Label();
		this.lblTableVacantTotal = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.lblBusy = new System.Windows.Forms.Label();
		this.lblBusyTotal = new System.Windows.Forms.Label();
		this.Panel6 = new System.Windows.Forms.Panel();
		this.lblBilling = new System.Windows.Forms.Label();
		this.lblBillingCount = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.lblReserve = new System.Windows.Forms.Label();
		this.lblReserveTotal = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.lblVacant = new System.Windows.Forms.Label();
		this.lblVacantTotal = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.HallInfoPnl = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.PanelReservation = new System.Windows.Forms.Panel();
		this.grdReservations = new Janus.Windows.GridEX.GridEX();
		this.lblHalls = new System.Windows.Forms.Label();
		this.lstVacantTables = new System.Windows.Forms.ListBox();
		this.btnSwapTables = new System.Windows.Forms.Button();
		this.lblBusyTables = new System.Windows.Forms.Label();
		this.lblCombine = new System.Windows.Forms.LinkLabel();
		this.btnRemove = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lblSelectedTables = new System.Windows.Forms.Label();
		this.lstSelectedTables = new System.Windows.Forms.ListBox();
		this.lblAvailableTables = new System.Windows.Forms.Label();
		this.lstAvailableTables = new System.Windows.Forms.ListBox();
		this.btnOKRes = new System.Windows.Forms.Button();
		this.btnCancelRes = new System.Windows.Forms.Button();
		this.lblWaiter = new System.Windows.Forms.Label();
		this.panelOrderInfo = new System.Windows.Forms.Panel();
		this.LstHalls = new System.Windows.Forms.ListBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.txtNoOfPersons = new System.Windows.Forms.TextBox();
		this.lblNoOfPerson = new System.Windows.Forms.Label();
		this.panelOrderType = new System.Windows.Forms.Panel();
		this.lblReservations = new System.Windows.Forms.LinkLabel();
		this.rdbSwapTables = new System.Windows.Forms.RadioButton();
		this.optReserve = new System.Windows.Forms.RadioButton();
		this.optTakeOrder = new System.Windows.Forms.RadioButton();
		this.lstWaiters = new System.Windows.Forms.ListBox();
		this.TablesInfoPnl = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.lstvwTables = new System.Windows.Forms.ListView();
		this.grpFloorSelection = new System.Windows.Forms.GroupBox();
		this.panel1 = new System.Windows.Forms.Panel();
		this.groupBox1.SuspendLayout();
		this.panelTablesSummary.SuspendLayout();
		this.Panel12.SuspendLayout();
		this.Panel11.SuspendLayout();
		this.Panel7.SuspendLayout();
		this.Panel8.SuspendLayout();
		this.Panel9.SuspendLayout();
		this.Panel10.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel6.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.HallInfoPnl.SuspendLayout();
		this.PanelReservation.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdReservations).BeginInit();
		this.panelOrderInfo.SuspendLayout();
		this.panelOrderType.SuspendLayout();
		this.TablesInfoPnl.SuspendLayout();
		this.grpFloorSelection.SuspendLayout();
		this.panel1.SuspendLayout();
		this.SuspendLayout();
		this.tmrRefreshTables.Interval = 1000;
		this.bgwRefreshTables.WorkerReportsProgress = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnOSK;
		System.Drawing.Point location = new System.Drawing.Point(391, 5);
		button.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button2 = this.btnOSK;
		System.Drawing.Size size = new System.Drawing.Size(46, 42);
		button2.Size = size;
		this.btnOSK.TabIndex = 24;
		this.ToolTip1.SetToolTip(this.btnOSK, "Display On-Screen Keyboard");
		this.btnOSK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnTablePrevious = this.BtnTablePrevious;
		location = new System.Drawing.Point(809, 10);
		btnTablePrevious.Location = location;
		this.BtnTablePrevious.Name = "BtnTablePrevious";
		System.Windows.Forms.Button btnTablePrevious2 = this.BtnTablePrevious;
		size = new System.Drawing.Size(30, 35);
		btnTablePrevious2.Size = size;
		this.BtnTablePrevious.TabIndex = 1;
		this.BtnTablePrevious.Tag = "BtnTablePagination";
		this.BtnTablePrevious.Text = "<";
		this.ToolTip1.SetToolTip(this.BtnTablePrevious, "Previous Table");
		this.BtnTablePrevious.UseVisualStyleBackColor = true;
		this.BtnTablePrevious.Visible = false;
		this.BtnTableNext.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Button btnTableNext = this.BtnTableNext;
		location = new System.Drawing.Point(842, 10);
		btnTableNext.Location = location;
		this.BtnTableNext.Name = "BtnTableNext";
		System.Windows.Forms.Button btnTableNext2 = this.BtnTableNext;
		size = new System.Drawing.Size(30, 35);
		btnTableNext2.Size = size;
		this.BtnTableNext.TabIndex = 0;
		this.BtnTableNext.Tag = "BtnTablePagination";
		this.BtnTableNext.Text = ">";
		this.ToolTip1.SetToolTip(this.BtnTableNext, "Next Table");
		this.BtnTableNext.UseVisualStyleBackColor = false;
		this.BtnTableNext.Visible = false;
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.groupBox1.BackColor = System.Drawing.Color.White;
		this.groupBox1.Controls.Add(this.panelTablesSummary);
		this.groupBox1.Controls.Add(this.Panel2);
		this.groupBox1.Controls.Add(this.grpFloorSelection);
		System.Windows.Forms.GroupBox groupBox = this.groupBox1;
		location = new System.Drawing.Point(4, 2);
		groupBox.Location = location;
		this.groupBox1.Name = "groupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.groupBox1;
		size = new System.Drawing.Size(1018, 670);
		groupBox2.Size = size;
		this.groupBox1.TabIndex = 5;
		this.groupBox1.TabStop = false;
		this.panelTablesSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.panelTablesSummary.BackColor = System.Drawing.Color.White;
		this.panelTablesSummary.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panelTablesSummary.Controls.Add(this.Panel12);
		this.panelTablesSummary.Controls.Add(this.Panel11);
		this.panelTablesSummary.Controls.Add(this.Panel7);
		this.panelTablesSummary.Controls.Add(this.Panel8);
		this.panelTablesSummary.Controls.Add(this.Panel9);
		this.panelTablesSummary.Controls.Add(this.Panel10);
		this.panelTablesSummary.Controls.Add(this.btnExit);
		this.panelTablesSummary.Controls.Add(this.Panel5);
		this.panelTablesSummary.Controls.Add(this.Panel6);
		this.panelTablesSummary.Controls.Add(this.Panel4);
		this.panelTablesSummary.Controls.Add(this.Panel3);
		this.panelTablesSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Panel panel = this.panelTablesSummary;
		location = new System.Drawing.Point(885, 115);
		panel.Location = location;
		this.panelTablesSummary.Name = "panelTablesSummary";
		System.Windows.Forms.Panel panel2 = this.panelTablesSummary;
		size = new System.Drawing.Size(130, 541);
		panel2.Size = size;
		this.panelTablesSummary.TabIndex = 3;
		this.Panel12.BackColor = System.Drawing.Color.Bisque;
		this.Panel12.Controls.Add(this.lblTotalSummary);
		System.Windows.Forms.Panel panel3 = this.Panel12;
		location = new System.Drawing.Point(2, 3);
		panel3.Location = location;
		this.Panel12.Name = "Panel12";
		System.Windows.Forms.Panel panel4 = this.Panel12;
		size = new System.Drawing.Size(121, 23);
		panel4.Size = size;
		this.Panel12.TabIndex = 18;
		this.lblTotalSummary.AutoSize = true;
		this.lblTotalSummary.BackColor = System.Drawing.Color.Transparent;
		this.lblTotalSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTotalSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTotalSummary.ForeColor = System.Drawing.Color.Black;
		this.lblTotalSummary.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label = this.lblTotalSummary;
		location = new System.Drawing.Point(-1, 4);
		label.Location = location;
		this.lblTotalSummary.Name = "lblTotalSummary";
		System.Windows.Forms.Label label2 = this.lblTotalSummary;
		size = new System.Drawing.Size(112, 16);
		label2.Size = size;
		this.lblTotalSummary.TabIndex = 6;
		this.lblTotalSummary.Text = "Total Summary";
		this.Panel11.BackColor = System.Drawing.Color.Bisque;
		this.Panel11.Controls.Add(this.lblHallSummary);
		System.Windows.Forms.Panel panel5 = this.Panel11;
		location = new System.Drawing.Point(2, 313);
		panel5.Location = location;
		this.Panel11.Name = "Panel11";
		System.Windows.Forms.Panel panel6 = this.Panel11;
		size = new System.Drawing.Size(121, 23);
		panel6.Size = size;
		this.Panel11.TabIndex = 17;
		this.lblHallSummary.AutoSize = true;
		this.lblHallSummary.BackColor = System.Drawing.Color.Transparent;
		this.lblHallSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblHallSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblHallSummary.ForeColor = System.Drawing.Color.Black;
		this.lblHallSummary.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label3 = this.lblHallSummary;
		location = new System.Drawing.Point(8, 4);
		label3.Location = location;
		this.lblHallSummary.Name = "lblHallSummary";
		System.Windows.Forms.Label label4 = this.lblHallSummary;
		size = new System.Drawing.Size(104, 16);
		label4.Size = size;
		this.lblHallSummary.TabIndex = 6;
		this.lblHallSummary.Text = "Hall Summary";
		this.Panel7.BackColor = System.Drawing.Color.Bisque;
		this.Panel7.Controls.Add(this.lblTableBusy);
		this.Panel7.Controls.Add(this.lblTableBusyTotal);
		System.Windows.Forms.Panel panel7 = this.Panel7;
		location = new System.Drawing.Point(2, 429);
		panel7.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel8 = this.Panel7;
		size = new System.Drawing.Size(121, 23);
		panel8.Size = size;
		this.Panel7.TabIndex = 14;
		this.lblTableBusy.AutoSize = true;
		this.lblTableBusy.BackColor = System.Drawing.Color.Transparent;
		this.lblTableBusy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableBusy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableBusy.ForeColor = System.Drawing.Color.Red;
		this.lblTableBusy.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label5 = this.lblTableBusy;
		location = new System.Drawing.Point(8, 3);
		label5.Location = location;
		this.lblTableBusy.Name = "lblTableBusy";
		System.Windows.Forms.Label label6 = this.lblTableBusy;
		size = new System.Drawing.Size(46, 16);
		label6.Size = size;
		this.lblTableBusy.TabIndex = 0;
		this.lblTableBusy.Text = "Busy:";
		this.lblTableBusyTotal.AutoSize = true;
		this.lblTableBusyTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblTableBusyTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableBusyTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableBusyTotal.ForeColor = System.Drawing.Color.Red;
		this.lblTableBusyTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label7 = this.lblTableBusyTotal;
		location = new System.Drawing.Point(97, 3);
		label7.Location = location;
		this.lblTableBusyTotal.Name = "lblTableBusyTotal";
		System.Windows.Forms.Label label8 = this.lblTableBusyTotal;
		size = new System.Drawing.Size(16, 16);
		label8.Size = size;
		this.lblTableBusyTotal.TabIndex = 1;
		this.lblTableBusyTotal.Text = "0";
		this.lblTableBusyTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel8.BackColor = System.Drawing.Color.Bisque;
		this.Panel8.Controls.Add(this.lblTableBiling);
		this.Panel8.Controls.Add(this.lblTableBilingTotal);
		System.Windows.Forms.Panel panel9 = this.Panel8;
		location = new System.Drawing.Point(3, 400);
		panel9.Location = location;
		this.Panel8.Name = "Panel8";
		System.Windows.Forms.Panel panel10 = this.Panel8;
		size = new System.Drawing.Size(121, 23);
		panel10.Size = size;
		this.Panel8.TabIndex = 16;
		this.lblTableBiling.AccessibleRole = System.Windows.Forms.AccessibleRole.OutlineButton;
		this.lblTableBiling.AutoSize = true;
		this.lblTableBiling.BackColor = System.Drawing.Color.Transparent;
		this.lblTableBiling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableBiling.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableBiling.ForeColor = System.Drawing.Color.Orange;
		this.lblTableBiling.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label9 = this.lblTableBiling;
		location = new System.Drawing.Point(8, 4);
		label9.Location = location;
		this.lblTableBiling.Name = "lblTableBiling";
		System.Windows.Forms.Label label10 = this.lblTableBiling;
		size = new System.Drawing.Size(55, 16);
		label10.Size = size;
		this.lblTableBiling.TabIndex = 4;
		this.lblTableBiling.Text = "Billing:";
		this.lblTableBilingTotal.AutoSize = true;
		this.lblTableBilingTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblTableBilingTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableBilingTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableBilingTotal.ForeColor = System.Drawing.Color.Orange;
		this.lblTableBilingTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label11 = this.lblTableBilingTotal;
		location = new System.Drawing.Point(97, 4);
		label11.Location = location;
		this.lblTableBilingTotal.Name = "lblTableBilingTotal";
		System.Windows.Forms.Label label12 = this.lblTableBilingTotal;
		size = new System.Drawing.Size(16, 16);
		label12.Size = size;
		this.lblTableBilingTotal.TabIndex = 5;
		this.lblTableBilingTotal.Text = "0";
		this.lblTableBilingTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel9.BackColor = System.Drawing.Color.Bisque;
		this.Panel9.Controls.Add(this.lblTableResrvd);
		this.Panel9.Controls.Add(this.lblTableResrvdTotal);
		System.Windows.Forms.Panel panel11 = this.Panel9;
		location = new System.Drawing.Point(3, 371);
		panel11.Location = location;
		this.Panel9.Name = "Panel9";
		System.Windows.Forms.Panel panel12 = this.Panel9;
		size = new System.Drawing.Size(121, 23);
		panel12.Size = size;
		this.Panel9.TabIndex = 15;
		this.lblTableResrvd.AutoSize = true;
		this.lblTableResrvd.BackColor = System.Drawing.Color.Transparent;
		this.lblTableResrvd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableResrvd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableResrvd.ForeColor = System.Drawing.Color.Maroon;
		this.lblTableResrvd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label13 = this.lblTableResrvd;
		location = new System.Drawing.Point(8, 4);
		label13.Location = location;
		this.lblTableResrvd.Name = "lblTableResrvd";
		System.Windows.Forms.Label label14 = this.lblTableResrvd;
		size = new System.Drawing.Size(80, 16);
		label14.Size = size;
		this.lblTableResrvd.TabIndex = 2;
		this.lblTableResrvd.Text = "Reserved:";
		this.lblTableResrvdTotal.AutoSize = true;
		this.lblTableResrvdTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblTableResrvdTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableResrvdTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableResrvdTotal.ForeColor = System.Drawing.Color.Maroon;
		this.lblTableResrvdTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label15 = this.lblTableResrvdTotal;
		location = new System.Drawing.Point(97, 4);
		label15.Location = location;
		this.lblTableResrvdTotal.Name = "lblTableResrvdTotal";
		System.Windows.Forms.Label label16 = this.lblTableResrvdTotal;
		size = new System.Drawing.Size(16, 16);
		label16.Size = size;
		this.lblTableResrvdTotal.TabIndex = 3;
		this.lblTableResrvdTotal.Text = "0";
		this.lblTableResrvdTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel10.BackColor = System.Drawing.Color.Bisque;
		this.Panel10.Controls.Add(this.lblTableVacant);
		this.Panel10.Controls.Add(this.lblTableVacantTotal);
		System.Windows.Forms.Panel panel13 = this.Panel10;
		location = new System.Drawing.Point(2, 342);
		panel13.Location = location;
		this.Panel10.Name = "Panel10";
		System.Windows.Forms.Panel panel14 = this.Panel10;
		size = new System.Drawing.Size(121, 23);
		panel14.Size = size;
		this.Panel10.TabIndex = 13;
		this.lblTableVacant.AutoSize = true;
		this.lblTableVacant.BackColor = System.Drawing.Color.Transparent;
		this.lblTableVacant.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableVacant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableVacant.ForeColor = System.Drawing.Color.Green;
		this.lblTableVacant.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label17 = this.lblTableVacant;
		location = new System.Drawing.Point(8, 4);
		label17.Location = location;
		this.lblTableVacant.Name = "lblTableVacant";
		System.Windows.Forms.Label label18 = this.lblTableVacant;
		size = new System.Drawing.Size(60, 16);
		label18.Size = size;
		this.lblTableVacant.TabIndex = 6;
		this.lblTableVacant.Text = "Vacant:";
		this.lblTableVacantTotal.AutoSize = true;
		this.lblTableVacantTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblTableVacantTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblTableVacantTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblTableVacantTotal.ForeColor = System.Drawing.Color.Green;
		this.lblTableVacantTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label19 = this.lblTableVacantTotal;
		location = new System.Drawing.Point(97, 4);
		label19.Location = location;
		this.lblTableVacantTotal.Name = "lblTableVacantTotal";
		System.Windows.Forms.Label label20 = this.lblTableVacantTotal;
		size = new System.Drawing.Size(16, 16);
		label20.Size = size;
		this.lblTableVacantTotal.TabIndex = 7;
		this.lblTableVacantTotal.Text = "0";
		this.lblTableVacantTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnExit.BackColor = System.Drawing.Color.FromArgb(128, 64, 0);
		this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(128, 64, 0);
		this.btnExit.FlatAppearance.BorderSize = 0;
		this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnExit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(76, 486);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 12;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = false;
		this.Panel5.BackColor = System.Drawing.Color.Bisque;
		this.Panel5.Controls.Add(this.lblBusy);
		this.Panel5.Controls.Add(this.lblBusyTotal);
		System.Windows.Forms.Panel panel15 = this.Panel5;
		location = new System.Drawing.Point(2, 115);
		panel15.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel16 = this.Panel5;
		size = new System.Drawing.Size(121, 23);
		panel16.Size = size;
		this.Panel5.TabIndex = 11;
		this.lblBusy.AutoSize = true;
		this.lblBusy.BackColor = System.Drawing.Color.Transparent;
		this.lblBusy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblBusy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblBusy.ForeColor = System.Drawing.Color.Red;
		this.lblBusy.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label21 = this.lblBusy;
		location = new System.Drawing.Point(8, 3);
		label21.Location = location;
		this.lblBusy.Name = "lblBusy";
		System.Windows.Forms.Label label22 = this.lblBusy;
		size = new System.Drawing.Size(46, 16);
		label22.Size = size;
		this.lblBusy.TabIndex = 0;
		this.lblBusy.Text = "Busy:";
		this.lblBusyTotal.AutoSize = true;
		this.lblBusyTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblBusyTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblBusyTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblBusyTotal.ForeColor = System.Drawing.Color.Red;
		this.lblBusyTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label23 = this.lblBusyTotal;
		location = new System.Drawing.Point(97, 3);
		label23.Location = location;
		this.lblBusyTotal.Name = "lblBusyTotal";
		System.Windows.Forms.Label label24 = this.lblBusyTotal;
		size = new System.Drawing.Size(16, 16);
		label24.Size = size;
		this.lblBusyTotal.TabIndex = 1;
		this.lblBusyTotal.Text = "0";
		this.lblBusyTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel6.BackColor = System.Drawing.Color.Bisque;
		this.Panel6.Controls.Add(this.lblBilling);
		this.Panel6.Controls.Add(this.lblBillingCount);
		System.Windows.Forms.Panel panel17 = this.Panel6;
		location = new System.Drawing.Point(2, 87);
		panel17.Location = location;
		this.Panel6.Name = "Panel6";
		System.Windows.Forms.Panel panel18 = this.Panel6;
		size = new System.Drawing.Size(121, 23);
		panel18.Size = size;
		this.Panel6.TabIndex = 11;
		this.lblBilling.AutoSize = true;
		this.lblBilling.BackColor = System.Drawing.Color.Transparent;
		this.lblBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblBilling.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblBilling.ForeColor = System.Drawing.Color.Orange;
		this.lblBilling.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label25 = this.lblBilling;
		location = new System.Drawing.Point(8, 4);
		label25.Location = location;
		this.lblBilling.Name = "lblBilling";
		System.Windows.Forms.Label label26 = this.lblBilling;
		size = new System.Drawing.Size(55, 16);
		label26.Size = size;
		this.lblBilling.TabIndex = 4;
		this.lblBilling.Text = "Billing:";
		this.lblBillingCount.AutoSize = true;
		this.lblBillingCount.BackColor = System.Drawing.Color.Transparent;
		this.lblBillingCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblBillingCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblBillingCount.ForeColor = System.Drawing.Color.Orange;
		this.lblBillingCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label27 = this.lblBillingCount;
		location = new System.Drawing.Point(97, 4);
		label27.Location = location;
		this.lblBillingCount.Name = "lblBillingCount";
		System.Windows.Forms.Label label28 = this.lblBillingCount;
		size = new System.Drawing.Size(16, 16);
		label28.Size = size;
		this.lblBillingCount.TabIndex = 5;
		this.lblBillingCount.Text = "0";
		this.lblBillingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel4.BackColor = System.Drawing.Color.Bisque;
		this.Panel4.Controls.Add(this.lblReserve);
		this.Panel4.Controls.Add(this.lblReserveTotal);
		System.Windows.Forms.Panel panel19 = this.Panel4;
		location = new System.Drawing.Point(2, 59);
		panel19.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel20 = this.Panel4;
		size = new System.Drawing.Size(121, 23);
		panel20.Size = size;
		this.Panel4.TabIndex = 11;
		this.lblReserve.AutoSize = true;
		this.lblReserve.BackColor = System.Drawing.Color.Transparent;
		this.lblReserve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblReserve.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblReserve.ForeColor = System.Drawing.Color.Maroon;
		this.lblReserve.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label29 = this.lblReserve;
		location = new System.Drawing.Point(8, 4);
		label29.Location = location;
		this.lblReserve.Name = "lblReserve";
		System.Windows.Forms.Label label30 = this.lblReserve;
		size = new System.Drawing.Size(80, 16);
		label30.Size = size;
		this.lblReserve.TabIndex = 2;
		this.lblReserve.Text = "Reserved:";
		this.lblReserveTotal.AutoSize = true;
		this.lblReserveTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblReserveTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblReserveTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblReserveTotal.ForeColor = System.Drawing.Color.Maroon;
		this.lblReserveTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label31 = this.lblReserveTotal;
		location = new System.Drawing.Point(97, 4);
		label31.Location = location;
		this.lblReserveTotal.Name = "lblReserveTotal";
		System.Windows.Forms.Label label32 = this.lblReserveTotal;
		size = new System.Drawing.Size(16, 16);
		label32.Size = size;
		this.lblReserveTotal.TabIndex = 3;
		this.lblReserveTotal.Text = "0";
		this.lblReserveTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel3.BackColor = System.Drawing.Color.Bisque;
		this.Panel3.Controls.Add(this.lblVacant);
		this.Panel3.Controls.Add(this.lblVacantTotal);
		System.Windows.Forms.Panel panel21 = this.Panel3;
		location = new System.Drawing.Point(2, 31);
		panel21.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel22 = this.Panel3;
		size = new System.Drawing.Size(121, 23);
		panel22.Size = size;
		this.Panel3.TabIndex = 10;
		this.lblVacant.AutoSize = true;
		this.lblVacant.BackColor = System.Drawing.Color.Transparent;
		this.lblVacant.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblVacant.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblVacant.ForeColor = System.Drawing.Color.Green;
		this.lblVacant.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label33 = this.lblVacant;
		location = new System.Drawing.Point(8, 4);
		label33.Location = location;
		this.lblVacant.Name = "lblVacant";
		System.Windows.Forms.Label label34 = this.lblVacant;
		size = new System.Drawing.Size(60, 16);
		label34.Size = size;
		this.lblVacant.TabIndex = 6;
		this.lblVacant.Text = "Vacant:";
		this.lblVacantTotal.AutoSize = true;
		this.lblVacantTotal.BackColor = System.Drawing.Color.Transparent;
		this.lblVacantTotal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lblVacantTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.lblVacantTotal.ForeColor = System.Drawing.Color.Green;
		this.lblVacantTotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label35 = this.lblVacantTotal;
		location = new System.Drawing.Point(97, 4);
		label35.Location = location;
		this.lblVacantTotal.Name = "lblVacantTotal";
		System.Windows.Forms.Label label36 = this.lblVacantTotal;
		size = new System.Drawing.Size(16, 16);
		label36.Size = size;
		this.lblVacantTotal.TabIndex = 7;
		this.lblVacantTotal.Text = "0";
		this.lblVacantTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.AutoScroll = true;
		this.Panel2.Controls.Add(this.HallInfoPnl);
		this.Panel2.Controls.Add(this.PanelReservation);
		this.Panel2.Controls.Add(this.TablesInfoPnl);
		this.Panel2.Controls.Add(this.lstvwTables);
		System.Windows.Forms.Panel panel23 = this.Panel2;
		location = new System.Drawing.Point(6, 115);
		panel23.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel24 = this.Panel2;
		size = new System.Drawing.Size(876, 541);
		panel24.Size = size;
		this.Panel2.TabIndex = 2;
		this.HallInfoPnl.Controls.Add(this.Label2);
		System.Windows.Forms.Panel hallInfoPnl = this.HallInfoPnl;
		location = new System.Drawing.Point(556, 135);
		hallInfoPnl.Location = location;
		this.HallInfoPnl.Name = "HallInfoPnl";
		System.Windows.Forms.Panel hallInfoPnl2 = this.HallInfoPnl;
		size = new System.Drawing.Size(299, 98);
		hallInfoPnl2.Size = size;
		this.HallInfoPnl.TabIndex = 2;
		this.HallInfoPnl.Visible = false;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.Label2.ForeColor = System.Drawing.Color.Black;
		this.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(96, 6);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(104, 16);
		label38.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Hall Summary";
		this.PanelReservation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelReservation.BackColor = System.Drawing.Color.Silver;
		this.PanelReservation.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.PanelReservation.Controls.Add(this.grdReservations);
		this.PanelReservation.Controls.Add(this.lblHalls);
		this.PanelReservation.Controls.Add(this.lstVacantTables);
		this.PanelReservation.Controls.Add(this.btnSwapTables);
		this.PanelReservation.Controls.Add(this.lblBusyTables);
		this.PanelReservation.Controls.Add(this.lblCombine);
		this.PanelReservation.Controls.Add(this.btnRemove);
		this.PanelReservation.Controls.Add(this.btnAdd);
		this.PanelReservation.Controls.Add(this.lblSelectedTables);
		this.PanelReservation.Controls.Add(this.lstSelectedTables);
		this.PanelReservation.Controls.Add(this.lblAvailableTables);
		this.PanelReservation.Controls.Add(this.lstAvailableTables);
		this.PanelReservation.Controls.Add(this.btnOKRes);
		this.PanelReservation.Controls.Add(this.btnCancelRes);
		this.PanelReservation.Controls.Add(this.lblWaiter);
		this.PanelReservation.Controls.Add(this.panelOrderInfo);
		this.PanelReservation.Controls.Add(this.panelOrderType);
		this.PanelReservation.Controls.Add(this.lstWaiters);
		System.Windows.Forms.Panel panelReservation = this.PanelReservation;
		location = new System.Drawing.Point(101, 8);
		panelReservation.Location = location;
		this.PanelReservation.Name = "PanelReservation";
		System.Windows.Forms.Panel panelReservation2 = this.PanelReservation;
		size = new System.Drawing.Size(322, 467);
		panelReservation2.Size = size;
		this.PanelReservation.TabIndex = 0;
		this.PanelReservation.Visible = false;
		this.grdReservations.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdReservations.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdReservations.EmptyRows = true;
		this.grdReservations.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdReservations.GroupByBoxVisible = false;
		this.grdReservations.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdReservations;
		location = new System.Drawing.Point(456, 7);
		gridEX.Location = location;
		this.grdReservations.Name = "grdReservations";
		this.grdReservations.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdReservations;
		size = new System.Drawing.Size(272, 280);
		gridEX2.Size = size;
		this.grdReservations.TabIndex = 13;
		this.grdReservations.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdReservations.Tag = "NotSearchScreen";
		this.grdReservations.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdReservations.View = Janus.Windows.GridEX.View.CardView;
		this.grdReservations.Visible = false;
		this.lblHalls.AutoSize = true;
		this.lblHalls.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label39 = this.lblHalls;
		location = new System.Drawing.Point(6, 69);
		label39.Location = location;
		this.lblHalls.Name = "lblHalls";
		System.Windows.Forms.Label label40 = this.lblHalls;
		size = new System.Drawing.Size(56, 13);
		label40.Size = size;
		this.lblHalls.TabIndex = 12;
		this.lblHalls.Text = "Hall Name";
		this.lstVacantTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstVacantTables;
		location = new System.Drawing.Point(244, 88);
		listBox.Location = location;
		this.lstVacantTables.Name = "lstVacantTables";
		System.Windows.Forms.ListBox listBox2 = this.lstVacantTables;
		size = new System.Drawing.Size(205, 160);
		listBox2.Size = size;
		this.lstVacantTables.TabIndex = 11;
		this.btnSwapTables.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button5 = this.btnSwapTables;
		location = new System.Drawing.Point(112, 247);
		button5.Location = location;
		this.btnSwapTables.Name = "btnSwapTables";
		System.Windows.Forms.Button button6 = this.btnSwapTables;
		size = new System.Drawing.Size(99, 40);
		button6.Size = size;
		this.btnSwapTables.TabIndex = 12;
		this.btnSwapTables.Text = "Swap Table";
		this.btnSwapTables.UseVisualStyleBackColor = true;
		this.lblBusyTables.AutoSize = true;
		this.lblBusyTables.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label41 = this.lblBusyTables;
		location = new System.Drawing.Point(245, 70);
		label41.Location = location;
		this.lblBusyTables.Name = "lblBusyTables";
		System.Windows.Forms.Label label42 = this.lblBusyTables;
		size = new System.Drawing.Size(65, 13);
		label42.Size = size;
		this.lblBusyTables.TabIndex = 11;
		this.lblBusyTables.Text = "Busy Tables";
		this.lblCombine.AutoSize = true;
		this.lblCombine.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold);
		this.lblCombine.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.LinkLabel linkLabel = this.lblCombine;
		location = new System.Drawing.Point(7, 266);
		linkLabel.Location = location;
		this.lblCombine.Name = "lblCombine";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblCombine;
		size = new System.Drawing.Size(137, 20);
		linkLabel2.Size = size;
		this.lblCombine.TabIndex = 10;
		this.lblCombine.TabStop = true;
		this.lblCombine.Text = "Combine Tables";
		this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold);
		this.btnRemove.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button7 = this.btnRemove;
		location = new System.Drawing.Point(195, 393);
		button7.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button8 = this.btnRemove;
		size = new System.Drawing.Size(59, 50);
		button8.Size = size;
		this.btnRemove.TabIndex = 9;
		this.btnRemove.Text = "<";
		this.btnRemove.UseVisualStyleBackColor = true;
		this.btnRemove.Visible = false;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold);
		this.btnAdd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button9 = this.btnAdd;
		location = new System.Drawing.Point(195, 338);
		button9.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button10 = this.btnAdd;
		size = new System.Drawing.Size(59, 50);
		button10.Size = size;
		this.btnAdd.TabIndex = 8;
		this.btnAdd.Text = ">";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.btnAdd.Visible = false;
		this.lblSelectedTables.AutoSize = true;
		this.lblSelectedTables.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label43 = this.lblSelectedTables;
		location = new System.Drawing.Point(255, 294);
		label43.Location = location;
		this.lblSelectedTables.Name = "lblSelectedTables";
		System.Windows.Forms.Label label44 = this.lblSelectedTables;
		size = new System.Drawing.Size(84, 13);
		label44.Size = size;
		this.lblSelectedTables.TabIndex = 7;
		this.lblSelectedTables.Text = "Selected Tables";
		this.lblSelectedTables.Visible = false;
		this.lstSelectedTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox3 = this.lstSelectedTables;
		location = new System.Drawing.Point(258, 310);
		listBox3.Location = location;
		this.lstSelectedTables.Name = "lstSelectedTables";
		System.Windows.Forms.ListBox listBox4 = this.lstSelectedTables;
		size = new System.Drawing.Size(189, 134);
		listBox4.Size = size;
		this.lstSelectedTables.TabIndex = 6;
		this.lstSelectedTables.Visible = false;
		this.lblAvailableTables.AutoSize = true;
		this.lblAvailableTables.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label45 = this.lblAvailableTables;
		location = new System.Drawing.Point(8, 294);
		label45.Location = location;
		this.lblAvailableTables.Name = "lblAvailableTables";
		System.Windows.Forms.Label label46 = this.lblAvailableTables;
		size = new System.Drawing.Size(85, 13);
		label46.Size = size;
		this.lblAvailableTables.TabIndex = 5;
		this.lblAvailableTables.Text = "Available Tables";
		this.lblAvailableTables.Visible = false;
		this.lstAvailableTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox5 = this.lstAvailableTables;
		location = new System.Drawing.Point(3, 310);
		listBox5.Location = location;
		this.lstAvailableTables.Name = "lstAvailableTables";
		System.Windows.Forms.ListBox listBox6 = this.lstAvailableTables;
		size = new System.Drawing.Size(189, 134);
		listBox6.Size = size;
		this.lstAvailableTables.TabIndex = 4;
		this.lstAvailableTables.Visible = false;
		this.btnOKRes.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button11 = this.btnOKRes;
		location = new System.Drawing.Point(9, 209);
		button11.Location = location;
		this.btnOKRes.Name = "btnOKRes";
		System.Windows.Forms.Button button12 = this.btnOKRes;
		size = new System.Drawing.Size(97, 41);
		button12.Size = size;
		this.btnOKRes.TabIndex = 3;
		this.btnOKRes.Text = "OK";
		this.btnOKRes.UseVisualStyleBackColor = true;
		this.btnCancelRes.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button13 = this.btnCancelRes;
		location = new System.Drawing.Point(134, 210);
		button13.Location = location;
		this.btnCancelRes.Name = "btnCancelRes";
		System.Windows.Forms.Button button14 = this.btnCancelRes;
		size = new System.Drawing.Size(99, 40);
		button14.Size = size;
		this.btnCancelRes.TabIndex = 4;
		this.btnCancelRes.Text = "Cancel";
		this.btnCancelRes.UseVisualStyleBackColor = true;
		this.lblWaiter.AutoSize = true;
		this.lblWaiter.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label47 = this.lblWaiter;
		location = new System.Drawing.Point(242, 72);
		label47.Location = location;
		this.lblWaiter.Name = "lblWaiter";
		System.Windows.Forms.Label label48 = this.lblWaiter;
		size = new System.Drawing.Size(64, 13);
		label48.Size = size;
		this.lblWaiter.TabIndex = 3;
		this.lblWaiter.Text = "Waiter's List";
		this.panelOrderInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panelOrderInfo.Controls.Add(this.LstHalls);
		this.panelOrderInfo.Controls.Add(this.txtName);
		this.panelOrderInfo.Controls.Add(this.lblName);
		this.panelOrderInfo.Controls.Add(this.txtNoOfPersons);
		this.panelOrderInfo.Controls.Add(this.lblNoOfPerson);
		System.Windows.Forms.Panel panel25 = this.panelOrderInfo;
		location = new System.Drawing.Point(4, 88);
		panel25.Location = location;
		this.panelOrderInfo.Name = "panelOrderInfo";
		System.Windows.Forms.Panel panel26 = this.panelOrderInfo;
		size = new System.Drawing.Size(234, 79);
		panel26.Size = size;
		this.panelOrderInfo.TabIndex = 2;
		this.LstHalls.FormattingEnabled = true;
		System.Windows.Forms.ListBox lstHalls = this.LstHalls;
		location = new System.Drawing.Point(-2, -1);
		lstHalls.Location = location;
		this.LstHalls.Name = "LstHalls";
		System.Windows.Forms.ListBox lstHalls2 = this.LstHalls;
		size = new System.Drawing.Size(205, 160);
		lstHalls2.Size = size;
		this.LstHalls.TabIndex = 13;
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(98, 39);
		textBox.Location = location;
		this.txtName.MaxLength = 100;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(129, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 1;
		this.lblName.AutoSize = true;
		this.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label49 = this.lblName;
		location = new System.Drawing.Point(2, 43);
		label49.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label50 = this.lblName;
		size = new System.Drawing.Size(38, 13);
		label50.Size = size;
		this.lblName.TabIndex = 2;
		this.lblName.Text = "Name:";
		System.Windows.Forms.TextBox textBox3 = this.txtNoOfPersons;
		location = new System.Drawing.Point(98, 6);
		textBox3.Location = location;
		this.txtNoOfPersons.MaxLength = 5;
		this.txtNoOfPersons.Name = "txtNoOfPersons";
		System.Windows.Forms.TextBox textBox4 = this.txtNoOfPersons;
		size = new System.Drawing.Size(129, 20);
		textBox4.Size = size;
		this.txtNoOfPersons.TabIndex = 0;
		this.lblNoOfPerson.AutoSize = true;
		this.lblNoOfPerson.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label51 = this.lblNoOfPerson;
		location = new System.Drawing.Point(0, 10);
		label51.Location = location;
		this.lblNoOfPerson.Name = "lblNoOfPerson";
		System.Windows.Forms.Label label52 = this.lblNoOfPerson;
		size = new System.Drawing.Size(80, 13);
		label52.Size = size;
		this.lblNoOfPerson.TabIndex = 0;
		this.lblNoOfPerson.Text = "No. of Persons:";
		this.panelOrderType.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panelOrderType.Controls.Add(this.btnOSK);
		this.panelOrderType.Controls.Add(this.lblReservations);
		this.panelOrderType.Controls.Add(this.rdbSwapTables);
		this.panelOrderType.Controls.Add(this.optReserve);
		this.panelOrderType.Controls.Add(this.optTakeOrder);
		this.panelOrderType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Panel panel27 = this.panelOrderType;
		location = new System.Drawing.Point(3, 7);
		panel27.Location = location;
		this.panelOrderType.Name = "panelOrderType";
		System.Windows.Forms.Panel panel28 = this.panelOrderType;
		size = new System.Drawing.Size(447, 54);
		panel28.Size = size;
		this.panelOrderType.TabIndex = 1;
		this.lblReservations.AutoSize = true;
		this.lblReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold);
		this.lblReservations.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lblReservations;
		location = new System.Drawing.Point(256, 28);
		linkLabel3.Location = location;
		this.lblReservations.Name = "lblReservations";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lblReservations;
		size = new System.Drawing.Size(139, 20);
		linkLabel4.Size = size;
		this.lblReservations.TabIndex = 11;
		this.lblReservations.TabStop = true;
		this.lblReservations.Text = "Reservations >>";
		this.rdbSwapTables.AutoSize = true;
		this.rdbSwapTables.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold);
		this.rdbSwapTables.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.RadioButton radioButton = this.rdbSwapTables;
		location = new System.Drawing.Point(261, 8);
		radioButton.Location = location;
		this.rdbSwapTables.Name = "rdbSwapTables";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbSwapTables;
		size = new System.Drawing.Size(107, 20);
		radioButton2.Size = size;
		this.rdbSwapTables.TabIndex = 2;
		this.rdbSwapTables.TabStop = true;
		this.rdbSwapTables.Text = "Swap Tables";
		this.rdbSwapTables.UseVisualStyleBackColor = true;
		this.optReserve.AutoSize = true;
		this.optReserve.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold);
		this.optReserve.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.RadioButton radioButton3 = this.optReserve;
		location = new System.Drawing.Point(127, 8);
		radioButton3.Location = location;
		this.optReserve.Name = "optReserve";
		System.Windows.Forms.RadioButton radioButton4 = this.optReserve;
		size = new System.Drawing.Size(101, 20);
		radioButton4.Size = size;
		this.optReserve.TabIndex = 1;
		this.optReserve.TabStop = true;
		this.optReserve.Text = "Reservation";
		this.optReserve.UseVisualStyleBackColor = true;
		this.optTakeOrder.AutoSize = true;
		this.optTakeOrder.Checked = true;
		this.optTakeOrder.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold);
		this.optTakeOrder.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.RadioButton radioButton5 = this.optTakeOrder;
		location = new System.Drawing.Point(2, 8);
		radioButton5.Location = location;
		this.optTakeOrder.Name = "optTakeOrder";
		System.Windows.Forms.RadioButton radioButton6 = this.optTakeOrder;
		size = new System.Drawing.Size(96, 20);
		radioButton6.Size = size;
		this.optTakeOrder.TabIndex = 0;
		this.optTakeOrder.TabStop = true;
		this.optTakeOrder.Text = "Take Order";
		this.optTakeOrder.UseVisualStyleBackColor = true;
		this.lstWaiters.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox7 = this.lstWaiters;
		location = new System.Drawing.Point(242, 88);
		listBox7.Location = location;
		this.lstWaiters.Name = "lstWaiters";
		System.Windows.Forms.ListBox listBox8 = this.lstWaiters;
		size = new System.Drawing.Size(208, 186);
		listBox8.Size = size;
		this.lstWaiters.TabIndex = 0;
		this.TablesInfoPnl.Controls.Add(this.Label1);
		System.Windows.Forms.Panel tablesInfoPnl = this.TablesInfoPnl;
		location = new System.Drawing.Point(559, 106);
		tablesInfoPnl.Location = location;
		this.TablesInfoPnl.Name = "TablesInfoPnl";
		System.Windows.Forms.Panel tablesInfoPnl2 = this.TablesInfoPnl;
		size = new System.Drawing.Size(299, 95);
		tablesInfoPnl2.Size = size;
		this.TablesInfoPnl.TabIndex = 1;
		this.TablesInfoPnl.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold);
		this.Label1.ForeColor = System.Drawing.Color.Black;
		this.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label53 = this.Label1;
		location = new System.Drawing.Point(88, 5);
		label53.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label54 = this.Label1;
		size = new System.Drawing.Size(112, 16);
		label54.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Total Summary";
		this.lstvwTables.BackColor = System.Drawing.Color.Linen;
		this.lstvwTables.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.lstvwTables.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lstvwTables.ForeColor = System.Drawing.Color.Linen;
		this.lstvwTables.LabelWrap = false;
		System.Windows.Forms.ListView listView = this.lstvwTables;
		location = new System.Drawing.Point(0, 0);
		listView.Location = location;
		this.lstvwTables.Name = "lstvwTables";
		System.Windows.Forms.ListView listView2 = this.lstvwTables;
		size = new System.Drawing.Size(876, 541);
		listView2.Size = size;
		this.lstvwTables.TabIndex = 0;
		this.lstvwTables.UseCompatibleStateImageBehavior = false;
		this.lstvwTables.View = System.Windows.Forms.View.Tile;
		this.grpFloorSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpFloorSelection.Controls.Add(this.panel1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpFloorSelection;
		location = new System.Drawing.Point(3, 16);
		groupBox3.Location = location;
		this.grpFloorSelection.Name = "grpFloorSelection";
		System.Windows.Forms.GroupBox groupBox4 = this.grpFloorSelection;
		size = new System.Drawing.Size(1012, 95);
		groupBox4.Size = size;
		this.grpFloorSelection.TabIndex = 1;
		this.grpFloorSelection.TabStop = false;
		this.grpFloorSelection.Text = "Floor Selection";
		this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.panel1.AutoScroll = true;
		this.panel1.BackColor = System.Drawing.Color.White;
		this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.panel1.Controls.Add(this.BtnTablePrevious);
		this.panel1.Controls.Add(this.BtnTableNext);
		System.Windows.Forms.Panel panel29 = this.panel1;
		location = new System.Drawing.Point(3, 16);
		panel29.Location = location;
		this.panel1.Name = "panel1";
		System.Windows.Forms.Panel panel30 = this.panel1;
		size = new System.Drawing.Size(1006, 82);
		panel30.Size = size;
		this.panel1.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 677);
		this.ClientSize = size;
		this.Controls.Add(this.groupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.IsMdiContainer = true;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTablesHelp";
		this.ShowInTaskbar = false;
		this.Text = "Restaurant Tables";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.groupBox1.ResumeLayout(false);
		this.panelTablesSummary.ResumeLayout(false);
		this.Panel12.ResumeLayout(false);
		this.Panel12.PerformLayout();
		this.Panel11.ResumeLayout(false);
		this.Panel11.PerformLayout();
		this.Panel7.ResumeLayout(false);
		this.Panel7.PerformLayout();
		this.Panel8.ResumeLayout(false);
		this.Panel8.PerformLayout();
		this.Panel9.ResumeLayout(false);
		this.Panel9.PerformLayout();
		this.Panel10.ResumeLayout(false);
		this.Panel10.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.Panel6.ResumeLayout(false);
		this.Panel6.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.HallInfoPnl.ResumeLayout(false);
		this.HallInfoPnl.PerformLayout();
		this.PanelReservation.ResumeLayout(false);
		this.PanelReservation.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdReservations).EndInit();
		this.panelOrderInfo.ResumeLayout(false);
		this.panelOrderInfo.PerformLayout();
		this.panelOrderType.ResumeLayout(false);
		this.panelOrderType.PerformLayout();
		this.TablesInfoPnl.ResumeLayout(false);
		this.TablesInfoPnl.PerformLayout();
		this.grpFloorSelection.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdReservations.RootTable.Columns[0].Visible = false;
			grdReservations.RootTable.Columns[2].TextAlignment = TextAlignment.Near;
			grdReservations.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
			grdReservations.RootTable.Columns[6].TextAlignment = TextAlignment.Near;
			grdReservations.TotalRow = InheritableBoolean.False;
			grdReservations.CardCaptionPrefix = "Reserved for: ";
			grdReservations.RootTable.Columns[3].CardCaption = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdReservations", grdReservations);
			grdReservations.RootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdReservations.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdReservations.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdReservations.RootTable.Columns[7].WordWrap = true;
			grdReservations.RootTable.PreviewRow = true;
			grdReservations.RootTable.PreviewRowMember = grdReservations.RootTable.Columns[7].Key;
			foreach (GridEXColumn column in grdReservations.RootTable.Columns)
			{
				column.HeaderAlignment = TextAlignment.Near;
				column.TextAlignment = TextAlignment.Near;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			DataTable all = new ConfigTableGroupsDAL().GetAll();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "[IsActive]<> 'False'");
			all = filterDataFromDataTable.ToTable();
			LstHalls.DataSource = null;
			LstHalls.DisplayMember = "GroupName";
			LstHalls.ValueMember = "GroupId";
			LstHalls.DataSource = all;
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
		mobjModel = new SaleAndReturn();
		try
		{
			SaleAndReturn saleAndReturn = mobjModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = 0;
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(serverDateTime.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			saleAndReturn.Customer.MemberID = 0;
			saleAndReturn.Customer.MemberName = TableCustomerName;
			saleAndReturn.TableId = TableId;
			saleAndReturn.TableDesc = TableDesc;
			saleAndReturn.TableStatus = TableStatus;
			saleAndReturn.Employee.ShopEmployeeID = TableSalePersonId;
			saleAndReturn.Employee.EmployeeName = TableSalePersonName;
			saleAndReturn.AdditionalTables = AdditionalTables;
			saleAndReturn = null;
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
			txtName.Text = string.Empty;
			txtNoOfPersons.Text = string.Empty;
			optReserve.Checked = false;
			optTakeOrder.Checked = true;
			if (lstWaiters.DataSource != null)
			{
				lstWaiters.SelectedIndex = 0;
			}
			AdditionalTables = string.Empty;
			dtAvailableTables = new DataTable();
			dtSelectedTables = new DataTable();
			lstAvailableTables.DataSource = null;
			lstSelectedTables.DataSource = null;
			lstAvailableTables.Items.Clear();
			lstSelectedTables.Items.Clear();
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

	private void PopulateFloors()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				long num = 10L;
				short num2 = (short)panel1.Location.X;
				short num3 = (short)panel1.Location.Y;
				panel1.Controls.Clear();
				dataTable = new TableProcessingDAL().FetchFloor();
				Button button = new Button();
				bool flag = false;
				int num4 = 1;
				foreach (DataRow row in dataTable.Rows)
				{
					Button button2 = new Button();
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						if (WinScreenSize.Width <= 1024)
						{
							if (num4 < 5)
							{
								num2 = (short)(num2 + num);
								Point location = new Point(num2 - 5, num3 - 20);
								button2.Location = location;
							}
							else
							{
								num = Conversions.ToLong(Interaction.IIf(num4 == 5, 10, num));
								num2 = (short)(num2 + num);
								Point location = new Point(num2 - 5, num3 + 15);
								button2.Location = location;
							}
						}
						else if (num4 < 7)
						{
							num2 = (short)(num2 + num);
							Point location = new Point(num2 - 5, num3 - 20);
							button2.Location = location;
						}
						else
						{
							num = Conversions.ToLong(Interaction.IIf(num4 == 7, 10, num));
							num2 = (short)(num2 + num);
							Point location = new Point(num2 - 5, num3 + 15);
							button2.Location = location;
						}
						num += 122;
						num2 = (short)panel1.Location.X;
						button2.Text = row["GroupName"].ToString();
						button2.Name = row["GroupName"].ToString() + "_" + row["GroupId"].ToString();
						if ((dataTable.Rows.Count == 1) | !flag)
						{
							button.Name = row["GroupName"].ToString() + "_" + row["GroupId"].ToString();
						}
						flag = true;
						button2.Height = 32;
						button2.Width = 120;
						button2.Font = new Font(button2.Font.FontFamily, button2.Font.Size + 2f, FontStyle.Bold);
						button2.ForeColor = Color.White;
						try
						{
							button2.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\UnSelectedFloor.jpg");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						button2.BackColor = Color.Transparent;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
						button2.FlatAppearance.MouseOverBackColor = Color.Transparent;
						button2.UseVisualStyleBackColor = false;
						button2.Click += Button_Click;
						panel1.Controls.Add(button2);
						num4++;
					}
					else
					{
						num2 = (short)(num2 + num);
						Point location = new Point(num2 - 5, num3 - 15);
						button2.Location = location;
						num += 122;
						num2 = (short)panel1.Location.X;
						button2.Text = row["GroupName"].ToString();
						button2.Name = row["GroupName"].ToString() + "_" + row["GroupId"].ToString();
						if ((dataTable.Rows.Count == 1) | !flag)
						{
							button.Name = row["GroupName"].ToString() + "_" + row["GroupId"].ToString();
						}
						flag = true;
						button2.Height = 35;
						button2.Width = 120;
						button2.Font = new Font(button2.Font.FontFamily, button2.Font.Size + 2f, FontStyle.Bold);
						try
						{
							button2.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\btnFloorUnselected.PNG");
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
						button2.BackColor = Color.Transparent;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
						button2.FlatAppearance.MouseOverBackColor = Color.Transparent;
						button2.UseVisualStyleBackColor = false;
						button2.Click += Button_Click;
						panel1.Controls.Add(button2);
					}
				}
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					if ((dataTable.Rows.Count > 0) & (TableFloorId < 0))
					{
						Button_Click(button, null);
					}
					BtnTableNext.BackColor = ColorTranslator.FromHtml("#c9e2d7");
					BtnTablePrevious.BackColor = ColorTranslator.FromHtml("#c9e2d7");
					panel1.Controls.Add(BtnTableNext);
					panel1.Controls.Add(BtnTablePrevious);
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	private void PopulateFloorTables(int FloorId, int CurrentPage = 0)
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				lstvwTables.Controls.Clear();
				lstvwTables.Clear();
				dataTable = new TableProcessingDAL().FetchFloorTables(FloorId);
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					TotalTablesCount = dataTable.Rows.Count;
					if (dataTable.Rows.Count > PageSizeForTable)
					{
						dataTable = dataTable.AsEnumerable().Skip(CurrentPage * PageSizeForTable).Take(PageSizeForTable)
							.CopyToDataTable();
						BtnTablePrevious.Visible = true;
						BtnTableNext.Visible = true;
					}
					else
					{
						BtnTablePrevious.Visible = false;
						BtnTableNext.Visible = false;
					}
				}
				string text = Application.StartupPath + "\\Images\\Restaurant\\";
				string empty = string.Empty;
				Label label = new Label();
				Label label2 = new Label();
				long num = 10L;
				short num2 = (short)lstvwTables.Location.X;
				short num3 = (short)lstvwTables.Location.Y;
				int num4 = 0;
				if (dataTable == null || dataTable.Rows.Count <= 0 || 1 == 0)
				{
					return;
				}
				lstvwTables.View = System.Windows.Forms.View.LargeIcon;
				foreach (DataRow row in dataTable.Rows)
				{
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							empty = ((!(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)) ? "TCombined.PNG" : "TouchCombined.PNG");
						}
						else
						{
							object left = row["Status".Trim().ToString()];
							empty = (Conversions.ToBoolean((Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.Busy.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.KOT.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.Served.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.Prepared.ToString(), TextCompare: false))) ? ((object)true) : ((object)false)) ? "BusyStatus.PNG" : (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, EnumTableStatus.Reserved.ToString(), TextCompare: false) ? "TReserved.PNG" : ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, EnumTableStatus.Billing.ToString(), TextCompare: false)) ? "VacantStatus.PNG" : "BillingStatus.PNG")));
						}
					}
					else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
					{
						empty = ((!(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)) ? "TCombined.PNG" : "TouchCombined.PNG");
					}
					else
					{
						object left2 = row["Status".Trim().ToString()];
						empty = (Conversions.ToBoolean((Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left2, EnumTableStatus.Busy.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left2, EnumTableStatus.KOT.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left2, EnumTableStatus.Served.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left2, EnumTableStatus.Prepared.ToString(), TextCompare: false))) ? ((object)true) : ((object)false)) ? "TBusy.PNG" : (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left2, EnumTableStatus.Reserved.ToString(), TextCompare: false) ? "TReserved.PNG" : ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left2, EnumTableStatus.Billing.ToString(), TextCompare: false)) ? "TVacant.PNG" : "TBilling.PNG")));
					}
					Image image = Image.FromFile(text + empty);
					Button button = new Button();
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						if (WinScreenSize.Width <= 1024)
						{
							if ((num4 > 1 && unchecked(num4 % 3) == 0) ? true : false)
							{
								num2 = (short)(lstvwTables.Location.X + 10);
								num3 += 70;
								num = 0L;
							}
							else
							{
								num2 = (short)(num2 + num);
							}
						}
						else if ((num4 > 1 && unchecked(num4 % 5) == 0) ? true : false)
						{
							num2 = (short)(lstvwTables.Location.X + 10);
							num3 += 70;
							num = 0L;
						}
						else
						{
							num2 = (short)(num2 + num);
						}
						Image thumbnailImage = image.GetThumbnailImage(150, 50, null, default(IntPtr));
						try
						{
							button.BackgroundImage = thumbnailImage;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						button.Height = 50;
						button.Width = 150;
						Point location = new Point(num2, num3);
						button.Location = location;
						num = ((!((unchecked(num4 % 5) == 0) & (num4 > 4))) ? (num + 170) : (num + 180));
						num2 = (short)lstvwTables.Location.X;
						button.Name = Conversions.ToString(row["TableId"]);
						button.Tag = RuntimeHelpers.GetObjectValue(row["TableName"]);
						button.Text = string.Empty;
						string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
						if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) & (Conversions.ToDouble(value) != 1.0)) | !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							button.Enabled = false;
						}
						Graphics graphics = Graphics.FromImage(thumbnailImage);
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Busy", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "KOT", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Served", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Prepared", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Billing", TextCompare: false))))
						{
							graphics.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["NetAmount"], Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row["NetAmount"])) ? "/-" : "")), new Font("tahoma", 8f, FontStyle.Bold), new SolidBrush(ColorTranslator.FromHtml("#0f0f0f")), 50f, 25f);
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							graphics.DrawString(Conversions.ToString(row["TableName"]), new Font("tahoma", 9f, FontStyle.Bold), new SolidBrush(Color.Black), 50f, 10f);
						}
						else
						{
							DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("TableId = ", row["ParentId"])));
							if (array.Length > 0)
							{
								graphics.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(array[0]["TableName"], '\n'), row["TableName"])), new Font("tahoma", 9f, FontStyle.Bold), new SolidBrush(Color.Black), 50f, 10f);
							}
						}
						graphics.DrawImage(thumbnailImage, 0, 0, thumbnailImage.Width, thumbnailImage.Height);
						button.BackColor = Color.Transparent;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.FlatAppearance.BorderColor = Color.Gainsboro;
						button.FlatAppearance.BorderColor = lstvwTables.BackColor;
						button.FlatAppearance.CheckedBackColor = Color.GreenYellow;
						graphics.Dispose();
					}
					else
					{
						if ((num4 > 1 && unchecked(num4 % 7) == 0) ? true : false)
						{
							num2 = (short)(lstvwTables.Location.X + 10);
							num3 += 100;
							num = 0L;
						}
						else
						{
							num2 = (short)(num2 + num);
						}
						Image thumbnailImage2 = image.GetThumbnailImage(80, 80, null, default(IntPtr));
						try
						{
							button.BackgroundImage = thumbnailImage2;
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
						button.Height = 80;
						button.Width = 80;
						Point location = new Point(num2, num3);
						button.Location = location;
						num += 120;
						num2 = (short)lstvwTables.Location.X;
						button.Name = Conversions.ToString(row["TableId"]);
						button.Tag = RuntimeHelpers.GetObjectValue(row["TableName"]);
						button.Text = string.Empty;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							button.Enabled = false;
						}
						Graphics graphics2 = Graphics.FromImage(thumbnailImage2);
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Busy", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "KOT", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Served", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Prepared", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Billing", TextCompare: false))))
						{
							graphics2.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Rs: ", row["NetAmount"])), new Font("tahoma", 10f, FontStyle.Bold), new SolidBrush(Color.Black), 12f, 45f);
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							graphics2.DrawString(Conversions.ToString(row["TableName"]), new Font("tahoma", 10f, FontStyle.Bold), new SolidBrush(Color.Black), 15f, 60f);
						}
						else
						{
							DataRow[] array2 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("TableId = ", row["ParentId"])));
							if (array2.Length > 0)
							{
								graphics2.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(array2[0]["TableName"], '\n'), row["TableName"])), new Font("tahoma", 9f, FontStyle.Bold), new SolidBrush(Color.Black), 15f, 50f);
							}
						}
						graphics2.DrawImage(thumbnailImage2, 0, 0, thumbnailImage2.Width, thumbnailImage2.Height);
						button.BackColor = Color.Transparent;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.FlatAppearance.BorderColor = Color.Gainsboro;
						button.FlatAppearance.BorderColor = lstvwTables.BackColor;
						button.FlatAppearance.CheckedBackColor = Color.GreenYellow;
						graphics2.Dispose();
					}
					button.Click += ImageButton_Click;
					lstvwTables.Controls.Add(button);
					num4++;
				}
				if (dataTable.Rows.Count > 37)
				{
					int num5 = dataTable.Rows.Count - 37;
					int num6 = (int)Math.Round(Math.Floor((double)num5 / 7.0));
					lstvwTables.Height = 486 + num6 * 135;
					lstvwTables.Width = 855;
					Panel2.AutoScroll = true;
				}
				else
				{
					lstvwTables.Height = 486;
					Panel2.AutoScroll = false;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	private void PopulateShopSalePersons()
	{
		try
		{
			DataTable dataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()], " [Shop ID] =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " AND [Is Sales Person]=1").ToTable();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Shop Employee ID"] = 0;
			dataRow["Shop Employee Name"] = "None";
			dataRow["Shop ID"] = 0;
			dataRow["Shop Employee Code"] = "None";
			dataRow["Type"] = "";
			dataRow["Salary"] = 0;
			dataRow["Start Date"] = DateTime.Now;
			dataRow["End Date"] = DateTime.Now;
			dataRow["Is Sales Person"] = "";
			dataRow["Sort Order"] = 0;
			dataRow["Read Only"] = "";
			dataTable.Rows.InsertAt(dataRow, 0);
			lstWaiters.DataSource = dataTable;
			lstWaiters.DisplayMember = "Shop Employee Name";
			lstWaiters.ValueMember = "Shop Employee ID";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetLayout()
	{
		try
		{
			Font font = new Font("Arial", 10f, FontStyle.Bold);
			panelTablesSummary.Font = font;
			panelOrderType.Font = font;
			lstWaiters.Font = font;
			Font font2 = new Font("Arial", 8f, FontStyle.Bold);
			lblWaiter.Font = font2;
			panelOrderType.Font = new Font(panelOrderType.Font.FontFamily, panelOrderType.Font.Size + 5f, FontStyle.Bold);
			optTakeOrder.Font = new Font(optTakeOrder.Font.FontFamily, 12f, FontStyle.Bold);
			optReserve.Font = new Font(optReserve.Font.FontFamily, 12f, FontStyle.Bold);
			lblNoOfPerson.Font = new Font(lblNoOfPerson.Font.FontFamily, 8f, FontStyle.Bold);
			txtNoOfPersons.Font = new Font(txtNoOfPersons.Font.FontFamily, 8f, FontStyle.Bold);
			lblName.Font = new Font(lblName.Font.FontFamily, 8f, FontStyle.Bold);
			txtName.Font = new Font(txtName.Font.FontFamily, 8f, FontStyle.Bold);
			lblWaiter.Font = new Font(lblWaiter.Font.FontFamily, 8f, FontStyle.Bold);
			lstWaiters.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			btnOKRes.Font = new Font(btnOKRes.Font.FontFamily, 8f, FontStyle.Bold);
			btnCancelRes.Font = new Font(btnCancelRes.Font.FontFamily, 8f, FontStyle.Bold);
			lblBilling.Font = new Font(lblBilling.Font.FontFamily, 10f, FontStyle.Bold);
			lblBillingCount.Font = new Font(lblBillingCount.Font.FontFamily, 10f, FontStyle.Bold);
			lblReserve.Font = new Font(lblReserve.Font.FontFamily, 10f, FontStyle.Bold);
			lblReserveTotal.Font = new Font(lblReserveTotal.Font.FontFamily, 10f, FontStyle.Bold);
			lblBusy.Font = new Font(lblBusy.Font.FontFamily, 10f, FontStyle.Bold);
			lblBusyTotal.Font = new Font(lblBusyTotal.Font.FontFamily, 10f, FontStyle.Bold);
			lblVacant.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblVacantTotal.Font = new Font(lblVacantTotal.Font.FontFamily, 10f, FontStyle.Bold);
			lblTotalSummary.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblHallSummary.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableBiling.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableBilingTotal.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableBusy.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableBusyTotal.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableResrvd.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableResrvdTotal.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableVacant.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblTableVacantTotal.Font = new Font(lblVacant.Font.FontFamily, 10f, FontStyle.Bold);
			lblHalls.Font = new Font(lblName.Font.FontFamily, 8f, FontStyle.Bold);
			lblBusyTables.Font = new Font(lblName.Font.FontFamily, 8f, FontStyle.Bold);
			LstHalls.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			rdbSwapTables.Font = new Font(optTakeOrder.Font.FontFamily, 12f, FontStyle.Bold);
			lstVacantTables.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			btnSwapTables.Font = new Font(btnCancelRes.Font.FontFamily, 8f, FontStyle.Bold);
			lblAvailableTables.Font = new Font(lblName.Font.FontFamily, 8f, FontStyle.Bold);
			lblSelectedTables.Font = new Font(lblName.Font.FontFamily, 8f, FontStyle.Bold);
			lstSelectedTables.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			lstAvailableTables.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			lblCombine.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
			lblReservations.Font = new Font(lstWaiters.Font.FontFamily, 16f, FontStyle.Bold);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PopulateSummary()
	{
		try
		{
			DataTable dataTable = (DataTable)new TableProcessingDAL().FetchTablesSummary();
			lblReserveTotal.Text = Conversions.ToString(0);
			lblBusyTotal.Text = Conversions.ToString(0);
			lblBillingCount.Text = Conversions.ToString(0);
			int num = 0;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Reserved", TextCompare: false) == 0)
				{
					lblReserveTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Busy", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "KOT", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Served", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Prepared", TextCompare: false) == 0))
				{
					lblBusyTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Billing", TextCompare: false) == 0)
				{
					lblBillingCount.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Total", TextCompare: false) == 0)
				{
					num = Conversions.ToInteger(row["Count"]);
				}
			}
			lblVacantTotal.Text = Conversions.ToString(checked(num - Conversions.ToInteger(lblReserveTotal.Text) - Conversions.ToInteger(lblBusyTotal.Text) - Conversions.ToInteger(lblBillingCount.Text)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmTablesHelp_Click(object sender, EventArgs e)
	{
	}

	private void frmTablesHelp_FormClosing(object sender, FormClosingEventArgs e)
	{
		tmrRefreshTables.Enabled = false;
		try
		{
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				MyProject.Forms.frmSaleAndReturn.grpRestaurantTableOrder.Visible = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableStatus.ToString(), "Vacant", TextCompare: false) == 0)
				{
					MyProject.Forms.frmSaleAndReturn.txtResturentTableStatus.Text = "Busy";
				}
				else
				{
					MyProject.Forms.frmSaleAndReturn.txtResturentTableStatus.Text = TableStatus.ToString();
				}
				MyProject.Forms.frmSaleAndReturn.IstableVacant = IstableVacant.ToString();
				MyProject.Forms.frmSaleAndReturn.txtResturentTable.Text = TableDesc;
				MyProject.Forms.frmSaleAndReturn.txtResturentTable.Tag = TableId;
				MyProject.Forms.frmSaleAndReturn.Table.Text = TableDesc;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableStatus.ToString(), "Vacant", TextCompare: false) == 0)
				{
					MyProject.Forms.frmSaleAndReturn.Status.Text = "Busy";
				}
				else
				{
					MyProject.Forms.frmSaleAndReturn.Status.Text = TableStatus.ToString();
				}
				MyProject.Forms.frmSaleAndReturn.IsFromTableClosing = true;
				MyProject.Forms.frmSaleAndReturn.LastSelectedTableId = TableFloorId;
				MyProject.Forms.frmSaleAndReturn.ShowTablesDialog();
			}
			if (bgwRefreshTables.IsBusy)
			{
				bgwRefreshTables.CancelAsync();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmTablesHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
			if (e.KeyCode == Keys.Escape)
			{
				OSK.Kill();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmTablesHelp_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				WinScreenSize = Screen.PrimaryScreen.WorkingArea.Size;
				if (WinScreenSize.Width <= 1024)
				{
					PageSizeForTable = 15;
				}
				else
				{
					PageSizeForTable = 25;
				}
				WindowState = FormWindowState.Normal;
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmsaleandreturn");
				if (mobjControlList["EnableSwapTables"] == null)
				{
					rdbSwapTables.Enabled = false;
				}
				else
				{
					rdbSwapTables.Enabled = true;
				}
				PopulateFloors();
				PopulateShopSalePersons();
				PopulateSummary();
				SetLayout();
				ReSetControls();
				lstWaiters.Controls.Clear();
				if (TableFloorId > 0)
				{
					try
					{
						foreach (Control control in panel1.Controls)
						{
							if (!(control is Button) || !control.Name.ToString().Contains("_" + Conversions.ToString(TableFloorId)) || 1 == 0)
							{
								continue;
							}
							try
							{
								if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
								{
									control.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\SelectedFloor.jpg");
									control.ForeColor = Color.Black;
								}
								else
								{
									control.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\btnSelectedFloor.PNG");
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
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage("Error while loading image for selected Floor:" + ex4.Message);
						ProjectData.ClearProjectError();
					}
					PopulateFloorTables(TableFloorId);
				}
				FillCombos();
				tmrRefreshTables.Interval = 30000;
				tmrRefreshTables.Enabled = true;
				Top = 110;
				Left = 0;
				MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
				WindowState = FormWindowState.Maximized;
				try
				{
					Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				btnExit.FlatAppearance.BorderSize = 0;
				btnExit.BackColor = Color.Transparent;
				btnExit.FlatAppearance.MouseDownBackColor = Color.Transparent;
				btnExit.FlatAppearance.MouseOverBackColor = Color.Transparent;
				lstvwTables.Scrollable = true;
				ToolTip1.SetToolTip(btnExit, "Exit");
				GetTableSummary(TableFloorId);
				btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					BtnTableNext.BackColor = ColorTranslator.FromHtml("#c9e2d7");
					BtnTablePrevious.BackColor = ColorTranslator.FromHtml("#c9e2d7");
					TablesInfoPnl.Controls.Add(Panel3);
					TablesInfoPnl.Controls.Add(Panel4);
					TablesInfoPnl.Controls.Add(Panel5);
					TablesInfoPnl.Controls.Add(Panel6);
					Panel panel = Panel5;
					Point location = Panel3.Location;
					Point location2 = new Point(location.X + Panel3.Width + 10, Panel3.Location.Y);
					panel.Location = location2;
					location = (Panel6.Location = new Point(Panel4.Location.X + Panel4.Width + 10, Panel4.Location.Y));
					Panel panel2 = panel1;
					location2 = new Point(0, 0);
					panel2.Location = location2;
					lstvwTables.BackColor = Color.Linen;
					panel1.BackgroundImage = null;
					ListView listView = lstvwTables;
					int num = panel1.Location.X;
					Point point2 = panel1.Location;
					location = new Point(num, point2.Y);
					listView.Location = location;
					HallInfoPnl.Controls.Add(Panel10);
					panelTablesSummary.Visible = false;
					TablesInfoPnl.Visible = false;
					DataTable dataTable = new DataTable();
					dataTable = new TableProcessingDAL().FetchFloor();
					System.Drawing.Size size;
					if (WinScreenSize.Width <= 1024)
					{
						panel1.AutoScroll = false;
						Button btnTablePrevious = BtnTablePrevious;
						size = new System.Drawing.Size(28, 35);
						btnTablePrevious.Size = size;
						Button btnTableNext = BtnTableNext;
						size = new System.Drawing.Size(28, 35);
						btnTableNext.Size = size;
						point2 = (BtnTablePrevious.Location = new Point(495, panel1.Location.Y));
						point2 = (BtnTableNext.Location = new Point(523, panel1.Location.Y));
					}
					else if (dataTable.Rows.Count <= 6)
					{
						location = (BtnTablePrevious.Location = new Point(BtnTablePrevious.Location.X, panel1.Location.Y));
						location = (BtnTableNext.Location = new Point(BtnTableNext.Location.X, panel1.Location.Y));
					}
					else
					{
						location = (BtnTablePrevious.Location = new Point(BtnTablePrevious.Location.X - 10, panel1.Location.Y + 33));
						location = (BtnTableNext.Location = new Point(BtnTableNext.Location.X - 10, panel1.Location.Y + 33));
					}
					Panel panel3 = Panel2;
					location2 = new Point(6, 83);
					panel3.Location = location2;
					Panel panel4 = Panel2;
					size = new System.Drawing.Size(876, 573);
					panel4.Size = size;
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				MessageBox.Show(ex8.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Button_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			int num = (TableFloorId = Conversions.ToInteger(Strings.Right(button.Name.ToString(), checked(button.Name.ToString().Length - button.Name.IndexOf("_") - 1))));
			lstvwTables.Controls.Clear();
			PopulateFloorTables(num);
			TableFloorId = num;
			GetTableSummary(num);
			PanelReservation.Visible = false;
			foreach (Control control in panel1.Controls)
			{
				if (!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(control is Button, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(control.Tag, "BtnTablePagination", TextCompare: false))))
				{
					continue;
				}
				try
				{
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						control.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\UnSelectedFloor.jpg");
						control.ForeColor = Color.White;
					}
					else
					{
						control.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\btnFloorUnselected.PNG");
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			try
			{
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					button.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\SelectedFloor.jpg");
					button.ForeColor = Color.Black;
				}
				else
				{
					button.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\btnSelectedFloor.PNG");
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			MessageBox.Show(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ImageButton_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
			TableId = Conversions.ToInteger(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString());
			TableDesc = NewLateBinding.LateGet(sender, null, "tag", new object[0], null, null, null).ToString();
			string text = new TableProcessingDAL().FetchTableStatus(TableId, TableFloorId);
			DataTable reservations = new TableProcessingDAL().GetReservations(TableId, DateTime.Today);
			grdReservations.ClearStructure();
			grdReservations.DataSource = reservations;
			grdReservations.RetrieveStructure();
			ApplyGridSettings();
			lblReservations.LinkColor = Color.Blue;
			lblReservations.ActiveLinkColor = Color.Red;
			if (grdReservations.RowCount > 0)
			{
				foreach (DataRow row in reservations.Rows)
				{
					if ((DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Start Time"])), DateTime.Now) >= 0) & (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["Start Time"])), DateTime.Now.AddHours(2.0)) <= 0))
					{
						lblReservations.LinkColor = Color.Red;
						lblReservations.ActiveLinkColor = Color.Blue;
					}
				}
				lblReservations.Visible = true;
			}
			else
			{
				lblReservations.Visible = false;
				lblReservations.Text = "Reservations >>";
				grdReservations.Visible = false;
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
			}
			TableStatus = text;
			IstableVacant = "True";
			string text2 = text;
			switch (text2)
			{
			case "Busy":
			case "KOT":
			case "Served":
			case "Prepared":
				if (true)
				{
					IstableVacant = "False";
					Close();
					break;
				}
				goto default;
			default:
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "Reserved", TextCompare: false) == 0)
				{
					IstableVacant = "False";
					Close();
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "Billing", TextCompare: false) == 0)
				{
					IstableVacant = "False";
					Close();
					break;
				}
				DataTable dataTable = new DAL.DALReports().GetDataTable("Select * from tblTableReserved inner join tblTableReservedDetail on tblTableReservedDetail.ReserveId = tblTableReserved.ReserveId and TableId = '" + Conversions.ToString(TableId) + "' and CONVERT(VARCHAR(10),ReserveStartTime,111) = CONVERT(VARCHAR(10),getDate(),111) and status = 'Reserved' and ReserveEndTime > getDate() ");
				if (dataTable.Rows.Count > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("This table is booked by '", dataTable.Rows[0]["PersonName"]), "' from '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ReserveStartTime"]), "hh:mm:ss tt")), "' to '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ReserveEndTime"]), "hh:mm:ss tt")), "'"), "\r\n"), "Do you want to proceed with this booking?")));
				}
				if (!MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					TableStatus = EnumTableStatus.Vacant.ToString();
					PanelReservation.Visible = true;
				}
				if (ViewCombineTbls)
				{
					lblCombine_LinkClicked(null, null);
				}
				FillListOfAvailableTables();
				if (!(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView))
				{
					break;
				}
				TableCustomerName = txtName.Text;
				TableStatus = EnumTableStatus.Busy.ToString();
				foreach (DataRow row2 in dtSelectedTables.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(AdditionalTables, string.Empty, TextCompare: false) == 0)
					{
						AdditionalTables = row2[0].ToString();
					}
					else
					{
						AdditionalTables = AdditionalTables + "," + row2[0].ToString();
					}
				}
				FillModel();
				if (new TableProcessingDAL().SaveReservation(mobjModel, ReserveId))
				{
				}
				Close();
				ReSetControls();
				lstvwTables.Controls.Clear();
				PopulateFloorTables(TableFloorId);
				PopulateSummary();
				GetTableSummary(TableFloorId);
				break;
			}
			}
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem")));
			DataRow[] array = MyProject.Forms.frmSaleAndReturn.mobjDTSaleItems.Select("[Product Item ID] = '" + Conversions.ToString(num) + "'");
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView, Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject((MyProject.Forms.frmSaleAndReturn.mobjDTSaleItems.Rows.Count > 0) & (array.Length < 1), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.FineDiningModeBtn.Tag, TextCompare: false)), MyProject.Forms.frmSaleAndReturn.btnApplyServiceCharges.Visible)))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItemPer").ToString(), string.Empty, TextCompare: false) != 0)
			{
				double serviceCharges = Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItemPer"));
				MyProject.Forms.frmSaleAndReturn.ServiceCharges = serviceCharges;
				MyProject.Forms.frmSaleAndReturn.IsServiceChargesPercentage = true;
				MyProject.Forms.frmSaleAndReturn.chkMarketDiscount.Checked = true;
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

	private void Image_Click(object sender, EventArgs e)
	{
		try
		{
			MessageBox.Show("ImageClick Fired");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancelRes_Click(object sender, EventArgs e)
	{
		try
		{
			PanelReservation.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOKRes_Click(object sender, EventArgs e)
	{
		try
		{
			TableCustomerName = txtName.Text;
			TableNoOfPersons = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfPersons.Text.Trim(), "", TextCompare: false) == 0, 0, txtNoOfPersons.Text.Trim()));
			TableOrderType = Conversions.ToInteger(Interaction.IIf(optTakeOrder.Checked, EnumOrderType.TakeOrder, EnumOrderType.Reservation));
			TableSalePersonId = Conversions.ToInteger(lstWaiters.SelectedValue);
			TableSalePersonName = lstWaiters.Text.ToString();
			TableStatus = Conversions.ToString(Interaction.IIf(optTakeOrder.Checked, EnumTableStatus.Busy.ToString(), EnumTableStatus.Reserved.ToString()));
			foreach (DataRow row in dtSelectedTables.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(AdditionalTables, string.Empty, TextCompare: false) == 0)
				{
					AdditionalTables = row[0].ToString();
				}
				else
				{
					AdditionalTables = AdditionalTables + "," + row[0].ToString();
				}
			}
			FillModel();
			if (new TableProcessingDAL().SaveReservation(mobjModel, ReserveId))
			{
			}
			PanelReservation.Visible = false;
			if (optTakeOrder.Checked)
			{
				Close();
			}
			ReSetControls();
			lstvwTables.Controls.Clear();
			PopulateFloorTables(TableFloorId);
			PopulateSummary();
			GetTableSummary(TableFloorId);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNoOfPersons_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtNoOfPersons.Text.Trim()))
			{
				txtNoOfPersons.Text = "";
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

	private void rdbSwapTables_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbSwapTables.Checked)
		{
			lstVacantTables.Visible = true;
			btnSwapTables.Visible = true;
			lstWaiters.Visible = false;
			btnOKRes.Visible = false;
			lblCombine.Visible = false;
			lblNoOfPerson.Visible = false;
			txtNoOfPersons.Visible = false;
			txtName.Visible = false;
			lblWaiter.Visible = false;
			lblBusyTables.Visible = true;
			lblName.Visible = false;
			lblHalls.Visible = true;
			LstHalls.Visible = true;
			panelOrderInfo.Width = 235;
			panelOrderInfo.Height = 153;
			Button button = btnCancelRes;
			Point location = new Point(222, 245);
			button.Location = location;
			btnOSK.Visible = false;
		}
		else
		{
			lstVacantTables.Visible = false;
			btnSwapTables.Visible = false;
			lstWaiters.Visible = true;
			btnOKRes.Visible = true;
			lblCombine.Visible = true;
			txtNoOfPersons.Visible = true;
			txtName.Visible = true;
			lblWaiter.Visible = true;
			lblBusyTables.Visible = false;
			lblName.Visible = true;
			lblHalls.Visible = false;
			LstHalls.Visible = false;
			lblNoOfPerson.Visible = true;
			panelOrderInfo.Width = 239;
			panelOrderInfo.Height = 79;
			Button button2 = btnCancelRes;
			Point location = new Point(134, 210);
			button2.Location = location;
			btnOSK.Visible = true;
		}
		if (grdReservations.RowCount > 0)
		{
			if (optTakeOrder.Checked)
			{
				lblReservations.Text = "Reservations >>";
				lblReservations.Visible = true;
			}
			else
			{
				lblReservations.Visible = false;
				grdReservations.Visible = false;
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
			}
		}
	}

	public void PopulateTableList()
	{
		try
		{
			DataTable tableList = new TableProcessingDAL().GetTableList(Conversions.ToInteger(LstHalls.SelectedValue));
			lstVacantTables.DataSource = tableList;
			lstVacantTables.DisplayMember = "TableName";
			lstVacantTables.ValueMember = "TableID";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstHalls_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			PopulateTableList();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSwapTables_Click(object sender, EventArgs e)
	{
		try
		{
			if (new TableProcessingDAL().SwapeCombineTables(TableId, Conversions.ToInteger(lstVacantTables.SelectedValue)))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgCombineTablesError"));
			}
			else if (new TableProcessingDAL().SwapeTables(TableId, Conversions.ToInteger(lstVacantTables.SelectedValue), Conversions.ToString(NewLateBinding.LateIndexGet(lstVacantTables.SelectedItem, new object[1] { 2 }, null)), Conversions.ToString(NewLateBinding.LateIndexGet(lstVacantTables.SelectedItem, new object[1] { 2 }, null))))
			{
				int selectedIndex = LstHalls.SelectedIndex;
				PopulateFloorTables(TableFloorId);
				TableStatus = "Busy";
				FillCombos();
				PanelReservation.Visible = false;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSwapSuccessfully"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgNotSwapSuccessfully"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void tmrRefreshTables_Tick(object sender, EventArgs e)
	{
		try
		{
			if (!bgwRefreshTables.IsBusy)
			{
				tmrRefreshTables.Enabled = false;
				bgwRefreshTables.RunWorkerAsync();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			tmrRefreshTables.Enabled = true;
			throw ex2;
		}
	}

	private void RePopulateSummary()
	{
		try
		{
			DataTable userState = (DataTable)new TableProcessingDAL().FetchTablesSummary();
			bgwRefreshTables.ReportProgress(50, userState);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void RePopulateTables()
	{
		try
		{
			bgwRefreshTables.ReportProgress(100);
			CurrentPageNo = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetHallSumryReportPrgValue()
	{
		try
		{
			bgwRefreshTables.ReportProgress(150);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void RepopulateTblSummary(int FloorID)
	{
		try
		{
			DataTable tableSummary = new TableProcessingDAL().GetTableSummary(FloorID);
			lblTableResrvdTotal.Text = Conversions.ToString(0);
			lblTableBusyTotal.Text = Conversions.ToString(0);
			lblTableBilingTotal.Text = Conversions.ToString(0);
			int num = 0;
			foreach (DataRow row in tableSummary.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Reserved", TextCompare: false) == 0)
				{
					lblTableResrvdTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Busy", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "KOT", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Served", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Prepared", TextCompare: false) == 0))
				{
					lblTableBusyTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Billing", TextCompare: false) == 0)
				{
					lblTableBilingTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Total", TextCompare: false) == 0)
				{
					num = Conversions.ToInteger(row["Count"]);
				}
			}
			lblTableVacantTotal.Text = Conversions.ToString(checked(num - Conversions.ToInteger(lblTableResrvdTotal.Text) - Conversions.ToInteger(lblTableBusyTotal.Text) - Conversions.ToInteger(lblTableBilingTotal.Text)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ResetStatusCounts(DataTable dtTableSummary)
	{
		try
		{
			int num = 0;
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, "SELECT ISNULL(COUNT(ParentId), 0) AS Count FROM tblTables WHERE (ParentId IS NOT NULL)", null));
			lblReserveTotal.Text = Conversions.ToString(0);
			lblBusyTotal.Text = Conversions.ToString(0);
			lblBillingCount.Text = Conversions.ToString(0);
			int num2 = 0;
			foreach (DataRow row in dtTableSummary.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Reserved", TextCompare: false) == 0)
				{
					lblReserveTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Busy", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "KOT", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Served", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Prepared", TextCompare: false) == 0))
				{
					lblBusyTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Billing", TextCompare: false) == 0)
				{
					lblBillingCount.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Total", TextCompare: false) == 0)
				{
					num2 = Conversions.ToInteger(row["Count"]);
				}
			}
			lblVacantTotal.Text = Conversions.ToString(checked(num2 - Conversions.ToInteger(lblReserveTotal.Text) - Conversions.ToInteger(lblBusyTotal.Text) - Conversions.ToInteger(lblBillingCount.Text)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ResetTableImages()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				lstvwTables.Controls.Clear();
				lstvwTables.Clear();
				dataTable = new TableProcessingDAL().FetchFloorTables(TableFloorId);
				string text = Application.StartupPath + "\\Images\\Restaurant\\";
				string empty = string.Empty;
				Label label = new Label();
				Label label2 = new Label();
				long num = 10L;
				short num2 = (short)lstvwTables.Location.X;
				short num3 = (short)lstvwTables.Location.Y;
				int num4 = 0;
				if (dataTable == null || dataTable.Rows.Count <= 0 || 1 == 0)
				{
					return;
				}
				lstvwTables.View = System.Windows.Forms.View.LargeIcon;
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
					{
						empty = ((!(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)) ? "TCombined.PNG" : "TouchCombined.PNG");
					}
					else
					{
						object left = row["Status".Trim().ToString()];
						empty = (Conversions.ToBoolean((Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.Busy.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.KOT.ToString(), TextCompare: false)) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, EnumTableStatus.Served.ToString(), TextCompare: false))) ? ((object)true) : ((object)false)) ? "TBusy.PNG" : (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, EnumTableStatus.Reserved.ToString(), TextCompare: false) ? "TReserved.PNG" : ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, EnumTableStatus.Billing.ToString(), TextCompare: false)) ? "TVacant.PNG" : "TBilling.PNG")));
					}
					Image image = Image.FromFile(text + empty);
					Button button = new Button();
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						if ((num4 > 1 && unchecked(num4 % 10) == 0) ? true : false)
						{
							num2 = (short)(lstvwTables.Location.X + 10);
							num3 += 100;
							num = 0L;
						}
						else
						{
							num2 = (short)(num2 + num);
						}
						Image thumbnailImage = image.GetThumbnailImage(60, 60, null, default(IntPtr));
						try
						{
							button.BackgroundImage = thumbnailImage;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						button.Height = 60;
						button.Width = 60;
						Point location = new Point(num2, num3);
						button.Location = location;
						num += 80;
						num2 = (short)lstvwTables.Location.X;
						button.Name = Conversions.ToString(row["TableId"]);
						button.Tag = RuntimeHelpers.GetObjectValue(row["TableName"]);
						button.Text = string.Empty;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							button.Enabled = false;
						}
						Graphics graphics = Graphics.FromImage(thumbnailImage);
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Busy", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "KOT", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Served", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Prepared", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Billing", TextCompare: false))))
						{
							graphics.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Rs: ", row["NetAmount"])), new Font("tahoma", 8f, FontStyle.Bold), new SolidBrush(Color.White), 0f, 25f);
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							graphics.DrawString(Conversions.ToString(row["TableName"]), new Font("tahoma", 8f, FontStyle.Bold), new SolidBrush(Color.Black), 5f, 40f);
						}
						else
						{
							DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("TableId = ", row["ParentId"])));
							if (array.Length > 0)
							{
								graphics.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(array[0]["TableName"], '\n'), row["TableName"])), new Font("tahoma", 9f, FontStyle.Bold), new SolidBrush(Color.Black), 15f, 50f);
							}
						}
						graphics.DrawImage(thumbnailImage, 0, 0, thumbnailImage.Width, thumbnailImage.Height);
						button.BackColor = Color.Transparent;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.FlatAppearance.BorderColor = Color.Gainsboro;
						button.FlatAppearance.BorderColor = lstvwTables.BackColor;
						button.FlatAppearance.CheckedBackColor = Color.GreenYellow;
						graphics.Dispose();
					}
					else
					{
						if ((num4 > 1 && unchecked(num4 % 7) == 0) ? true : false)
						{
							num2 = (short)(lstvwTables.Location.X + 10);
							num3 += 100;
							num = 0L;
						}
						else
						{
							num2 = (short)(num2 + num);
						}
						Image thumbnailImage2 = image.GetThumbnailImage(80, 80, null, default(IntPtr));
						try
						{
							button.BackgroundImage = thumbnailImage2;
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
						button.Height = 80;
						button.Width = 80;
						Point location = new Point(num2, num3);
						button.Location = location;
						num += 120;
						num2 = (short)lstvwTables.Location.X;
						button.Name = Conversions.ToString(row["TableId"]);
						button.Tag = RuntimeHelpers.GetObjectValue(row["TableName"]);
						button.Text = string.Empty;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							button.Enabled = false;
						}
						Graphics graphics2 = Graphics.FromImage(thumbnailImage2);
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Busy", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "KOT", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Served", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Prepared", TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Status".Trim().ToString()], "Billing", TextCompare: false))))
						{
							graphics2.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Rs: ", row["NetAmount"])), new Font("tahoma", 10f, FontStyle.Bold), new SolidBrush(Color.Black), 12f, 45f);
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])))
						{
							graphics2.DrawString(Conversions.ToString(row["TableName"]), new Font("tahoma", 10f, FontStyle.Bold), new SolidBrush(Color.Black), 15f, 60f);
						}
						else
						{
							DataRow[] array2 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("TableId = ", row["ParentId"])));
							if (array2.Length > 0)
							{
								graphics2.DrawString(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(array2[0]["TableName"], '\n'), row["TableName"])), new Font("tahoma", 9f, FontStyle.Bold), new SolidBrush(Color.Black), 15f, 50f);
							}
						}
						graphics2.DrawImage(thumbnailImage2, 0, 0, thumbnailImage2.Width, thumbnailImage2.Height);
						button.BackColor = Color.Transparent;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.FlatAppearance.BorderColor = Color.Gainsboro;
						button.FlatAppearance.BorderColor = lstvwTables.BackColor;
						button.FlatAppearance.CheckedBackColor = Color.GreenYellow;
						graphics2.Dispose();
					}
					button.Click += ImageButton_Click;
					lstvwTables.Controls.Add(button);
					num4++;
				}
				if (dataTable.Rows.Count > 37)
				{
					int num5 = dataTable.Rows.Count - 37;
					int num6 = (int)Math.Round(Math.Floor((double)num5 / 7.0));
					lstvwTables.Height = 486 + num6 * 135;
					lstvwTables.Width = 855;
					Panel2.AutoScroll = true;
				}
				else
				{
					lstvwTables.Height = 486;
					Panel2.AutoScroll = false;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	private void RePopulateFloorTables(int FloorId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new TableProcessingDAL().FetchFloorTables(FloorId);
			bgwRefreshTables.ReportProgress(100, dataTable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lblCombine_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (!lstAvailableTables.Visible)
			{
				lblAvailableTables.Visible = true;
				lblSelectedTables.Visible = true;
				lstAvailableTables.Visible = true;
				lstSelectedTables.Visible = true;
				btnAdd.Visible = true;
				btnRemove.Visible = true;
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
				FillListOfAvailableTables();
				ViewCombineTbls = true;
			}
			else if (lstAvailableTables.Visible)
			{
				lblAvailableTables.Visible = false;
				lblSelectedTables.Visible = false;
				lstAvailableTables.Visible = false;
				lstSelectedTables.Visible = false;
				btnAdd.Visible = false;
				btnRemove.Visible = false;
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
				ViewCombineTbls = false;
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

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstAvailableTables.Items.Count > 0)
			{
				dtAvailableTables = (DataTable)lstAvailableTables.DataSource;
				dtSelectedTables = (DataTable)Interaction.IIf((DataTable)lstSelectedTables.DataSource == null, dtAvailableTables.Clone(), (DataTable)lstSelectedTables.DataSource);
				DataRow dataRow = dtSelectedTables.NewRow();
				dataRow[0] = RuntimeHelpers.GetObjectValue(dtAvailableTables.Rows[lstAvailableTables.SelectedIndex][0]);
				dataRow[1] = RuntimeHelpers.GetObjectValue(dtAvailableTables.Rows[lstAvailableTables.SelectedIndex][1]);
				dtSelectedTables.Rows.Add(dataRow);
				dtSelectedTables.AcceptChanges();
				dtAvailableTables.Rows[lstAvailableTables.SelectedIndex].Delete();
				dtAvailableTables.AcceptChanges();
				lstAvailableTables.DataSource = dtAvailableTables;
				lstSelectedTables.DataSource = dtSelectedTables;
				lstSelectedTables.DisplayMember = "TableName";
				lstSelectedTables.ValueMember = "TableId";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstSelectedTables.Items.Count > 0)
			{
				dtAvailableTables = (DataTable)lstAvailableTables.DataSource;
				dtSelectedTables = (DataTable)lstSelectedTables.DataSource;
				DataRow dataRow = dtAvailableTables.NewRow();
				dataRow[0] = RuntimeHelpers.GetObjectValue(dtSelectedTables.Rows[lstSelectedTables.SelectedIndex][0]);
				dataRow[1] = RuntimeHelpers.GetObjectValue(dtSelectedTables.Rows[lstSelectedTables.SelectedIndex][1]);
				dtAvailableTables.Rows.Add(dataRow);
				dtAvailableTables.AcceptChanges();
				dtSelectedTables.Rows[lstSelectedTables.SelectedIndex].Delete();
				dtSelectedTables.AcceptChanges();
				lstSelectedTables.DataSource = dtSelectedTables;
				lstAvailableTables.DataSource = dtAvailableTables;
				lstAvailableTables.DisplayMember = "TableName";
				lstAvailableTables.ValueMember = "TableId";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillListOfAvailableTables()
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new TableProcessingDAL().GetAvailableFloorTables(TableFloorId, TableId);
			lstAvailableTables.DataSource = dataTable;
			lstAvailableTables.DisplayMember = "TableName";
			lstAvailableTables.ValueMember = "TableId";
			lstSelectedTables.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ButtonPaint(object sender, PaintEventArgs e)
	{
		object instance = (Button)sender;
		using (new Pen(panel1.BackColor))
		{
			NewLateBinding.LateCall(e.Graphics, null, "DrawRectangle", new object[5]
			{
				Pens.PaleGoldenrod,
				0,
				0,
				Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(NewLateBinding.LateGet(instance, null, "Width", new object[0], null, null, null), 3),
				Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(NewLateBinding.LateGet(instance, null, "Height", new object[0], null, null, null), 3)
			}, null, null, null, IgnoreReturn: true);
		}
	}

	private void btnReserved_Click(object sender, EventArgs e)
	{
		try
		{
			if (!grdReservations.Visible)
			{
				grdReservations.Visible = true;
				lblReservations.Text = "Reservations <<";
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
			}
			else if (grdReservations.Visible)
			{
				grdReservations.Visible = false;
				lblReservations.Text = "Reservations >>";
				PanelReservation.Size = PanelReservation.GetPreferredSize(PanelReservation.Size);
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

	private void grdReservations_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdReservations.RowCount > 0 && grdReservations.GetRow().RowType != RowType.FilterRow && DateTime.Compare(Convert.ToDateTime(grdReservations.GetValue(3).ToString()).Date, DateTime.Today) == 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadReservation"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					ReserveId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdReservations.GetValue(0)));
					DataTable reservationDetail = new TableProcessingDAL().GetReservationDetail(ReserveId, TableId);
					txtName.Text = grdReservations.GetValue(1).ToString();
					txtNoOfPersons.Text = grdReservations.GetValue(5).ToString();
					dtSelectedTables = reservationDetail.Copy();
					btnOKRes_Click(null, null);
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void GetTableSummary(int FloorID)
	{
		try
		{
			DataTable tableSummary = new TableProcessingDAL().GetTableSummary(FloorID);
			lblTableResrvdTotal.Text = Conversions.ToString(0);
			lblTableBusyTotal.Text = Conversions.ToString(0);
			lblTableBilingTotal.Text = Conversions.ToString(0);
			int num = 0;
			foreach (DataRow row in tableSummary.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Reserved", TextCompare: false) == 0)
				{
					lblTableResrvdTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Busy", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "KOT", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Served", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Prepared", TextCompare: false) == 0))
				{
					lblTableBusyTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Billing", TextCompare: false) == 0)
				{
					lblTableBilingTotal.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Count"], row["CombCount"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["TableStatus"].ToString(), "Total", TextCompare: false) == 0)
				{
					num = Conversions.ToInteger(row["Count"]);
				}
			}
			lblTableVacantTotal.Text = Conversions.ToString(checked(num - Conversions.ToInteger(lblTableResrvdTotal.Text) - Conversions.ToInteger(lblTableBusyTotal.Text) - Conversions.ToInteger(lblTableBilingTotal.Text)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentFocus, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentFocus, "txtNoOfPersons", TextCompare: false) == 0))
			{
				txtNoOfPersons.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentFocus, "txtName", TextCompare: false) == 0)
			{
				txtName.Focus();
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

	private void txtNoOfPersons_GotFocus(object sender, EventArgs e)
	{
		currentFocus = "txtNoOfPersons";
	}

	private void txtName_GotFocus(object sender, EventArgs e)
	{
		currentFocus = "txtName";
	}

	private void grpFloorSelection_Paint(object sender, PaintEventArgs e)
	{
	}

	private void groupBox1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void BtnTableNext_Click(object sender, EventArgs e)
	{
		checked
		{
			if ((double)CurrentPageNo < Math.Ceiling((double)TotalTablesCount / (double)PageSizeForTable) - 1.0)
			{
				CurrentPageNo++;
				PopulateFloorTables(TableFloorId, CurrentPageNo);
			}
		}
	}

	private void BtnTablePrevious_Click(object sender, EventArgs e)
	{
		checked
		{
			if (CurrentPageNo != 0)
			{
				CurrentPageNo--;
				PopulateFloorTables(TableFloorId, CurrentPageNo);
			}
		}
	}
}
