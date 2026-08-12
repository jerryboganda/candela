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
using System.Linq;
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
public class frmDefKDS : Form, IGeneral
{
	private enum EnumGridKitchenDisplay
	{
		Shopid,
		ShopCode,
		ShopName,
		Config_Name,
		Config_Value
	}

	public class KitchenItem
	{
		public int Id
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public string Name
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public KitchenItem(int id, string name)
		{
			Id = id;
			Name = name;
		}

		public override string ToString()
		{
			return Name;
		}
	}

	public class DeptItem
	{
		public int Id
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public string Name
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public DeptItem(int id, string name)
		{
			Id = id;
			Name = name;
		}

		public override string ToString()
		{
			return Name;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TabKitchen")]
	private TabControl _TabKitchen;

	[AccessedThroughProperty("tabpgKitchen")]
	private TabPage _tabpgKitchen;

	[AccessedThroughProperty("tabpgRecords")]
	private TabPage _tabpgRecords;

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

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("gridbarMaster")]
	private uiCtrlGridBar _gridbarMaster;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("LabelRestaurantMode")]
	private Label _LabelRestaurantMode;

	[AccessedThroughProperty("LabelKDSName")]
	private Label _LabelKDSName;

	[AccessedThroughProperty("LabelKitchen")]
	private Label _LabelKitchen;

	[AccessedThroughProperty("KitchenModeCkeckBox4")]
	private CheckBox _KitchenModeCkeckBox4;

	[AccessedThroughProperty("KitchenModeCkeckBox3")]
	private CheckBox _KitchenModeCkeckBox3;

	[AccessedThroughProperty("KitchenModeCkeckBox2")]
	private CheckBox _KitchenModeCkeckBox2;

	[AccessedThroughProperty("KitchenModeCkeckBox1")]
	private CheckBox _KitchenModeCkeckBox1;

	[AccessedThroughProperty("KDSNameTextBox")]
	private TextBox _KDSNameTextBox;

	[AccessedThroughProperty("UserComboBox")]
	private ComboBox _UserComboBox;

	[AccessedThroughProperty("User")]
	private Label _User;

	[AccessedThroughProperty("ShopComboBox")]
	private ComboBox _ShopComboBox;

	[AccessedThroughProperty("ShopSelectionLabel")]
	private Label _ShopSelectionLabel;

	[AccessedThroughProperty("CheckedListBoxDept")]
	private CheckedListBox _CheckedListBoxDept;

	[AccessedThroughProperty("GroupBoxDeptRadioButtons")]
	private GroupBox _GroupBoxDeptRadioButtons;

	[AccessedThroughProperty("DeptSpecificRadioButton")]
	private RadioButton _DeptSpecificRadioButton;

	[AccessedThroughProperty("DeptAllRadioButton")]
	private RadioButton _DeptAllRadioButton;

	[AccessedThroughProperty("LabelDepartments")]
	private Label _LabelDepartments;

	[AccessedThroughProperty("CheckedListBoxKitchen")]
	private CheckedListBox _CheckedListBoxKitchen;

	[AccessedThroughProperty("GroupBoxKitchenRadioButtons")]
	private GroupBox _GroupBoxKitchenRadioButtons;

	[AccessedThroughProperty("KitchenSpecificRadioButton")]
	private RadioButton _KitchenSpecificRadioButton;

	[AccessedThroughProperty("KitchenAllRadioButton")]
	private RadioButton _KitchenAllRadioButton;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	[AccessedThroughProperty("chkIsActive")]
	private CheckBox _chkIsActive;

	private NameValueCollection mobjControlList;

	private SystemConfiguration mobjSysConfg;

	private ArrayList objModelArray;

	private DataTable dt;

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

	internal virtual TabControl TabKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabKitchen_SelectedIndexChanged;
			if (_TabKitchen != null)
			{
				_TabKitchen.SelectedIndexChanged -= value2;
			}
			_TabKitchen = value;
			if (_TabKitchen != null)
			{
				_TabKitchen.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage tabpgKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgKitchen = value;
		}
	}

	internal virtual TabPage tabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgRecords = value;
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

	internal virtual uiCtrlGridBar gridbarMaster
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridbarMaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridbarMaster = value;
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

	internal virtual Label LabelRestaurantMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelRestaurantMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelRestaurantMode = value;
		}
	}

	internal virtual Label LabelKDSName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelKDSName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelKDSName = value;
		}
	}

	internal virtual Label LabelKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelKitchen = value;
		}
	}

	internal virtual CheckBox KitchenModeCkeckBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenModeCkeckBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenModeCkeckBox4 = value;
		}
	}

	internal virtual CheckBox KitchenModeCkeckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenModeCkeckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenModeCkeckBox3 = value;
		}
	}

	internal virtual CheckBox KitchenModeCkeckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenModeCkeckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenModeCkeckBox2 = value;
		}
	}

	internal virtual CheckBox KitchenModeCkeckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenModeCkeckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenModeCkeckBox1 = value;
		}
	}

	internal virtual TextBox KDSNameTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KDSNameTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KDSNameTextBox = value;
		}
	}

	internal virtual ComboBox UserComboBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _UserComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = UserComboBox_SelectedIndexChanged;
			if (_UserComboBox != null)
			{
				_UserComboBox.SelectedIndexChanged -= value2;
			}
			_UserComboBox = value;
			if (_UserComboBox != null)
			{
				_UserComboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label User
	{
		[DebuggerNonUserCode]
		get
		{
			return _User;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_User = value;
		}
	}

	internal virtual ComboBox ShopComboBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShopComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShopComboBox_SelectedIndexChanged;
			if (_ShopComboBox != null)
			{
				_ShopComboBox.SelectedIndexChanged -= value2;
			}
			_ShopComboBox = value;
			if (_ShopComboBox != null)
			{
				_ShopComboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label ShopSelectionLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShopSelectionLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ShopSelectionLabel = value;
		}
	}

	internal virtual CheckedListBox CheckedListBoxDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckedListBoxDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckedListBoxDept = value;
		}
	}

	internal virtual GroupBox GroupBoxDeptRadioButtons
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxDeptRadioButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxDeptRadioButtons = value;
		}
	}

	internal virtual RadioButton DeptSpecificRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeptSpecificRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = radioButtonSpecificDepartments_CheckedChanged;
			if (_DeptSpecificRadioButton != null)
			{
				_DeptSpecificRadioButton.CheckedChanged -= value2;
			}
			_DeptSpecificRadioButton = value;
			if (_DeptSpecificRadioButton != null)
			{
				_DeptSpecificRadioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton DeptAllRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeptAllRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = radioButtonAllDepartments_CheckedChanged;
			if (_DeptAllRadioButton != null)
			{
				_DeptAllRadioButton.CheckedChanged -= value2;
			}
			_DeptAllRadioButton = value;
			if (_DeptAllRadioButton != null)
			{
				_DeptAllRadioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label LabelDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelDepartments = value;
		}
	}

	internal virtual CheckedListBox CheckedListBoxKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckedListBoxKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckedListBoxKitchen = value;
		}
	}

	internal virtual GroupBox GroupBoxKitchenRadioButtons
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxKitchenRadioButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxKitchenRadioButtons = value;
		}
	}

	internal virtual RadioButton KitchenSpecificRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenSpecificRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = radioButtonSpecificKitchens_CheckedChanged;
			if (_KitchenSpecificRadioButton != null)
			{
				_KitchenSpecificRadioButton.CheckedChanged -= value2;
			}
			_KitchenSpecificRadioButton = value;
			if (_KitchenSpecificRadioButton != null)
			{
				_KitchenSpecificRadioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton KitchenAllRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenAllRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = radioButtonAllKitchens_CheckedChanged;
			if (_KitchenAllRadioButton != null)
			{
				_KitchenAllRadioButton.CheckedChanged -= value2;
			}
			_KitchenAllRadioButton = value;
			if (_KitchenAllRadioButton != null)
			{
				_KitchenAllRadioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BackgroundWorker1 = value;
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
			_chkIsActive = value;
		}
	}

	public frmDefKDS()
	{
		base.KeyDown += Form1_KeyDown;
		base.Load += frmKitchenDisplay_Load;
		__ENCAddToList(this);
		objModelArray = new ArrayList();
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TabKitchen = new System.Windows.Forms.TabControl();
		this.tabpgKitchen = new System.Windows.Forms.TabPage();
		this.chkIsActive = new System.Windows.Forms.CheckBox();
		this.UserComboBox = new System.Windows.Forms.ComboBox();
		this.User = new System.Windows.Forms.Label();
		this.ShopComboBox = new System.Windows.Forms.ComboBox();
		this.ShopSelectionLabel = new System.Windows.Forms.Label();
		this.CheckedListBoxDept = new System.Windows.Forms.CheckedListBox();
		this.GroupBoxDeptRadioButtons = new System.Windows.Forms.GroupBox();
		this.DeptSpecificRadioButton = new System.Windows.Forms.RadioButton();
		this.DeptAllRadioButton = new System.Windows.Forms.RadioButton();
		this.LabelDepartments = new System.Windows.Forms.Label();
		this.CheckedListBoxKitchen = new System.Windows.Forms.CheckedListBox();
		this.GroupBoxKitchenRadioButtons = new System.Windows.Forms.GroupBox();
		this.KitchenSpecificRadioButton = new System.Windows.Forms.RadioButton();
		this.KitchenAllRadioButton = new System.Windows.Forms.RadioButton();
		this.KitchenModeCkeckBox4 = new System.Windows.Forms.CheckBox();
		this.KitchenModeCkeckBox3 = new System.Windows.Forms.CheckBox();
		this.KitchenModeCkeckBox2 = new System.Windows.Forms.CheckBox();
		this.KitchenModeCkeckBox1 = new System.Windows.Forms.CheckBox();
		this.KDSNameTextBox = new System.Windows.Forms.TextBox();
		this.LabelKitchen = new System.Windows.Forms.Label();
		this.LabelRestaurantMode = new System.Windows.Forms.Label();
		this.LabelKDSName = new System.Windows.Forms.Label();
		this.tabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.gridbarMaster = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.TabKitchen.SuspendLayout();
		this.tabpgKitchen.SuspendLayout();
		this.GroupBoxDeptRadioButtons.SuspendLayout();
		this.GroupBoxKitchenRadioButtons.SuspendLayout();
		this.tabpgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(200, 100);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.TabKitchen.Controls.Add(this.tabpgKitchen);
		this.TabKitchen.Controls.Add(this.tabpgRecords);
		System.Windows.Forms.TabControl tabKitchen = this.TabKitchen;
		location = new System.Drawing.Point(1, 1);
		tabKitchen.Location = location;
		this.TabKitchen.Name = "TabKitchen";
		this.TabKitchen.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabKitchen2 = this.TabKitchen;
		size = new System.Drawing.Size(1371, 556);
		tabKitchen2.Size = size;
		this.TabKitchen.TabIndex = 0;
		this.tabpgKitchen.Controls.Add(this.chkIsActive);
		this.tabpgKitchen.Controls.Add(this.UserComboBox);
		this.tabpgKitchen.Controls.Add(this.User);
		this.tabpgKitchen.Controls.Add(this.ShopComboBox);
		this.tabpgKitchen.Controls.Add(this.ShopSelectionLabel);
		this.tabpgKitchen.Controls.Add(this.CheckedListBoxDept);
		this.tabpgKitchen.Controls.Add(this.GroupBoxDeptRadioButtons);
		this.tabpgKitchen.Controls.Add(this.LabelDepartments);
		this.tabpgKitchen.Controls.Add(this.CheckedListBoxKitchen);
		this.tabpgKitchen.Controls.Add(this.GroupBoxKitchenRadioButtons);
		this.tabpgKitchen.Controls.Add(this.KitchenModeCkeckBox4);
		this.tabpgKitchen.Controls.Add(this.KitchenModeCkeckBox3);
		this.tabpgKitchen.Controls.Add(this.KitchenModeCkeckBox2);
		this.tabpgKitchen.Controls.Add(this.KitchenModeCkeckBox1);
		this.tabpgKitchen.Controls.Add(this.KDSNameTextBox);
		this.tabpgKitchen.Controls.Add(this.LabelKitchen);
		this.tabpgKitchen.Controls.Add(this.LabelRestaurantMode);
		this.tabpgKitchen.Controls.Add(this.LabelKDSName);
		System.Windows.Forms.TabPage tabPage = this.tabpgKitchen;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgKitchen.Name = "tabpgKitchen";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgKitchen;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgKitchen;
		size = new System.Drawing.Size(1363, 530);
		tabPage3.Size = size;
		this.tabpgKitchen.TabIndex = 0;
		this.tabpgKitchen.Text = "KDS Configuration";
		this.tabpgKitchen.UseVisualStyleBackColor = true;
		this.chkIsActive.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkIsActive;
		location = new System.Drawing.Point(385, 18);
		checkBox.Location = location;
		this.chkIsActive.Name = "chkIsActive";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsActive;
		size = new System.Drawing.Size(56, 17);
		checkBox2.Size = size;
		this.chkIsActive.TabIndex = 17;
		this.chkIsActive.Text = "Active";
		this.chkIsActive.UseVisualStyleBackColor = true;
		this.UserComboBox.FormattingEnabled = true;
		System.Windows.Forms.ComboBox userComboBox = this.UserComboBox;
		location = new System.Drawing.Point(185, 453);
		userComboBox.Location = location;
		this.UserComboBox.Name = "UserComboBox";
		System.Windows.Forms.ComboBox userComboBox2 = this.UserComboBox;
		size = new System.Drawing.Size(191, 21);
		userComboBox2.Size = size;
		this.UserComboBox.TabIndex = 15;
		this.User.AutoSize = true;
		System.Windows.Forms.Label user = this.User;
		location = new System.Drawing.Point(7, 461);
		user.Location = location;
		this.User.Name = "User";
		System.Windows.Forms.Label user2 = this.User;
		size = new System.Drawing.Size(32, 13);
		user2.Size = size;
		this.User.TabIndex = 15;
		this.User.Text = "User:";
		this.ShopComboBox.FormattingEnabled = true;
		System.Windows.Forms.ComboBox shopComboBox = this.ShopComboBox;
		location = new System.Drawing.Point(185, 411);
		shopComboBox.Location = location;
		this.ShopComboBox.Name = "ShopComboBox";
		System.Windows.Forms.ComboBox shopComboBox2 = this.ShopComboBox;
		size = new System.Drawing.Size(191, 21);
		shopComboBox2.Size = size;
		this.ShopComboBox.TabIndex = 14;
		this.ShopSelectionLabel.AutoSize = true;
		System.Windows.Forms.Label shopSelectionLabel = this.ShopSelectionLabel;
		location = new System.Drawing.Point(7, 419);
		shopSelectionLabel.Location = location;
		this.ShopSelectionLabel.Name = "ShopSelectionLabel";
		System.Windows.Forms.Label shopSelectionLabel2 = this.ShopSelectionLabel;
		size = new System.Drawing.Size(35, 13);
		shopSelectionLabel2.Size = size;
		this.ShopSelectionLabel.TabIndex = 13;
		this.ShopSelectionLabel.Text = "Shop:";
		this.CheckedListBoxDept.FormattingEnabled = true;
		System.Windows.Forms.CheckedListBox checkedListBoxDept = this.CheckedListBoxDept;
		location = new System.Drawing.Point(185, 340);
		checkedListBoxDept.Location = location;
		this.CheckedListBoxDept.Name = "CheckedListBoxDept";
		System.Windows.Forms.CheckedListBox checkedListBoxDept2 = this.CheckedListBoxDept;
		size = new System.Drawing.Size(191, 64);
		checkedListBoxDept2.Size = size;
		this.CheckedListBoxDept.TabIndex = 12;
		this.GroupBoxDeptRadioButtons.Controls.Add(this.DeptSpecificRadioButton);
		this.GroupBoxDeptRadioButtons.Controls.Add(this.DeptAllRadioButton);
		System.Windows.Forms.GroupBox groupBoxDeptRadioButtons = this.GroupBoxDeptRadioButtons;
		location = new System.Drawing.Point(185, 287);
		groupBoxDeptRadioButtons.Location = location;
		this.GroupBoxDeptRadioButtons.Name = "GroupBoxDeptRadioButtons";
		System.Windows.Forms.GroupBox groupBoxDeptRadioButtons2 = this.GroupBoxDeptRadioButtons;
		size = new System.Drawing.Size(191, 46);
		groupBoxDeptRadioButtons2.Size = size;
		this.GroupBoxDeptRadioButtons.TabIndex = 11;
		this.GroupBoxDeptRadioButtons.TabStop = false;
		this.DeptSpecificRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton deptSpecificRadioButton = this.DeptSpecificRadioButton;
		location = new System.Drawing.Point(125, 19);
		deptSpecificRadioButton.Location = location;
		this.DeptSpecificRadioButton.Name = "DeptSpecificRadioButton";
		System.Windows.Forms.RadioButton deptSpecificRadioButton2 = this.DeptSpecificRadioButton;
		size = new System.Drawing.Size(63, 17);
		deptSpecificRadioButton2.Size = size;
		this.DeptSpecificRadioButton.TabIndex = 1;
		this.DeptSpecificRadioButton.TabStop = true;
		this.DeptSpecificRadioButton.Text = "Specific";
		this.DeptSpecificRadioButton.UseVisualStyleBackColor = true;
		this.DeptAllRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton deptAllRadioButton = this.DeptAllRadioButton;
		location = new System.Drawing.Point(6, 19);
		deptAllRadioButton.Location = location;
		this.DeptAllRadioButton.Name = "DeptAllRadioButton";
		System.Windows.Forms.RadioButton deptAllRadioButton2 = this.DeptAllRadioButton;
		size = new System.Drawing.Size(36, 17);
		deptAllRadioButton2.Size = size;
		this.DeptAllRadioButton.TabIndex = 0;
		this.DeptAllRadioButton.TabStop = true;
		this.DeptAllRadioButton.Text = "All";
		this.DeptAllRadioButton.UseVisualStyleBackColor = true;
		this.LabelDepartments.AutoSize = true;
		System.Windows.Forms.Label labelDepartments = this.LabelDepartments;
		location = new System.Drawing.Point(7, 313);
		labelDepartments.Location = location;
		this.LabelDepartments.Name = "LabelDepartments";
		System.Windows.Forms.Label labelDepartments2 = this.LabelDepartments;
		size = new System.Drawing.Size(58, 13);
		labelDepartments2.Size = size;
		this.LabelDepartments.TabIndex = 10;
		this.LabelDepartments.Text = "Line Items:";
		this.CheckedListBoxKitchen.FormattingEnabled = true;
		System.Windows.Forms.CheckedListBox checkedListBoxKitchen = this.CheckedListBoxKitchen;
		location = new System.Drawing.Point(185, 221);
		checkedListBoxKitchen.Location = location;
		this.CheckedListBoxKitchen.Name = "CheckedListBoxKitchen";
		System.Windows.Forms.CheckedListBox checkedListBoxKitchen2 = this.CheckedListBoxKitchen;
		size = new System.Drawing.Size(191, 64);
		checkedListBoxKitchen2.Size = size;
		this.CheckedListBoxKitchen.TabIndex = 9;
		this.GroupBoxKitchenRadioButtons.Controls.Add(this.KitchenSpecificRadioButton);
		this.GroupBoxKitchenRadioButtons.Controls.Add(this.KitchenAllRadioButton);
		System.Windows.Forms.GroupBox groupBoxKitchenRadioButtons = this.GroupBoxKitchenRadioButtons;
		location = new System.Drawing.Point(185, 169);
		groupBoxKitchenRadioButtons.Location = location;
		this.GroupBoxKitchenRadioButtons.Name = "GroupBoxKitchenRadioButtons";
		System.Windows.Forms.GroupBox groupBoxKitchenRadioButtons2 = this.GroupBoxKitchenRadioButtons;
		size = new System.Drawing.Size(191, 46);
		groupBoxKitchenRadioButtons2.Size = size;
		this.GroupBoxKitchenRadioButtons.TabIndex = 8;
		this.GroupBoxKitchenRadioButtons.TabStop = false;
		this.KitchenSpecificRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton kitchenSpecificRadioButton = this.KitchenSpecificRadioButton;
		location = new System.Drawing.Point(125, 19);
		kitchenSpecificRadioButton.Location = location;
		this.KitchenSpecificRadioButton.Name = "KitchenSpecificRadioButton";
		System.Windows.Forms.RadioButton kitchenSpecificRadioButton2 = this.KitchenSpecificRadioButton;
		size = new System.Drawing.Size(63, 17);
		kitchenSpecificRadioButton2.Size = size;
		this.KitchenSpecificRadioButton.TabIndex = 1;
		this.KitchenSpecificRadioButton.TabStop = true;
		this.KitchenSpecificRadioButton.Text = "Specific";
		this.KitchenSpecificRadioButton.UseVisualStyleBackColor = true;
		this.KitchenAllRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton kitchenAllRadioButton = this.KitchenAllRadioButton;
		location = new System.Drawing.Point(6, 19);
		kitchenAllRadioButton.Location = location;
		this.KitchenAllRadioButton.Name = "KitchenAllRadioButton";
		System.Windows.Forms.RadioButton kitchenAllRadioButton2 = this.KitchenAllRadioButton;
		size = new System.Drawing.Size(36, 17);
		kitchenAllRadioButton2.Size = size;
		this.KitchenAllRadioButton.TabIndex = 0;
		this.KitchenAllRadioButton.TabStop = true;
		this.KitchenAllRadioButton.Text = "All";
		this.KitchenAllRadioButton.UseVisualStyleBackColor = true;
		this.KitchenModeCkeckBox4.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenModeCkeckBox = this.KitchenModeCkeckBox4;
		location = new System.Drawing.Point(185, 139);
		kitchenModeCkeckBox.Location = location;
		this.KitchenModeCkeckBox4.Name = "KitchenModeCkeckBox4";
		System.Windows.Forms.CheckBox kitchenModeCkeckBox2 = this.KitchenModeCkeckBox4;
		size = new System.Drawing.Size(95, 17);
		kitchenModeCkeckBox2.Size = size;
		this.KitchenModeCkeckBox4.TabIndex = 7;
		this.KitchenModeCkeckBox4.Text = "Home Delivery";
		this.KitchenModeCkeckBox4.UseVisualStyleBackColor = true;
		this.KitchenModeCkeckBox3.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenModeCkeckBox3 = this.KitchenModeCkeckBox3;
		location = new System.Drawing.Point(185, 116);
		kitchenModeCkeckBox3.Location = location;
		this.KitchenModeCkeckBox3.Name = "KitchenModeCkeckBox3";
		System.Windows.Forms.CheckBox kitchenModeCkeckBox4 = this.KitchenModeCkeckBox3;
		size = new System.Drawing.Size(80, 17);
		kitchenModeCkeckBox4.Size = size;
		this.KitchenModeCkeckBox3.TabIndex = 6;
		this.KitchenModeCkeckBox3.Text = "Take Away";
		this.KitchenModeCkeckBox3.UseVisualStyleBackColor = true;
		this.KitchenModeCkeckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenModeCkeckBox5 = this.KitchenModeCkeckBox2;
		location = new System.Drawing.Point(185, 93);
		kitchenModeCkeckBox5.Location = location;
		this.KitchenModeCkeckBox2.Name = "KitchenModeCkeckBox2";
		System.Windows.Forms.CheckBox kitchenModeCkeckBox6 = this.KitchenModeCkeckBox2;
		size = new System.Drawing.Size(85, 17);
		kitchenModeCkeckBox6.Size = size;
		this.KitchenModeCkeckBox2.TabIndex = 5;
		this.KitchenModeCkeckBox2.Text = "Quick Serve";
		this.KitchenModeCkeckBox2.UseVisualStyleBackColor = true;
		this.KitchenModeCkeckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenModeCkeckBox7 = this.KitchenModeCkeckBox1;
		location = new System.Drawing.Point(185, 70);
		kitchenModeCkeckBox7.Location = location;
		this.KitchenModeCkeckBox1.Name = "KitchenModeCkeckBox1";
		System.Windows.Forms.CheckBox kitchenModeCkeckBox8 = this.KitchenModeCkeckBox1;
		size = new System.Drawing.Size(60, 17);
		kitchenModeCkeckBox8.Size = size;
		this.KitchenModeCkeckBox1.TabIndex = 4;
		this.KitchenModeCkeckBox1.Text = "Dine In";
		this.KitchenModeCkeckBox1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.KitchenModeCkeckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox kDSNameTextBox = this.KDSNameTextBox;
		location = new System.Drawing.Point(185, 15);
		kDSNameTextBox.Location = location;
		this.KDSNameTextBox.Name = "KDSNameTextBox";
		System.Windows.Forms.TextBox kDSNameTextBox2 = this.KDSNameTextBox;
		size = new System.Drawing.Size(191, 20);
		kDSNameTextBox2.Size = size;
		this.KDSNameTextBox.TabIndex = 3;
		this.LabelKitchen.AutoSize = true;
		System.Windows.Forms.Label labelKitchen = this.LabelKitchen;
		location = new System.Drawing.Point(7, 184);
		labelKitchen.Location = location;
		this.LabelKitchen.Name = "LabelKitchen";
		System.Windows.Forms.Label labelKitchen2 = this.LabelKitchen;
		size = new System.Drawing.Size(46, 13);
		labelKitchen2.Size = size;
		this.LabelKitchen.TabIndex = 2;
		this.LabelKitchen.Text = "Kitchen:";
		this.LabelRestaurantMode.AutoSize = true;
		System.Windows.Forms.Label labelRestaurantMode = this.LabelRestaurantMode;
		location = new System.Drawing.Point(7, 58);
		labelRestaurantMode.Location = location;
		this.LabelRestaurantMode.Name = "LabelRestaurantMode";
		System.Windows.Forms.Label labelRestaurantMode2 = this.LabelRestaurantMode;
		size = new System.Drawing.Size(92, 13);
		labelRestaurantMode2.Size = size;
		this.LabelRestaurantMode.TabIndex = 1;
		this.LabelRestaurantMode.Text = "Restaurant Mode:";
		this.LabelKDSName.AutoSize = true;
		System.Windows.Forms.Label labelKDSName = this.LabelKDSName;
		location = new System.Drawing.Point(7, 18);
		labelKDSName.Location = location;
		this.LabelKDSName.Name = "LabelKDSName";
		System.Windows.Forms.Label labelKDSName2 = this.LabelKDSName;
		size = new System.Drawing.Size(63, 13);
		labelKDSName2.Size = size;
		this.LabelKDSName.TabIndex = 0;
		this.LabelKDSName.Text = "KDS Name:";
		this.tabpgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgRecords.Name = "tabpgRecords";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgRecords;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tabpgRecords;
		size = new System.Drawing.Size(1363, 530);
		tabPage6.Size = size;
		this.tabpgRecords.TabIndex = 1;
		this.tabpgRecords.Text = "Records";
		this.tabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.gridbarMaster);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(7, 6);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(1350, 517);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar obj = this.gridbarMaster;
		location = new System.Drawing.Point(5, 19);
		obj.Location = location;
		this.gridbarMaster.MyGrid = this.grdAllRecords;
		this.gridbarMaster.Name = "gridbarMaster";
		Candela.uiCtrlGridBar obj2 = this.gridbarMaster;
		size = new System.Drawing.Size(1323, 25);
		obj2.Size = size;
		this.gridbarMaster.TabIndex = 9;
		this.gridbarMaster.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(2, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1349, 461);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		location = new System.Drawing.Point(0, 551);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1372, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(1315, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1370, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabKitchen);
		this.KeyPreview = true;
		this.Name = "frmDefKDS";
		this.Text = "KDS Configuration";
		this.TabKitchen.ResumeLayout(false);
		this.tabpgKitchen.ResumeLayout(false);
		this.tabpgKitchen.PerformLayout();
		this.GroupBoxDeptRadioButtons.ResumeLayout(false);
		this.GroupBoxDeptRadioButtons.PerformLayout();
		this.GroupBoxKitchenRadioButtons.ResumeLayout(false);
		this.GroupBoxKitchenRadioButtons.PerformLayout();
		this.tabpgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
				btnSave.Enabled = true;
				btnCancel.Enabled = true;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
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
				ReSetControls();
				if (dt.Rows.Count > 0)
				{
					grdAllRecords_DoubleClick(null, null);
					btnUpdate.Enabled = true;
					btnDelete.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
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
		}
	}

	private bool DataTableHasRecords()
	{
		return dt.Rows.Count > 0;
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			mobjSysConfg = null;
			objModelArray.Clear();
			try
			{
				if (ValidateFields())
				{
					DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						List<object> list = new List<object>();
						list.Add(KDSNameTextBox.Text);
						List<string> list2 = new List<string>();
						if (KitchenModeCkeckBox1.Checked)
						{
							list2.Add(KitchenModeCkeckBox1.Text);
						}
						if (KitchenModeCkeckBox2.Checked)
						{
							list2.Add(KitchenModeCkeckBox2.Text);
						}
						if (KitchenModeCkeckBox3.Checked)
						{
							list2.Add(KitchenModeCkeckBox3.Text);
						}
						if (KitchenModeCkeckBox4.Checked)
						{
							list2.Add(KitchenModeCkeckBox4.Text);
						}
						string item = string.Join(",", list2);
						list.Add(item);
						List<int> list3 = new List<int>();
						List<int> list4 = new List<int>();
						foreach (KitchenItem checkedItem in CheckedListBoxKitchen.CheckedItems)
						{
							list3.Add(checkedItem.Id);
						}
						string text = string.Join(",", list3);
						foreach (DeptItem checkedItem2 in CheckedListBoxDept.CheckedItems)
						{
							list4.Add(checkedItem2.Id);
						}
						string text2 = string.Join(",", list4);
						list.Add(text);
						list.Add(text2);
						list.Add(ShopComboBox.Text);
						list.Add(UserComboBox.Text);
						if (chkIsActive.Checked)
						{
							list.Add(1);
						}
						else
						{
							list.Add(0);
						}
						object[] array = list.ToArray();
						string text3 = Conversions.ToString(array[0]);
						string text4 = Conversions.ToString(array[1]);
						string text5 = Conversions.ToString(array[2]);
						string text6 = Conversions.ToString(array[3]);
						string text7 = Conversions.ToString(array[4]);
						byte b = Conversions.ToByte(array[6]);
						int? num = null;
						if (UserComboBox.SelectedIndex != 0)
						{
							num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(UserComboBox.SelectedValue));
						}
						int num2 = Conversions.ToInteger(ShopComboBox.SelectedValue);
						string cmdText = "INSERT INTO tblDefKDS (ShopId, KdsName, RestaurantModes, KitchenIds, DepartmentIds, IsActive, EnteredDateTime, EnteredUserId, UserId) VALUES (@ShopId, @KdsName, @RestaurantModes, @KitchenIds, @DepartmentIds, @IsActive, @EnteredDateTime, @EnteredUserId, @UserId); SELECT SCOPE_IDENTITY();";
						string cmdText2 = "SELECT COUNT(*) FROM tblDefKDS WHERE KdsName = @KdsName AND ShopId=@ShopId";
						using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
						{
							sqlConnection.Open();
							SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
							try
							{
								using (SqlCommand sqlCommand = new SqlCommand(cmdText2, sqlConnection, sqlTransaction))
								{
									sqlCommand.Parameters.AddWithValue("@KdsName", text3);
									sqlCommand.Parameters.AddWithValue("@ShopId", num2);
									int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
									if (num3 > 0)
									{
										ModUtlGlobalFunctions.ShowInformationMessage("KDS name already exists.");
										sqlTransaction.Rollback();
										result = false;
										return result;
									}
								}
								using SqlCommand sqlCommand2 = new SqlCommand(cmdText, sqlConnection, sqlTransaction);
								sqlCommand2.Parameters.AddWithValue("@ShopId", num2);
								sqlCommand2.Parameters.AddWithValue("@KdsName", text3);
								sqlCommand2.Parameters.AddWithValue("@RestaurantModes", text4);
								sqlCommand2.Parameters.AddWithValue("@KitchenIds", text);
								sqlCommand2.Parameters.AddWithValue("@DepartmentIds", text2);
								sqlCommand2.Parameters.AddWithValue("@IsActive", 1);
								sqlCommand2.Parameters.AddWithValue("@EnteredDateTime", DateTime.Now);
								if (num.HasValue)
								{
									sqlCommand2.Parameters.AddWithValue("@UserId", num.Value);
								}
								else
								{
									sqlCommand2.Parameters.AddWithValue("@UserId", DBNull.Value);
								}
								sqlCommand2.Parameters.AddWithValue("@EnteredUserId", ModUtlVariables.gObjUserInfo.UserID);
								int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand2.ExecuteScalar()));
								string text8 = "INSERT INTO tblDefKDS (KdsID, ShopId, KdsName, RestaurantModes, KitchenIds, DepartmentIds, IsActive, EnteredDateTime, UserId, EnteredUserId) VALUES (@KdsID, @ShopId, @KdsName, @RestaurantModes, @KitchenIds, @DepartmentIds, @IsActive, @EnteredDateTime, @UserId, @EnteredUserId);";
								text8 = text8.Replace("@KdsID", num4.ToString()).Replace("@ShopId", num2.ToString()).Replace("@KdsName", "'" + text3 + "'")
									.Replace("@RestaurantModes", "'" + text4 + "'")
									.Replace("@KitchenIds", "'" + text + "'")
									.Replace("@DepartmentIds", "'" + text2 + "'")
									.Replace("@IsActive", Conversions.ToString(1))
									.Replace("@EnteredDateTime", "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'")
									.Replace("@UserId", num.HasValue ? num.Value.ToString() : "NULL")
									.Replace("@EnteredUserId", ModUtlVariables.gObjUserInfo.UserID.ToString());
								ActivityLog activityLog = new ActivityLog();
								activityLog.ShopID = num2;
								activityLog.TableName = "tblDefKDS";
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQLType = "INSERT";
								activityLog.SQL = text8;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								sqlTransaction.Commit();
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								sqlTransaction.Rollback();
								throw;
							}
						}
						GetAllRecords();
						ReSetControls();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Record saved successfully");
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					GridEXRow currentRow = grdAllRecords.CurrentRow;
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(currentRow.Cells["KDS_ID"].Value));
					string value = Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(currentRow.Cells["shop_id"].Value)));
					string text = "DELETE FROM tblDeFKDS WHERE KdsId= @KdsId";
					using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
					{
						sqlConnection.Open();
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection, sqlTransaction);
						sqlCommand.Parameters.AddWithValue("@KdsId", num);
						int num2 = sqlCommand.ExecuteNonQuery();
						if (num2 > 0)
						{
							ActivityLog activityLog = new ActivityLog();
							activityLog.ShopID = Conversions.ToInteger(value);
							activityLog.TableName = "tblDeFKDS";
							activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							activityLog.SQLType = "DELETE";
							string sQL = text.Replace("@KdsId", num.ToString());
							activityLog.SQL = sQL;
							UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
							sqlTransaction.Commit();
							int num3 = grdAllRecords.Row;
							GetAllRecords();
							grdAllRecords_DoubleClick(null, null);
							if (num3 > grdAllRecords.RowCount - 1)
							{
								num3 = grdAllRecords.RowCount - 1;
							}
							if (num3 >= 0)
							{
								grdAllRecords.Row = num3;
							}
						}
						else
						{
							MessageBox.Show("Record not found or could not be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							sqlTransaction.Rollback();
						}
					}
					ReSetControls();
					btnSave.Enabled = true;
					btnCancel.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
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

	public void ReSetControls(string Condition = "")
	{
		checked
		{
			try
			{
				KitchenModeCkeckBox1.CheckState = CheckState.Checked;
				KitchenModeCkeckBox2.CheckState = CheckState.Checked;
				KitchenModeCkeckBox3.CheckState = CheckState.Checked;
				KitchenModeCkeckBox4.CheckState = CheckState.Checked;
				int num = CheckedListBoxKitchen.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					CheckedListBoxKitchen.SetItemChecked(num2, value: true);
					num2++;
				}
				CheckedListBoxKitchen.Enabled = false;
				int num5 = CheckedListBoxDept.Items.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					CheckedListBoxDept.SetItemChecked(num6, value: true);
					num6++;
				}
				CheckedListBoxDept.Enabled = false;
				KitchenSpecificRadioButton.Checked = false;
				KitchenAllRadioButton.Checked = true;
				DeptSpecificRadioButton.Checked = false;
				DeptAllRadioButton.Checked = true;
				chkIsActive.Visible = false;
				KDSNameTextBox.Text = string.Empty;
				ShopComboBox.SelectedIndex = -1;
				UserComboBox.Text = string.Empty;
				KDSNameTextBox.Enabled = true;
				ShopComboBox.Enabled = true;
				ShopComboBox.SelectedIndex = 0;
				UserComboBox.Enabled = false;
				KDSNameTextBox.Focus();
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public static string GetKDSConfigurationValue(long shopID, string kdsName, string Key)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Key, "EnableFBRIntegration", TextCompare: false) == 0)
			{
				return global::Utility.Utility.GetConfigValueForFBR(Key, checked((int)shopID));
			}
			HashSet<string> hashSet = new HashSet<string>(new string[11]
			{
				"RestaurantModes", "KdsName", "ShopId", "KitchenIds", "DepartmentIds", "UserId", "IsActive", "EnteredDateTime", "EnteredUserId", "EditedDateTime",
				"EditedUserId"
			});
			if (!hashSet.Contains(Key))
			{
				throw new ArgumentException("Invalid column name: " + Key);
			}
			string commandText = "SELECT " + Key + " AS LineItemID FROM tblDefKDS WHERE ShopId = @ShopID AND KdsName = @KdsName";
			SqlParameter[] commandParameters = new SqlParameter[2]
			{
				new SqlParameter("@ShopID", SqlDbType.BigInt)
				{
					Value = shopID
				},
				new SqlParameter("@KdsName", SqlDbType.NVarChar)
				{
					Value = kdsName
				}
			};
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, commandParameters));
			if (objectValue == DBNull.Value || objectValue == null)
			{
				return string.Empty;
			}
			return Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			UtilityDAL.BuildExceptionLog("Error in GetKDSConfigurationValue: " + ex2.Message, Conversions.ToString(shopID), Key, "");
			throw;
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.CurrentRow == null || grdAllRecords.CurrentRow.RowType != RowType.Record || 1 == 0)
				{
					return;
				}
				GridEXRow currentRow = grdAllRecords.CurrentRow;
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(currentRow.Cells["shop_id"].Value));
				string kdsName = Convert.ToString(RuntimeHelpers.GetObjectValue(currentRow.Cells["KDS_Name"].Value));
				string connectionString = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
				if (!connectionString.Contains("Data Source"))
				{
					connectionString = global::Utility.Utility.SymmetricEncryption.Decrypt(connectionString, "f");
				}
				string kDSConfigurationValue = GetKDSConfigurationValue(num, kdsName, "RestaurantModes");
				string[] source = (string.IsNullOrEmpty(kDSConfigurationValue) ? new string[0] : kDSConfigurationValue.Split(','));
				chkIsActive.Visible = true;
				KitchenModeCkeckBox1.CheckState = (source.Contains(KitchenModeCkeckBox1.Text.Trim()) ? CheckState.Checked : CheckState.Unchecked);
				KitchenModeCkeckBox2.CheckState = (source.Contains(KitchenModeCkeckBox2.Text.Trim()) ? CheckState.Checked : CheckState.Unchecked);
				KitchenModeCkeckBox3.CheckState = (source.Contains(KitchenModeCkeckBox3.Text.Trim()) ? CheckState.Checked : CheckState.Unchecked);
				KitchenModeCkeckBox4.CheckState = (source.Contains(KitchenModeCkeckBox4.Text.Trim()) ? CheckState.Checked : CheckState.Unchecked);
				string kDSConfigurationValue2 = GetKDSConfigurationValue(num, kdsName, "KitchenIds");
				string[] array = (string.IsNullOrEmpty(kDSConfigurationValue2) ? new string[0] : kDSConfigurationValue2.Split(','));
				CheckedListBoxKitchen.Enabled = true;
				int num2 = CheckedListBoxKitchen.Items.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					KitchenItem kitchenItem = (KitchenItem)CheckedListBoxKitchen.Items[num3];
					CheckedListBoxKitchen.SetItemChecked(num3, array.Contains(kitchenItem.Id.ToString()));
					num3++;
				}
				if (array.Length == CheckedListBoxKitchen.Items.Count)
				{
					CheckedListBoxKitchen.Enabled = false;
					KitchenAllRadioButton.Checked = true;
				}
				else
				{
					KitchenSpecificRadioButton.Checked = true;
				}
				string kDSConfigurationValue3 = GetKDSConfigurationValue(num, kdsName, "DepartmentIds");
				string[] array2 = (string.IsNullOrEmpty(kDSConfigurationValue3) ? new string[0] : kDSConfigurationValue3.Split(','));
				CheckedListBoxDept.Enabled = true;
				int num6 = CheckedListBoxDept.Items.Count - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					DeptItem deptItem = (DeptItem)CheckedListBoxDept.Items[num7];
					CheckedListBoxDept.SetItemChecked(num7, array2.Contains(deptItem.Id.ToString()));
					num7++;
				}
				if (array2.Length == CheckedListBoxDept.Items.Count)
				{
					CheckedListBoxDept.Enabled = false;
					DeptAllRadioButton.Checked = true;
				}
				else
				{
					DeptSpecificRadioButton.Checked = true;
				}
				string kDSConfigurationValue4 = GetKDSConfigurationValue(num, kdsName, "IsActive");
				if (!string.IsNullOrEmpty(kDSConfigurationValue4))
				{
					bool flag = Convert.ToInt32(kDSConfigurationValue4) == 1;
					chkIsActive.CheckState = (flag ? CheckState.Checked : CheckState.Unchecked);
				}
				else
				{
					chkIsActive.CheckState = CheckState.Unchecked;
				}
				KDSNameTextBox.Text = GetKDSConfigurationValue(num, kdsName, "KdsName");
				int num9 = Convert.ToInt32(GetKDSConfigurationValue(num, kdsName, "ShopId"));
				ShopComboBox.SelectedValue = num9;
				UserComboBox.Enabled = true;
				string kDSConfigurationValue5 = GetKDSConfigurationValue(num, kdsName, "UserId");
				ShopComboBox.Enabled = false;
				int num10 = 0;
				if ((!string.IsNullOrEmpty(kDSConfigurationValue5) && Versioned.IsNumeric(kDSConfigurationValue5)) ? true : false)
				{
					num10 = Convert.ToInt32(kDSConfigurationValue5);
				}
				if (num10 > 0)
				{
					DataTable usersFromDatabase = GetUsersFromDatabase(num9);
					UserComboBox.DataSource = usersFromDatabase;
					UserComboBox.DisplayMember = "User_name";
					UserComboBox.ValueMember = "User_id";
					UserComboBox.SelectedValue = num10;
				}
				else
				{
					UserComboBox.SelectedIndex = 0;
				}
				TabKitchen.SelectedTab = TabKitchen.TabPages["tabpgKitchen"];
				btnNew.Enabled = true;
				btnDelete.Enabled = true;
				btnUpdate.Enabled = true;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error handling selection change: " + ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["Update"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			if (mobjControlList["Save"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["Delete"] == null)
			{
				btnDelete.Enabled = false;
			}
			else
			{
				btnDelete.Enabled = true;
			}
			if (mobjControlList["Export"] == null)
			{
				gridbarMaster.btnExport.Enabled = false;
				gridbarMaster.btnCSV.Enabled = false;
			}
			if (mobjControlList["Print"] == null)
			{
				gridbarMaster.btnPrint.Enabled = false;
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
		throw new NotImplementedException();
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void TabKitchen_SelectedIndexChanged(object sender, EventArgs e)
	{
		UpdateButtonState();
	}

	private void UpdateButtonState()
	{
		switch (TabKitchen.SelectedIndex)
		{
		case 1:
			DisableRecordButtons();
			break;
		case 0:
			btnSave.Enabled = true;
			btnNew.Enabled = true;
			btnCancel.Enabled = true;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			break;
		}
	}

	private void DisableRecordButtons()
	{
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnCancel.Enabled = false;
		btnNew.Enabled = false;
	}

	public DataTable GetAllRecordsFromDatabase()
	{
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				string selectCommandText = "SELECT tblDefKDS.KdsId AS KDS_ID, tblDefShops.shop_id, tblDefShops.shop_name AS Shop, tblDefKDS.KdsName AS KDS_Name, tblDefKDS.RestaurantModes AS Restaurant_Modes, tblDefKDS.KitchenIds AS Kitchen_Ids, tblDefKDS.DepartmentIds AS Department_Ids, tblDefKDS.UserId AS User_Id, tblDefKDS.IsActive AS Is_Active, tblDefKDS.EnteredDateTime AS Entered_Time, tblDefKDS.EnteredUserId AS Entered_User, tblDefKDS.EditedDateTime AS Edit_Time, tblDefKDS.EditedUserId AS Edit_User FROM tblDefKDS JOIN tblDefShops ON tblDefShops.shop_id = tblDefKDS.ShopId;";
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR))
				{
					sqlDataAdapter.Fill(dataTable);
				}
				if (!dataTable.Columns.Contains("Kitchen"))
				{
					dataTable.Columns.Add("Kitchen", typeof(string));
				}
				if (!dataTable.Columns.Contains("Line_Items"))
				{
					dataTable.Columns.Add("Line_Items", typeof(string));
				}
				if (!dataTable.Columns.Contains("User"))
				{
					dataTable.Columns.Add("User", typeof(string));
				}
				foreach (DataRow row in dataTable.Rows)
				{
					string[] array = row["Kitchen_Ids"].ToString().Split(',');
					string[] array2 = row["Department_Ids"].ToString().Split(',');
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					string[] array3 = array;
					for (int i = 0; i < array3.Length; i++)
					{
						string text = array3[i];
						text = text.Trim();
						if (!string.IsNullOrEmpty(text))
						{
							string kitchenName = GetKitchenName(text);
							if (!string.IsNullOrEmpty(kitchenName))
							{
								list.Add(kitchenName);
							}
						}
					}
					string[] array4 = array2;
					for (int j = 0; j < array4.Length; j++)
					{
						string text2 = array4[j];
						text2 = text2.Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							string departmentName = GetDepartmentName(text2);
							if (!string.IsNullOrEmpty(departmentName))
							{
								list2.Add(departmentName);
							}
						}
					}
					row["Kitchen"] = string.Join(", ", list);
					row["Line_Items"] = string.Join(", ", list2);
					if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["User_Id"])) && !string.IsNullOrEmpty(row["User_Id"].ToString())) ? true : false)
					{
						string userId = row["User_Id"].ToString().Trim();
						string userName = GetUserName(userId);
						row["User"] = userName;
					}
					else
					{
						row["User"] = string.Empty;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return dataTable;
		}
	}

	private string GetUserName(string userId)
	{
		string result = string.Empty;
		string cmdText = "SELECT User_name FROM TblSecurityUser WHERE User_id = @UserId";
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@UserId", userId);
			sqlConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				result = objectValue.ToString();
			}
		}
		return result;
	}

	private string GetKitchenName(string kitchenId)
	{
		string result = string.Empty;
		string cmdText = "SELECT KitchenName FROM tblDefKitchens WHERE KitchenId = @KitchenId";
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@KitchenId", kitchenId);
			sqlConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				result = objectValue.ToString();
			}
		}
		return result;
	}

	private string GetDepartmentName(string departmentId)
	{
		string result = string.Empty;
		string cmdText = "SELECT field_name FROM tblDefLineItems WHERE line_item_id = @DepartmentId";
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@DepartmentId", departmentId);
			sqlConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				result = objectValue.ToString();
			}
		}
		return result;
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			dt = GetAllRecordsFromDatabase();
			if (dt.Rows.Count >= 0)
			{
				if (!dt.Columns.Contains("Active"))
				{
					dt.Columns.Add("Active", typeof(bool));
				}
				foreach (DataRow row in dt.Rows)
				{
					row["Active"] = RuntimeHelpers.GetObjectValue(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Is_Active"], 1, TextCompare: false));
				}
			}
			grdAllRecords.DataSource = dt;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.DoubleClick += grdAllRecords_DoubleClick;
			grdAllRecords.RootTable.Columns["Active"].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns["shop_id"].Visible = false;
			grdAllRecords.RootTable.Columns["Is_Active"].Visible = false;
			grdAllRecords.RootTable.Columns["Entered_Time"].Visible = false;
			grdAllRecords.RootTable.Columns["Edit_Time"].Visible = false;
			grdAllRecords.RootTable.Columns["Entered_User"].Visible = false;
			grdAllRecords.RootTable.Columns["Edit_User"].Visible = false;
			grdAllRecords.RootTable.Columns["Kitchen_Ids"].Visible = false;
			grdAllRecords.RootTable.Columns["Department_Ids"].Visible = false;
			grdAllRecords.RootTable.Columns["User_Id"].Visible = false;
			grdAllRecords.RootTable.Columns["KDS_ID"].Visible = false;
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

	private void Form1_KeyDown(object sender, KeyEventArgs e)
	{
		if (!e.Control)
		{
			return;
		}
		switch ((int)e.KeyCode)
		{
		case 85:
			if (btnDelete.Enabled)
			{
				btnUpdate.Focus();
				UserComboBox.Validating += UserComboBox_Validating;
				Update();
			}
			break;
		case 88:
			Close();
			break;
		case 69:
			if (btnSave.Enabled)
			{
				ReSetControls();
				if (dt.Rows.Count > 0)
				{
					grdAllRecords_DoubleClick(null, null);
					btnUpdate.Enabled = true;
					btnDelete.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
			}
			break;
		case 68:
			if (btnUpdate.Enabled)
			{
				Delete();
			}
			break;
		case 83:
			if (btnCancel.Enabled)
			{
				btnSave.Focus();
				ShopComboBox.Validating += ShopComboBox_Validating;
				UserComboBox.Validating += UserComboBox_Validating;
				Save();
			}
			break;
		case 78:
			ReSetControls();
			btnSave.Enabled = true;
			btnCancel.Enabled = true;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			break;
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 76:
		case 77:
		case 79:
		case 80:
		case 81:
		case 82:
		case 84:
		case 86:
		case 87:
			break;
		}
	}

	private void frmKitchenDisplay_Load(object sender, EventArgs e)
	{
		try
		{
			KeyPreview = true;
			FillCheckedListBox();
			GetAllRecords();
			FillRadioButton();
			FillCombos();
			ReSetControls();
			btnCancel.Enabled = true;
			btnSave.Enabled = true;
			btnNew.Enabled = true;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			KDSNameTextBox.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable GetKitchensFromDatabase()
	{
		string selectCommandText = "SELECT KitchenId, KitchenName FROM tblDefKitchens WHERE IsActive=1";
		DataTable dataTable = new DataTable();
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error retrieving data: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	private DataTable GetDepartmentsFromDatabase()
	{
		string selectCommandText = "SELECT line_item_id, field_name FROM tblDefLineItems";
		DataTable dataTable = new DataTable();
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error retrieving data: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	private DataTable GetShopsFromDatabase()
	{
		DataTable dataTable = new DataTable();
		try
		{
			dataTable = new DeliveryManDAL().GetShops();
			DataRow dataRow = dataTable.NewRow();
			dataRow["ShopID"] = 0;
			dataRow["ShopName"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error retrieving data: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	private DataTable GetUsersFromDatabase(int shopId = 0)
	{
		DataTable dataTable = new DataTable();
		if (shopId > 0)
		{
			string selectCommandText = "SELECT User_name, User_id FROM tblSecurityUser WHERE shop_id = @shopId";
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				if (shopId > 0)
				{
					sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@shopId", shopId);
				}
				sqlDataAdapter.Fill(dataTable);
				DataRow dataRow = dataTable.NewRow();
				dataRow["User_name"] = "---Select---";
				dataRow["User_id"] = DBNull.Value;
				dataTable.Rows.InsertAt(dataRow, 0);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error retrieving data: " + ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		return dataTable;
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			ShopComboBox.SelectedIndexChanged -= ShopComboBox_SelectedIndexChanged;
			DataTable shopsFromDatabase = GetShopsFromDatabase();
			ShopComboBox.DataSource = shopsFromDatabase;
			ShopComboBox.DisplayMember = "ShopName";
			ShopComboBox.ValueMember = "ShopID";
			if (shopsFromDatabase.Rows.Count > 0)
			{
				ShopComboBox.SelectedIndex = 0;
			}
			ShopComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			ShopComboBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in shopsFromDatabase.Rows)
			{
				autoCompleteStringCollection.Add(row["ShopName"].ToString());
			}
			ShopComboBox.AutoCompleteCustomSource = autoCompleteStringCollection;
			ShopComboBox.Validating += ShopComboBox_Validating;
			ShopComboBox.SelectedIndexChanged += ShopComboBox_SelectedIndexChanged;
			FillUsersComboBox();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error filling comboboxes: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	private void ShopComboBox_Validating(object sender, CancelEventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		bool flag = false;
		DataTable shopsFromDatabase = GetShopsFromDatabase();
		foreach (DataRow row in shopsFromDatabase.Rows)
		{
			if (string.Equals(row["ShopName"].ToString(), ShopComboBox.Text, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				comboBox.SelectedValue = RuntimeHelpers.GetObjectValue(row["ShopID"]);
				break;
			}
		}
		if (comboBox.SelectedValue == null || comboBox.SelectedIndex == 0)
		{
			comboBox.SelectedIndex = 0;
			if (btnSave.Enabled)
			{
				btnSave.Focus();
			}
			else
			{
				btnUpdate.Focus();
			}
			UserComboBox.Enabled = false;
		}
		else
		{
			UserComboBox.Enabled = true;
		}
		if (!flag)
		{
			comboBox.SelectedIndex = 0;
		}
	}

	private void FillUsersComboBox()
	{
		try
		{
			if ((ShopComboBox.SelectedValue != null && ShopComboBox.SelectedValue != DBNull.Value && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(ShopComboBox.SelectedValue)) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(ShopComboBox.SelectedValue)) > 0) ? true : false)
			{
				int shopId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(ShopComboBox.SelectedValue));
				DataTable usersFromDatabase = GetUsersFromDatabase(shopId);
				UserComboBox.DataSource = usersFromDatabase;
				UserComboBox.DisplayMember = "User_name";
				UserComboBox.ValueMember = "User_id";
				UserComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
				UserComboBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (DataRow row in usersFromDatabase.Rows)
				{
					autoCompleteStringCollection.Add(row["User_name"].ToString());
				}
				UserComboBox.AutoCompleteCustomSource = autoCompleteStringCollection;
				UserComboBox.Validating += UserComboBox_Validating;
				UserComboBox.SelectedIndexChanged += UserComboBox_SelectedIndexChanged;
				UserComboBox.Enabled = true;
			}
			else
			{
				UserComboBox.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error filling UserComboBox: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UserComboBox_Validating(object sender, CancelEventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		bool flag = false;
		DataTable usersFromDatabase = GetUsersFromDatabase(Convert.ToInt32(RuntimeHelpers.GetObjectValue(ShopComboBox.SelectedValue)));
		if (btnSave.Enabled)
		{
			btnSave.Focus();
		}
		else
		{
			btnUpdate.Focus();
		}
		foreach (DataRow row in usersFromDatabase.Rows)
		{
			if (string.Equals(row["User_name"].ToString(), comboBox.Text, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				comboBox.SelectedValue = RuntimeHelpers.GetObjectValue(row["User_id"]);
				break;
			}
		}
		if (!flag)
		{
			if (ShopComboBox.SelectedIndex != 0)
			{
				comboBox.SelectedIndex = 0;
			}
			else
			{
				comboBox.SelectedIndex = -1;
			}
		}
	}

	private void UserComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		if (comboBox.SelectedIndex >= 0)
		{
			comboBox.Text = comboBox.GetItemText(RuntimeHelpers.GetObjectValue(comboBox.SelectedItem));
		}
	}

	private void ShopComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		if (comboBox.SelectedIndex >= 0)
		{
			comboBox.Text = comboBox.GetItemText(RuntimeHelpers.GetObjectValue(comboBox.SelectedItem));
		}
		FillUsersComboBox();
	}

	private void CheckAllItems(CheckedListBox clb)
	{
		checked
		{
			int num = clb.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					clb.SetItemChecked(num2, value: true);
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void UncheckAllItems(CheckedListBox clb)
	{
	}

	private void FillRadioButton()
	{
		KitchenAllRadioButton.Checked = true;
		CheckAllItems(CheckedListBoxKitchen);
		CheckedListBoxKitchen.Visible = false;
		DeptAllRadioButton.Checked = true;
		CheckAllItems(CheckedListBoxDept);
		CheckedListBoxDept.Visible = false;
	}

	private void radioButtonAllKitchens_CheckedChanged(object sender, EventArgs e)
	{
		if (KitchenAllRadioButton.Checked)
		{
			CheckAllItems(CheckedListBoxKitchen);
			CheckedListBoxKitchen.Visible = false;
		}
	}

	private void radioButtonSpecificKitchens_CheckedChanged(object sender, EventArgs e)
	{
		if (KitchenSpecificRadioButton.Checked)
		{
			CheckedListBoxKitchen.Enabled = true;
			CheckedListBoxKitchen.Visible = true;
			UncheckAllItems(CheckedListBoxKitchen);
		}
	}

	private void radioButtonAllDepartments_CheckedChanged(object sender, EventArgs e)
	{
		if (DeptAllRadioButton.Checked)
		{
			CheckAllItems(CheckedListBoxDept);
			CheckedListBoxDept.Visible = false;
		}
	}

	private void radioButtonSpecificDepartments_CheckedChanged(object sender, EventArgs e)
	{
		if (DeptSpecificRadioButton.Checked)
		{
			CheckedListBoxDept.Enabled = true;
			UncheckAllItems(CheckedListBoxDept);
			CheckedListBoxDept.Visible = true;
		}
	}

	public void FillCheckedListBox()
	{
		try
		{
			DataTable kitchensFromDatabase = GetKitchensFromDatabase();
			CheckedListBoxKitchen.Items.Clear();
			foreach (DataRow row in kitchensFromDatabase.Rows)
			{
				int id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["KitchenId"]));
				string name = row["KitchenName"].ToString();
				CheckedListBoxKitchen.Items.Add(new KitchenItem(id, name), isChecked: false);
			}
			DataTable departmentsFromDatabase = GetDepartmentsFromDatabase();
			CheckedListBoxDept.Items.Clear();
			foreach (DataRow row2 in departmentsFromDatabase.Rows)
			{
				int id2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["line_item_id"]));
				string name2 = row2["field_name"].ToString();
				CheckedListBoxDept.Items.Add(new DeptItem(id2, name2), isChecked: false);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error filling CheckedListBox: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool ValidateFields()
	{
		if (string.IsNullOrWhiteSpace(KDSNameTextBox.Text))
		{
			MessageBox.Show("Please enter a valid KDS Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			KDSNameTextBox.Focus();
			return false;
		}
		if (string.IsNullOrWhiteSpace(ShopComboBox.Text) || ShopComboBox.SelectedIndex == 0)
		{
			MessageBox.Show("Please select a valid Shop ", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ShopComboBox.Focus();
			return false;
		}
		if ((!KitchenModeCkeckBox1.Checked && !KitchenModeCkeckBox2.Checked && !KitchenModeCkeckBox3.Checked && !KitchenModeCkeckBox4.Checked) ? true : false)
		{
			MessageBox.Show("Please select at least one Restaurant Mode.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (CheckedListBoxDept.CheckedItems.Count == 0)
		{
			MessageBox.Show("Please select at least one Line Item.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		return true;
	}

	public string GetCheckedKitchenIds()
	{
		List<int> list = new List<int>();
		KeyValuePair<int, string> keyValuePair = default(KeyValuePair<int, string>);
		foreach (object checkedItem in CheckedListBoxKitchen.CheckedItems)
		{
			list.Add(((checkedItem != null) ? ((KeyValuePair<int, string>)checkedItem) : keyValuePair).Key);
		}
		return string.Join(",", list);
	}

	public string GetCheckedDepartmentIds()
	{
		List<int> list = new List<int>();
		KeyValuePair<int, string> keyValuePair = default(KeyValuePair<int, string>);
		foreach (object checkedItem in CheckedListBoxDept.CheckedItems)
		{
			list.Add(((checkedItem != null) ? ((KeyValuePair<int, string>)checkedItem) : keyValuePair).Key);
		}
		return string.Join(",", list);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			mobjSysConfg = null;
			objModelArray.Clear();
			try
			{
				if (ValidateFields())
				{
					DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						List<object> list = new List<object>();
						list.Add(KDSNameTextBox.Text);
						List<string> list2 = new List<string>();
						if (KitchenModeCkeckBox1.Checked)
						{
							list2.Add(KitchenModeCkeckBox1.Text);
						}
						if (KitchenModeCkeckBox2.Checked)
						{
							list2.Add(KitchenModeCkeckBox2.Text);
						}
						if (KitchenModeCkeckBox3.Checked)
						{
							list2.Add(KitchenModeCkeckBox3.Text);
						}
						if (KitchenModeCkeckBox4.Checked)
						{
							list2.Add(KitchenModeCkeckBox4.Text);
						}
						string item = string.Join(",", list2);
						list.Add(item);
						List<int> list3 = new List<int>();
						List<int> list4 = new List<int>();
						foreach (KitchenItem checkedItem in CheckedListBoxKitchen.CheckedItems)
						{
							list3.Add(checkedItem.Id);
						}
						string text = string.Join(",", list3);
						foreach (DeptItem checkedItem2 in CheckedListBoxDept.CheckedItems)
						{
							list4.Add(checkedItem2.Id);
						}
						string text2 = string.Join(",", list4);
						list.Add(text);
						list.Add(text2);
						list.Add(ShopComboBox.Text);
						list.Add(UserComboBox.Text);
						if (chkIsActive.Checked)
						{
							list.Add(1);
						}
						else
						{
							list.Add(0);
						}
						object[] array = list.ToArray();
						string text3 = Conversions.ToString(array[0]);
						string text4 = Conversions.ToString(array[1]);
						string text5 = Conversions.ToString(array[2]);
						string text6 = Conversions.ToString(array[3]);
						string text7 = Conversions.ToString(array[4]);
						byte b = Conversions.ToByte(array[6]);
						int? num = null;
						if (UserComboBox.SelectedIndex != 0)
						{
							num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(UserComboBox.SelectedValue));
						}
						int num2 = Conversions.ToInteger(ShopComboBox.SelectedValue);
						GridEXRow currentRow = grdAllRecords.CurrentRow;
						int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(currentRow.Cells["KDS_ID"].Value));
						string text8 = "UPDATE tblDefKDS SET KdsName = @KdsName,     RestaurantModes = @RestaurantModes,     KitchenIds = @KitchenIds,     DepartmentIds = @DepartmentIds,     IsActive = @IsActive,     EditedDateTime = @EditedDateTime,     EditedUserId = @EditedUserId,     UserId = @UserId WHERE KdsId= @KdsId;";
						string cmdText = "SELECT COUNT(*) FROM tblDefKDS WHERE KdsName = @KdsName AND ShopId=@ShopId AND KdsId <> @KdsId";
						using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
						{
							sqlConnection.Open();
							SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
							try
							{
								using (SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection, sqlTransaction))
								{
									sqlCommand.Parameters.AddWithValue("@KdsName", text3);
									sqlCommand.Parameters.AddWithValue("@ShopId", num2);
									sqlCommand.Parameters.AddWithValue("@KdsId", num3);
									int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
									if (num4 > 0)
									{
										ModUtlGlobalFunctions.ShowInformationMessage("KDS name already exists.");
										sqlTransaction.Rollback();
										result = false;
										return result;
									}
								}
								using SqlCommand sqlCommand2 = new SqlCommand(text8, sqlConnection, sqlTransaction);
								sqlCommand2.Parameters.AddWithValue("@ShopId", num2);
								sqlCommand2.Parameters.AddWithValue("@KdsName", text3);
								sqlCommand2.Parameters.AddWithValue("@RestaurantModes", text4);
								sqlCommand2.Parameters.AddWithValue("@KitchenIds", text);
								sqlCommand2.Parameters.AddWithValue("@DepartmentIds", text2);
								sqlCommand2.Parameters.AddWithValue("@IsActive", b);
								sqlCommand2.Parameters.AddWithValue("@EditedDateTime", DateTime.Now);
								sqlCommand2.Parameters.AddWithValue("@KdsId", num3);
								if (num.HasValue)
								{
									sqlCommand2.Parameters.AddWithValue("@UserId", num.Value);
								}
								else
								{
									sqlCommand2.Parameters.AddWithValue("@UserId", DBNull.Value);
								}
								sqlCommand2.Parameters.AddWithValue("@EditedUserId", ModUtlVariables.gObjUserInfo.UserID);
								int num5 = sqlCommand2.ExecuteNonQuery();
								string sQL = text8.Replace("@ShopId", num2.ToString()).Replace("@KdsId", num3.ToString()).Replace("@KdsName", "'" + text3 + "'")
									.Replace("@RestaurantModes", "'" + text4 + "'")
									.Replace("@KitchenIds", "'" + text + "'")
									.Replace("@DepartmentIds", "'" + text2 + "'")
									.Replace("@IsActive", b.ToString())
									.Replace("@EditedDateTime", "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'")
									.Replace("@UserId", num.HasValue ? num.Value.ToString() : "NULL")
									.Replace("@EditedUserId", ModUtlVariables.gObjUserInfo.UserID.ToString());
								ActivityLog activityLog = new ActivityLog();
								activityLog.ShopID = num2;
								activityLog.TableName = "tblDefKDS";
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQLType = "UPDATE";
								activityLog.SQL = sQL;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								sqlTransaction.Commit();
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								sqlTransaction.Rollback();
								throw;
							}
						}
						GetAllRecords();
						ReSetControls();
						btnSave.Enabled = true;
						btnCancel.Enabled = true;
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
						btnUpdate.Enabled = false;
						btnDelete.Enabled = false;
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}
}
