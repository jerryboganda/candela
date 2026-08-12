using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAutoBackup : Form, IGeneral
{
	private enum grdFullBackups
	{
		ID,
		SubDirectory
	}

	private enum grdTransBackups
	{
		ID,
		SubDirectory
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("TabPgSummary")]
	private TabControl _TabPgSummary;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMins")]
	private NumericUpDown _txtMins;

	[AccessedThroughProperty("BackupLocation")]
	private FolderBrowserDialog _BackupLocation;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnBackuplocation")]
	private Button _btnBackuplocation;

	[AccessedThroughProperty("lblDefaultBackupPath")]
	private Label _lblDefaultBackupPath;

	[AccessedThroughProperty("txtDefaultBackupPath")]
	private TextBox _txtDefaultBackupPath;

	[AccessedThroughProperty("dtpTime3")]
	private DateTimePicker _dtpTime3;

	[AccessedThroughProperty("dtpTime2")]
	private DateTimePicker _dtpTime2;

	[AccessedThroughProperty("dtpTime1")]
	private DateTimePicker _dtpTime1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("tabpgBackupSchedule")]
	private TabPage _tabpgBackupSchedule;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grpWeeklyFull")]
	private GroupBox _grpWeeklyFull;

	[AccessedThroughProperty("grpFullBackup")]
	private GroupBox _grpFullBackup;

	[AccessedThroughProperty("cmbFullBackup")]
	private ComboBox _cmbFullBackup;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblRecursEvery")]
	private Label _lblRecursEvery;

	[AccessedThroughProperty("dtpFullBackup")]
	private DateTimePicker _dtpFullBackup;

	[AccessedThroughProperty("lblRecurs")]
	private Label _lblRecurs;

	[AccessedThroughProperty("txtRecurFull")]
	private NumericUpDown _txtRecurFull;

	[AccessedThroughProperty("chkSunday")]
	private CheckBox _chkSunday;

	[AccessedThroughProperty("chkTuesday")]
	private CheckBox _chkTuesday;

	[AccessedThroughProperty("chkSaturday")]
	private CheckBox _chkSaturday;

	[AccessedThroughProperty("chkMonday")]
	private CheckBox _chkMonday;

	[AccessedThroughProperty("chkFriday")]
	private CheckBox _chkFriday;

	[AccessedThroughProperty("chkWednesday")]
	private CheckBox _chkWednesday;

	[AccessedThroughProperty("chkThursday")]
	private CheckBox _chkThursday;

	[AccessedThroughProperty("grpMonthlyFull")]
	private GroupBox _grpMonthlyFull;

	[AccessedThroughProperty("lbleveryday")]
	private Label _lbleveryday;

	[AccessedThroughProperty("txtDayFull")]
	private NumericUpDown _txtDayFull;

	[AccessedThroughProperty("lblEveryMonth")]
	private Label _lblEveryMonth;

	[AccessedThroughProperty("txtMonthsDayFull")]
	private NumericUpDown _txtMonthsDayFull;

	[AccessedThroughProperty("rdoTheFull")]
	private RadioButton _rdoTheFull;

	[AccessedThroughProperty("rdoDayFull")]
	private RadioButton _rdoDayFull;

	[AccessedThroughProperty("lblMonths")]
	private Label _lblMonths;

	[AccessedThroughProperty("txtMonthsTheFull")]
	private NumericUpDown _txtMonthsTheFull;

	[AccessedThroughProperty("lblevery")]
	private Label _lblevery;

	[AccessedThroughProperty("cmbDayFull")]
	private ComboBox _cmbDayFull;

	[AccessedThroughProperty("cmbWeekFull")]
	private ComboBox _cmbWeekFull;

	[AccessedThroughProperty("btnFullBackup")]
	private Button _btnFullBackup;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnTransBackup")]
	private Button _btnTransBackup;

	[AccessedThroughProperty("grpMonthlyTrans")]
	private GroupBox _grpMonthlyTrans;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtMonthsTheTrans")]
	private NumericUpDown _txtMonthsTheTrans;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbDayTrans")]
	private ComboBox _cmbDayTrans;

	[AccessedThroughProperty("cmbWeekTrans")]
	private ComboBox _cmbWeekTrans;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtDayTrans")]
	private NumericUpDown _txtDayTrans;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtMonthsDayTrans")]
	private NumericUpDown _txtMonthsDayTrans;

	[AccessedThroughProperty("rdoTheTrans")]
	private RadioButton _rdoTheTrans;

	[AccessedThroughProperty("rdoDayTrans")]
	private RadioButton _rdoDayTrans;

	[AccessedThroughProperty("dtpTransBackupEnd")]
	private DateTimePicker _dtpTransBackupEnd;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("grpWeeklyTrans")]
	private GroupBox _grpWeeklyTrans;

	[AccessedThroughProperty("chkSun")]
	private CheckBox _chkSun;

	[AccessedThroughProperty("chkTue")]
	private CheckBox _chkTue;

	[AccessedThroughProperty("chkSat")]
	private CheckBox _chkSat;

	[AccessedThroughProperty("chkMon")]
	private CheckBox _chkMon;

	[AccessedThroughProperty("chkFri")]
	private CheckBox _chkFri;

	[AccessedThroughProperty("chkWed")]
	private CheckBox _chkWed;

	[AccessedThroughProperty("chkThu")]
	private CheckBox _chkThu;

	[AccessedThroughProperty("txtRecurTrans")]
	private NumericUpDown _txtRecurTrans;

	[AccessedThroughProperty("cmbTransBackup")]
	private ComboBox _cmbTransBackup;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("btnIndexOptimization")]
	private Button _btnIndexOptimization;

	[AccessedThroughProperty("grpMonthlyIO")]
	private GroupBox _grpMonthlyIO;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("txtMonthsTheIO")]
	private NumericUpDown _txtMonthsTheIO;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("cmbDayIO")]
	private ComboBox _cmbDayIO;

	[AccessedThroughProperty("cmbWeekIO")]
	private ComboBox _cmbWeekIO;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("txtDayIO")]
	private NumericUpDown _txtDayIO;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("txtMonthsDayIO")]
	private NumericUpDown _txtMonthsDayIO;

	[AccessedThroughProperty("rdoTheIO")]
	private RadioButton _rdoTheIO;

	[AccessedThroughProperty("rdoDayIO")]
	private RadioButton _rdoDayIO;

	[AccessedThroughProperty("grpWeeklyIO")]
	private GroupBox _grpWeeklyIO;

	[AccessedThroughProperty("chkSunIO")]
	private CheckBox _chkSunIO;

	[AccessedThroughProperty("chkTueIO")]
	private CheckBox _chkTueIO;

	[AccessedThroughProperty("chkSatIO")]
	private CheckBox _chkSatIO;

	[AccessedThroughProperty("chkMonIO")]
	private CheckBox _chkMonIO;

	[AccessedThroughProperty("chkFriIO")]
	private CheckBox _chkFriIO;

	[AccessedThroughProperty("chkWedIO")]
	private CheckBox _chkWedIO;

	[AccessedThroughProperty("chkThuIO")]
	private CheckBox _chkThuIO;

	[AccessedThroughProperty("dtpIO")]
	private DateTimePicker _dtpIO;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("txtRecurIO")]
	private NumericUpDown _txtRecurIO;

	[AccessedThroughProperty("cmbIO")]
	private ComboBox _cmbIO;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnIntegrityCheck")]
	private Button _btnIntegrityCheck;

	[AccessedThroughProperty("grpmonthlyIC")]
	private GroupBox _grpmonthlyIC;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtMonthsTheIC")]
	private NumericUpDown _txtMonthsTheIC;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("cmbDayIC")]
	private ComboBox _cmbDayIC;

	[AccessedThroughProperty("cmbWeekIC")]
	private ComboBox _cmbWeekIC;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtDayIC")]
	private NumericUpDown _txtDayIC;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtMonthsDayIC")]
	private NumericUpDown _txtMonthsDayIC;

	[AccessedThroughProperty("rdoTheIC")]
	private RadioButton _rdoTheIC;

	[AccessedThroughProperty("rdoDayIC")]
	private RadioButton _rdoDayIC;

	[AccessedThroughProperty("grpweeklyIC")]
	private GroupBox _grpweeklyIC;

	[AccessedThroughProperty("chkSunIC")]
	private CheckBox _chkSunIC;

	[AccessedThroughProperty("chkTueIC")]
	private CheckBox _chkTueIC;

	[AccessedThroughProperty("chkSatIC")]
	private CheckBox _chkSatIC;

	[AccessedThroughProperty("chkMonIC")]
	private CheckBox _chkMonIC;

	[AccessedThroughProperty("chkFriIC")]
	private CheckBox _chkFriIC;

	[AccessedThroughProperty("chkWedIC")]
	private CheckBox _chkWedIC;

	[AccessedThroughProperty("chkThuIC")]
	private CheckBox _chkThuIC;

	[AccessedThroughProperty("dtpIC")]
	private DateTimePicker _dtpIC;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("txtRecurIC")]
	private NumericUpDown _txtRecurIC;

	[AccessedThroughProperty("cmbIC")]
	private ComboBox _cmbIC;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("btnGenerateScripts")]
	private Button _btnGenerateScripts;

	[AccessedThroughProperty("tabPgBackupRestore")]
	private TabPage _tabPgBackupRestore;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtTransPath")]
	private TextBox _txtTransPath;

	[AccessedThroughProperty("txtFullPath")]
	private TextBox _txtFullPath;

	[AccessedThroughProperty("btnTrans")]
	private Button _btnTrans;

	[AccessedThroughProperty("btnFull")]
	private Button _btnFull;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grdFullBackup")]
	private GridEX _grdFullBackup;

	[AccessedThroughProperty("btnRestore")]
	private Button _btnRestore;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("txtDBName")]
	private TextBox _txtDBName;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("dtpTransBackupStart")]
	private DateTimePicker _dtpTransBackupStart;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("cmbTransOccur")]
	private ComboBox _cmbTransOccur;

	[AccessedThroughProperty("txtTransOccur")]
	private NumericUpDown _txtTransOccur;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	private NameValueCollection mobjControlList;

	private int intPkId;

	private bool EnableIndex;

	private string db;

	private string dataSource;

	private string conStr;

	private int FullBackupDate;

	private int FullBackupTime;

	private string FullBackupPath;

	private string[] TransBackupPath;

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
			_Button2 = value;
		}
	}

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
			_Button1 = value;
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

	internal virtual TabControl TabPgSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgSummary_SelectedIndexChanged;
			if (_TabPgSummary != null)
			{
				_TabPgSummary.SelectedIndexChanged -= value2;
			}
			_TabPgSummary = value;
			if (_TabPgSummary != null)
			{
				_TabPgSummary.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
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

	internal virtual NumericUpDown txtMins
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMins;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMins = value;
		}
	}

	internal virtual FolderBrowserDialog BackupLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackupLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BackupLocation = value;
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

	internal virtual Button btnBackuplocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackuplocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackuplocation_Click;
			if (_btnBackuplocation != null)
			{
				_btnBackuplocation.Click -= value2;
			}
			_btnBackuplocation = value;
			if (_btnBackuplocation != null)
			{
				_btnBackuplocation.Click += value2;
			}
		}
	}

	internal virtual Label lblDefaultBackupPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDefaultBackupPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDefaultBackupPath = value;
		}
	}

	internal virtual TextBox txtDefaultBackupPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDefaultBackupPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDefaultBackupPath = value;
		}
	}

	internal virtual DateTimePicker dtpTime3
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTime3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTime3 = value;
		}
	}

	internal virtual DateTimePicker dtpTime2
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTime2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTime2 = value;
		}
	}

	internal virtual DateTimePicker dtpTime1
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTime1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTime1 = value;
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

	internal virtual TabPage tabpgBackupSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgBackupSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgBackupSchedule = value;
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

	internal virtual GroupBox grpWeeklyFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWeeklyFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWeeklyFull = value;
		}
	}

	internal virtual GroupBox grpFullBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFullBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFullBackup = value;
		}
	}

	internal virtual ComboBox cmbFullBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFullBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbFullBackup_SelectedIndexChanged;
			if (_cmbFullBackup != null)
			{
				_cmbFullBackup.SelectedIndexChanged -= value2;
			}
			_cmbFullBackup = value;
			if (_cmbFullBackup != null)
			{
				_cmbFullBackup.SelectedIndexChanged += value2;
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

	internal virtual Label lblRecursEvery
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRecursEvery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRecursEvery = value;
		}
	}

	internal virtual DateTimePicker dtpFullBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFullBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFullBackup = value;
		}
	}

	internal virtual Label lblRecurs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRecurs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRecurs = value;
		}
	}

	internal virtual NumericUpDown txtRecurFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRecurFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRecurFull = value;
		}
	}

	internal virtual CheckBox chkSunday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSunday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSunday = value;
		}
	}

	internal virtual CheckBox chkTuesday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTuesday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTuesday = value;
		}
	}

	internal virtual CheckBox chkSaturday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaturday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSaturday = value;
		}
	}

	internal virtual CheckBox chkMonday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMonday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMonday = value;
		}
	}

	internal virtual CheckBox chkFriday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFriday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFriday = value;
		}
	}

	internal virtual CheckBox chkWednesday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWednesday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWednesday = value;
		}
	}

	internal virtual CheckBox chkThursday
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkThursday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkThursday = value;
		}
	}

	internal virtual GroupBox grpMonthlyFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMonthlyFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMonthlyFull = value;
		}
	}

	internal virtual Label lbleveryday
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbleveryday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbleveryday = value;
		}
	}

	internal virtual NumericUpDown txtDayFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDayFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDayFull = value;
		}
	}

	internal virtual Label lblEveryMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEveryMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEveryMonth = value;
		}
	}

	internal virtual NumericUpDown txtMonthsDayFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsDayFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsDayFull = value;
		}
	}

	internal virtual RadioButton rdoTheFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTheFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoTheFull_CheckedChanged;
			if (_rdoTheFull != null)
			{
				_rdoTheFull.CheckedChanged -= value2;
			}
			_rdoTheFull = value;
			if (_rdoTheFull != null)
			{
				_rdoTheFull.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDayFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDayFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDayFull_CheckedChanged;
			if (_rdoDayFull != null)
			{
				_rdoDayFull.CheckedChanged -= value2;
			}
			_rdoDayFull = value;
			if (_rdoDayFull != null)
			{
				_rdoDayFull.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblMonths
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMonths;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMonths = value;
		}
	}

	internal virtual NumericUpDown txtMonthsTheFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsTheFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsTheFull = value;
		}
	}

	internal virtual Label lblevery
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblevery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblevery = value;
		}
	}

	internal virtual ComboBox cmbDayFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayFull = value;
		}
	}

	internal virtual ComboBox cmbWeekFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWeekFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWeekFull = value;
		}
	}

	internal virtual Button btnFullBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFullBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFullDBBackup_Click;
			if (_btnFullBackup != null)
			{
				_btnFullBackup.Click -= value2;
			}
			_btnFullBackup = value;
			if (_btnFullBackup != null)
			{
				_btnFullBackup.Click += value2;
			}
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

	internal virtual Button btnTransBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransBackup_Click;
			if (_btnTransBackup != null)
			{
				_btnTransBackup.Click -= value2;
			}
			_btnTransBackup = value;
			if (_btnTransBackup != null)
			{
				_btnTransBackup.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpMonthlyTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMonthlyTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMonthlyTrans = value;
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

	internal virtual NumericUpDown txtMonthsTheTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsTheTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsTheTrans = value;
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

	internal virtual ComboBox cmbDayTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayTrans = value;
		}
	}

	internal virtual ComboBox cmbWeekTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWeekTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWeekTrans = value;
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

	internal virtual NumericUpDown txtDayTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDayTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDayTrans = value;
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

	internal virtual NumericUpDown txtMonthsDayTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsDayTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsDayTrans = value;
		}
	}

	internal virtual RadioButton rdoTheTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTheTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoTheTrans_CheckedChanged;
			if (_rdoTheTrans != null)
			{
				_rdoTheTrans.CheckedChanged -= value2;
			}
			_rdoTheTrans = value;
			if (_rdoTheTrans != null)
			{
				_rdoTheTrans.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDayTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDayTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDayTrans_CheckedChanged;
			if (_rdoDayTrans != null)
			{
				_rdoDayTrans.CheckedChanged -= value2;
			}
			_rdoDayTrans = value;
			if (_rdoDayTrans != null)
			{
				_rdoDayTrans.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpTransBackupEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTransBackupEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTransBackupEnd = value;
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

	internal virtual GroupBox grpWeeklyTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWeeklyTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWeeklyTrans = value;
		}
	}

	internal virtual CheckBox chkSun
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSun;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSun = value;
		}
	}

	internal virtual CheckBox chkTue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTue = value;
		}
	}

	internal virtual CheckBox chkSat
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSat = value;
		}
	}

	internal virtual CheckBox chkMon
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMon = value;
		}
	}

	internal virtual CheckBox chkFri
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFri;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFri = value;
		}
	}

	internal virtual CheckBox chkWed
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWed = value;
		}
	}

	internal virtual CheckBox chkThu
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkThu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkThu = value;
		}
	}

	internal virtual NumericUpDown txtRecurTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRecurTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRecurTrans = value;
		}
	}

	internal virtual ComboBox cmbTransBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTransBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTransBackup_SelectedIndexChanged;
			if (_cmbTransBackup != null)
			{
				_cmbTransBackup.SelectedIndexChanged -= value2;
			}
			_cmbTransBackup = value;
			if (_cmbTransBackup != null)
			{
				_cmbTransBackup.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnIndexOptimization
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnIndexOptimization;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnIndexOptimization_Click;
			if (_btnIndexOptimization != null)
			{
				_btnIndexOptimization.Click -= value2;
			}
			_btnIndexOptimization = value;
			if (_btnIndexOptimization != null)
			{
				_btnIndexOptimization.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpMonthlyIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMonthlyIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMonthlyIO = value;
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

	internal virtual NumericUpDown txtMonthsTheIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsTheIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsTheIO = value;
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

	internal virtual ComboBox cmbDayIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayIO = value;
		}
	}

	internal virtual ComboBox cmbWeekIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWeekIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWeekIO = value;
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

	internal virtual NumericUpDown txtDayIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDayIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDayIO = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual NumericUpDown txtMonthsDayIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsDayIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsDayIO = value;
		}
	}

	internal virtual RadioButton rdoTheIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTheIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoTheIO_CheckedChanged;
			if (_rdoTheIO != null)
			{
				_rdoTheIO.CheckedChanged -= value2;
			}
			_rdoTheIO = value;
			if (_rdoTheIO != null)
			{
				_rdoTheIO.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDayIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDayIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDayIO_CheckedChanged;
			if (_rdoDayIO != null)
			{
				_rdoDayIO.CheckedChanged -= value2;
			}
			_rdoDayIO = value;
			if (_rdoDayIO != null)
			{
				_rdoDayIO.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpWeeklyIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWeeklyIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWeeklyIO = value;
		}
	}

	internal virtual CheckBox chkSunIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSunIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSunIO = value;
		}
	}

	internal virtual CheckBox chkTueIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTueIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTueIO = value;
		}
	}

	internal virtual CheckBox chkSatIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSatIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSatIO = value;
		}
	}

	internal virtual CheckBox chkMonIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMonIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMonIO = value;
		}
	}

	internal virtual CheckBox chkFriIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFriIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFriIO = value;
		}
	}

	internal virtual CheckBox chkWedIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWedIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWedIO = value;
		}
	}

	internal virtual CheckBox chkThuIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkThuIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkThuIO = value;
		}
	}

	internal virtual DateTimePicker dtpIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIO = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual NumericUpDown txtRecurIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRecurIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRecurIO = value;
		}
	}

	internal virtual ComboBox cmbIO
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbIO_SelectedIndexChanged;
			if (_cmbIO != null)
			{
				_cmbIO.SelectedIndexChanged -= value2;
			}
			_cmbIO = value;
			if (_cmbIO != null)
			{
				_cmbIO.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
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

	internal virtual Button btnIntegrityCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnIntegrityCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnIntegrityCheck_Click;
			if (_btnIntegrityCheck != null)
			{
				_btnIntegrityCheck.Click -= value2;
			}
			_btnIntegrityCheck = value;
			if (_btnIntegrityCheck != null)
			{
				_btnIntegrityCheck.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpmonthlyIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpmonthlyIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpmonthlyIC = value;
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

	internal virtual NumericUpDown txtMonthsTheIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsTheIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsTheIC = value;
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

	internal virtual ComboBox cmbDayIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayIC = value;
		}
	}

	internal virtual ComboBox cmbWeekIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWeekIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWeekIC = value;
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

	internal virtual NumericUpDown txtDayIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDayIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDayIC = value;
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

	internal virtual NumericUpDown txtMonthsDayIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthsDayIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthsDayIC = value;
		}
	}

	internal virtual RadioButton rdoTheIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTheIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoTheIC_CheckedChanged;
			if (_rdoTheIC != null)
			{
				_rdoTheIC.CheckedChanged -= value2;
			}
			_rdoTheIC = value;
			if (_rdoTheIC != null)
			{
				_rdoTheIC.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDayIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDayIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDayIC_CheckedChanged;
			if (_rdoDayIC != null)
			{
				_rdoDayIC.CheckedChanged -= value2;
			}
			_rdoDayIC = value;
			if (_rdoDayIC != null)
			{
				_rdoDayIC.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpweeklyIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpweeklyIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpweeklyIC = value;
		}
	}

	internal virtual CheckBox chkSunIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSunIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSunIC = value;
		}
	}

	internal virtual CheckBox chkTueIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTueIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTueIC = value;
		}
	}

	internal virtual CheckBox chkSatIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSatIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSatIC = value;
		}
	}

	internal virtual CheckBox chkMonIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMonIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMonIC = value;
		}
	}

	internal virtual CheckBox chkFriIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFriIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFriIC = value;
		}
	}

	internal virtual CheckBox chkWedIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWedIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkWedIC = value;
		}
	}

	internal virtual CheckBox chkThuIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkThuIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkThuIC = value;
		}
	}

	internal virtual DateTimePicker dtpIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIC = value;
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

	internal virtual NumericUpDown txtRecurIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRecurIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRecurIC = value;
		}
	}

	internal virtual ComboBox cmbIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbIC_SelectedIndexChanged;
			if (_cmbIC != null)
			{
				_cmbIC.SelectedIndexChanged -= value2;
			}
			_cmbIC = value;
			if (_cmbIC != null)
			{
				_cmbIC.SelectedIndexChanged += value2;
			}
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

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Button btnGenerateScripts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateScripts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateScripts_Click;
			if (_btnGenerateScripts != null)
			{
				_btnGenerateScripts.Click -= value2;
			}
			_btnGenerateScripts = value;
			if (_btnGenerateScripts != null)
			{
				_btnGenerateScripts.Click += value2;
			}
		}
	}

	internal virtual TabPage tabPgBackupRestore
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgBackupRestore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgBackupRestore = value;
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

	internal virtual TextBox txtTransPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransPath = value;
		}
	}

	internal virtual TextBox txtFullPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFullPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFullPath = value;
		}
	}

	internal virtual Button btnTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTrans_Click;
			if (_btnTrans != null)
			{
				_btnTrans.Click -= value2;
			}
			_btnTrans = value;
			if (_btnTrans != null)
			{
				_btnTrans.Click += value2;
			}
		}
	}

	internal virtual Button btnFull
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFull;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFull_Click;
			if (_btnFull != null)
			{
				_btnFull.Click -= value2;
			}
			_btnFull = value;
			if (_btnFull != null)
			{
				_btnFull.Click += value2;
			}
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

	internal virtual GridEX grdFullBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdFullBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdFullBackup = value;
		}
	}

	internal virtual Button btnRestore
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRestore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRestore_Click;
			if (_btnRestore != null)
			{
				_btnRestore.Click -= value2;
			}
			_btnRestore = value;
			if (_btnRestore != null)
			{
				_btnRestore.Click += value2;
			}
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

	internal virtual TextBox txtDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDBName = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual DateTimePicker dtpTransBackupStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTransBackupStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTransBackupStart = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual ComboBox cmbTransOccur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTransOccur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTransOccur = value;
		}
	}

	internal virtual NumericUpDown txtTransOccur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransOccur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransOccur = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	public frmAutoBackup()
	{
		base.Activated += frmDefArea_Activated;
		base.Resize += frmDefArea_Resize;
		base.Load += frmDefArea_Load;
		base.KeyDown += frmDefArea_KeyDown;
		__ENCAddToList(this);
		EnableIndex = true;
		db = ConfigurationManager.AppSettings["StrDBName"];
		dataSource = ConfigurationManager.AppSettings["StrDBServerName"];
		conStr = string.Empty;
		FullBackupDate = 0;
		FullBackupTime = 0;
		FullBackupPath = string.Empty;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.TabPgSummary = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnBackuplocation = new System.Windows.Forms.Button();
		this.lblDefaultBackupPath = new System.Windows.Forms.Label();
		this.txtDefaultBackupPath = new System.Windows.Forms.TextBox();
		this.dtpTime3 = new System.Windows.Forms.DateTimePicker();
		this.dtpTime2 = new System.Windows.Forms.DateTimePicker();
		this.dtpTime1 = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMins = new System.Windows.Forms.NumericUpDown();
		this.tabpgBackupSchedule = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGenerateScripts = new System.Windows.Forms.Button();
		this.Label30 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnIntegrityCheck = new System.Windows.Forms.Button();
		this.grpmonthlyIC = new System.Windows.Forms.GroupBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.txtMonthsTheIC = new System.Windows.Forms.NumericUpDown();
		this.Label15 = new System.Windows.Forms.Label();
		this.cmbDayIC = new System.Windows.Forms.ComboBox();
		this.cmbWeekIC = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtDayIC = new System.Windows.Forms.NumericUpDown();
		this.Label17 = new System.Windows.Forms.Label();
		this.txtMonthsDayIC = new System.Windows.Forms.NumericUpDown();
		this.rdoTheIC = new System.Windows.Forms.RadioButton();
		this.rdoDayIC = new System.Windows.Forms.RadioButton();
		this.grpweeklyIC = new System.Windows.Forms.GroupBox();
		this.chkSunIC = new System.Windows.Forms.CheckBox();
		this.chkTueIC = new System.Windows.Forms.CheckBox();
		this.chkSatIC = new System.Windows.Forms.CheckBox();
		this.chkMonIC = new System.Windows.Forms.CheckBox();
		this.chkFriIC = new System.Windows.Forms.CheckBox();
		this.chkWedIC = new System.Windows.Forms.CheckBox();
		this.chkThuIC = new System.Windows.Forms.CheckBox();
		this.dtpIC = new System.Windows.Forms.DateTimePicker();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtRecurIC = new System.Windows.Forms.NumericUpDown();
		this.cmbIC = new System.Windows.Forms.ComboBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.btnIndexOptimization = new System.Windows.Forms.Button();
		this.grpMonthlyIO = new System.Windows.Forms.GroupBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.txtMonthsTheIO = new System.Windows.Forms.NumericUpDown();
		this.Label23 = new System.Windows.Forms.Label();
		this.cmbDayIO = new System.Windows.Forms.ComboBox();
		this.cmbWeekIO = new System.Windows.Forms.ComboBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.txtDayIO = new System.Windows.Forms.NumericUpDown();
		this.Label25 = new System.Windows.Forms.Label();
		this.txtMonthsDayIO = new System.Windows.Forms.NumericUpDown();
		this.rdoTheIO = new System.Windows.Forms.RadioButton();
		this.rdoDayIO = new System.Windows.Forms.RadioButton();
		this.grpWeeklyIO = new System.Windows.Forms.GroupBox();
		this.chkSunIO = new System.Windows.Forms.CheckBox();
		this.chkTueIO = new System.Windows.Forms.CheckBox();
		this.chkSatIO = new System.Windows.Forms.CheckBox();
		this.chkMonIO = new System.Windows.Forms.CheckBox();
		this.chkFriIO = new System.Windows.Forms.CheckBox();
		this.chkWedIO = new System.Windows.Forms.CheckBox();
		this.chkThuIO = new System.Windows.Forms.CheckBox();
		this.dtpIO = new System.Windows.Forms.DateTimePicker();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.txtRecurIO = new System.Windows.Forms.NumericUpDown();
		this.cmbIO = new System.Windows.Forms.ComboBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cmbTransOccur = new System.Windows.Forms.ComboBox();
		this.txtTransOccur = new System.Windows.Forms.NumericUpDown();
		this.Label34 = new System.Windows.Forms.Label();
		this.dtpTransBackupStart = new System.Windows.Forms.DateTimePicker();
		this.Label32 = new System.Windows.Forms.Label();
		this.btnTransBackup = new System.Windows.Forms.Button();
		this.grpMonthlyTrans = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtMonthsTheTrans = new System.Windows.Forms.NumericUpDown();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbDayTrans = new System.Windows.Forms.ComboBox();
		this.cmbWeekTrans = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtDayTrans = new System.Windows.Forms.NumericUpDown();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtMonthsDayTrans = new System.Windows.Forms.NumericUpDown();
		this.rdoTheTrans = new System.Windows.Forms.RadioButton();
		this.rdoDayTrans = new System.Windows.Forms.RadioButton();
		this.grpWeeklyTrans = new System.Windows.Forms.GroupBox();
		this.chkSun = new System.Windows.Forms.CheckBox();
		this.chkTue = new System.Windows.Forms.CheckBox();
		this.chkSat = new System.Windows.Forms.CheckBox();
		this.chkMon = new System.Windows.Forms.CheckBox();
		this.chkFri = new System.Windows.Forms.CheckBox();
		this.chkWed = new System.Windows.Forms.CheckBox();
		this.chkThu = new System.Windows.Forms.CheckBox();
		this.dtpTransBackupEnd = new System.Windows.Forms.DateTimePicker();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtRecurTrans = new System.Windows.Forms.NumericUpDown();
		this.cmbTransBackup = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.grpFullBackup = new System.Windows.Forms.GroupBox();
		this.btnFullBackup = new System.Windows.Forms.Button();
		this.grpMonthlyFull = new System.Windows.Forms.GroupBox();
		this.lblMonths = new System.Windows.Forms.Label();
		this.txtMonthsTheFull = new System.Windows.Forms.NumericUpDown();
		this.lblevery = new System.Windows.Forms.Label();
		this.cmbDayFull = new System.Windows.Forms.ComboBox();
		this.cmbWeekFull = new System.Windows.Forms.ComboBox();
		this.lbleveryday = new System.Windows.Forms.Label();
		this.txtDayFull = new System.Windows.Forms.NumericUpDown();
		this.lblEveryMonth = new System.Windows.Forms.Label();
		this.txtMonthsDayFull = new System.Windows.Forms.NumericUpDown();
		this.rdoTheFull = new System.Windows.Forms.RadioButton();
		this.rdoDayFull = new System.Windows.Forms.RadioButton();
		this.grpWeeklyFull = new System.Windows.Forms.GroupBox();
		this.chkSunday = new System.Windows.Forms.CheckBox();
		this.chkTuesday = new System.Windows.Forms.CheckBox();
		this.chkSaturday = new System.Windows.Forms.CheckBox();
		this.chkMonday = new System.Windows.Forms.CheckBox();
		this.chkFriday = new System.Windows.Forms.CheckBox();
		this.chkWednesday = new System.Windows.Forms.CheckBox();
		this.chkThursday = new System.Windows.Forms.CheckBox();
		this.dtpFullBackup = new System.Windows.Forms.DateTimePicker();
		this.lblRecurs = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtRecurFull = new System.Windows.Forms.NumericUpDown();
		this.cmbFullBackup = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblRecursEvery = new System.Windows.Forms.Label();
		this.tabPgBackupRestore = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.txtDBName = new System.Windows.Forms.TextBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdFullBackup = new Janus.Windows.GridEX.GridEX();
		this.btnRestore = new System.Windows.Forms.Button();
		this.txtTransPath = new System.Windows.Forms.TextBox();
		this.txtFullPath = new System.Windows.Forms.TextBox();
		this.btnTrans = new System.Windows.Forms.Button();
		this.btnFull = new System.Windows.Forms.Button();
		this.BackupLocation = new System.Windows.Forms.FolderBrowserDialog();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.TabPgSummary.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMins).BeginInit();
		this.tabpgBackupSchedule.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpmonthlyIC.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheIC).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayIC).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayIC).BeginInit();
		this.grpweeklyIC.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurIC).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.grpMonthlyIO.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheIO).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayIO).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayIO).BeginInit();
		this.grpWeeklyIO.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurIO).BeginInit();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTransOccur).BeginInit();
		this.grpMonthlyTrans.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheTrans).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayTrans).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayTrans).BeginInit();
		this.grpWeeklyTrans.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurTrans).BeginInit();
		this.grpFullBackup.SuspendLayout();
		this.grpMonthlyFull.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheFull).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayFull).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayFull).BeginInit();
		this.grpWeeklyFull.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurFull).BeginInit();
		this.tabPgBackupRestore.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdFullBackup).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(-1, 56);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(938, 196);
		panel2.Size = size;
		this.Panel1.TabIndex = 6;
		this.Panel2.Controls.Add(this.Button2);
		this.Panel2.Controls.Add(this.Button1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(-1, 291);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(938, 75);
		panel4.Size = size;
		this.Panel2.TabIndex = 7;
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(412, 51);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.Button2.TabIndex = 1;
		this.Button2.Text = "Cancel";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(331, 51);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Save";
		this.Button1.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1030, 50);
		panel7.Size = size;
		this.Panel3.TabIndex = 8;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabPgSummary.Controls.Add(this.TabPgCriteria);
		this.TabPgSummary.Controls.Add(this.tabpgBackupSchedule);
		this.TabPgSummary.Controls.Add(this.tabPgBackupRestore);
		System.Windows.Forms.TabControl tabPgSummary = this.TabPgSummary;
		location = new System.Drawing.Point(0, 0);
		tabPgSummary.Location = location;
		System.Windows.Forms.TabControl tabPgSummary2 = this.TabPgSummary;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSummary2.Margin = margin;
		this.TabPgSummary.Name = "TabPgSummary";
		System.Windows.Forms.TabControl tabPgSummary3 = this.TabPgSummary;
		location = new System.Drawing.Point(0, 0);
		tabPgSummary3.Padding = location;
		this.TabPgSummary.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPgSummary4 = this.TabPgSummary;
		size = new System.Drawing.Size(1028, 552);
		tabPgSummary4.Size = size;
		this.TabPgSummary.TabIndex = 11;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 526);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Auto backup and replication configuration";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtMins);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(990, 520);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.btnBackuplocation);
		this.GroupBox2.Controls.Add(this.lblDefaultBackupPath);
		this.GroupBox2.Controls.Add(this.txtDefaultBackupPath);
		this.GroupBox2.Controls.Add(this.dtpTime3);
		this.GroupBox2.Controls.Add(this.dtpTime2);
		this.GroupBox2.Controls.Add(this.dtpTime1);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(6, 17);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(369, 136);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 20;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Auto Backup and Replication Status";
		System.Windows.Forms.Button button25 = this.btnBackuplocation;
		location = new System.Drawing.Point(335, 105);
		button25.Location = location;
		this.btnBackuplocation.Name = "btnBackuplocation";
		System.Windows.Forms.Button button26 = this.btnBackuplocation;
		size = new System.Drawing.Size(27, 23);
		button26.Size = size;
		this.btnBackuplocation.TabIndex = 25;
		this.btnBackuplocation.Tag = "HideText";
		this.btnBackuplocation.Text = "---";
		this.btnBackuplocation.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblDefaultBackupPath;
		location = new System.Drawing.Point(6, 109);
		label.Location = location;
		this.lblDefaultBackupPath.Name = "lblDefaultBackupPath";
		System.Windows.Forms.Label label2 = this.lblDefaultBackupPath;
		size = new System.Drawing.Size(150, 21);
		label2.Size = size;
		this.lblDefaultBackupPath.TabIndex = 26;
		this.lblDefaultBackupPath.Text = "Default Backup Location";
		System.Windows.Forms.TextBox textBox = this.txtDefaultBackupPath;
		location = new System.Drawing.Point(200, 107);
		textBox.Location = location;
		this.txtDefaultBackupPath.MaxLength = 250;
		this.txtDefaultBackupPath.Name = "txtDefaultBackupPath";
		System.Windows.Forms.TextBox textBox2 = this.txtDefaultBackupPath;
		size = new System.Drawing.Size(134, 20);
		textBox2.Size = size;
		this.txtDefaultBackupPath.TabIndex = 24;
		this.txtDefaultBackupPath.Tag = "Default_Backup_Location";
		this.dtpTime3.Checked = false;
		this.dtpTime3.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTime3;
		location = new System.Drawing.Point(201, 79);
		dateTimePicker.Location = location;
		this.dtpTime3.Name = "dtpTime3";
		this.dtpTime3.ShowCheckBox = true;
		this.dtpTime3.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTime3;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker2.Size = size;
		this.dtpTime3.TabIndex = 23;
		this.dtpTime2.Checked = false;
		this.dtpTime2.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTime2;
		location = new System.Drawing.Point(201, 49);
		dateTimePicker3.Location = location;
		this.dtpTime2.Name = "dtpTime2";
		this.dtpTime2.ShowCheckBox = true;
		this.dtpTime2.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTime2;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker4.Size = size;
		this.dtpTime2.TabIndex = 22;
		this.dtpTime1.Checked = false;
		this.dtpTime1.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpTime1;
		location = new System.Drawing.Point(201, 20);
		dateTimePicker5.Location = location;
		this.dtpTime1.Name = "dtpTime1";
		this.dtpTime1.ShowCheckBox = true;
		this.dtpTime1.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpTime1;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker6.Size = size;
		this.dtpTime1.TabIndex = 21;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(4, 20);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(194, 13);
		label4.Size = size;
		this.Label1.TabIndex = 20;
		this.Label1.Text = "Enter time for daily backup of database ";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(336, 328);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(28, 13);
		label6.Size = size;
		this.Label3.TabIndex = 12;
		this.Label3.Text = "mins";
		this.Label3.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(31, 328);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(233, 13);
		label8.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Database replicaion should be done after every ";
		this.Label2.Visible = false;
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtMins;
		location = new System.Drawing.Point(270, 324);
		numericUpDown.Location = location;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtMins;
		decimal maximum = new decimal(new int[4] { 1500, 0, 0, 0 });
		numericUpDown2.Maximum = maximum;
		this.txtMins.Name = "txtMins";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.txtMins;
		size = new System.Drawing.Size(60, 20);
		numericUpDown3.Size = size;
		this.txtMins.TabIndex = 15;
		this.txtMins.Visible = false;
		this.tabpgBackupSchedule.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tabpgBackupSchedule;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgBackupSchedule.Name = "tabpgBackupSchedule";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgBackupSchedule;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgBackupSchedule;
		size = new System.Drawing.Size(1020, 526);
		tabPage3.Size = size;
		this.tabpgBackupSchedule.TabIndex = 1;
		this.tabpgBackupSchedule.Text = "Backup  Schedule";
		this.tabpgBackupSchedule.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnGenerateScripts);
		this.GroupBox3.Controls.Add(this.Label30);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox8);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.grpFullBackup);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 517);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button27 = this.btnGenerateScripts;
		location = new System.Drawing.Point(413, 13);
		button27.Location = location;
		this.btnGenerateScripts.Name = "btnGenerateScripts";
		System.Windows.Forms.Button button28 = this.btnGenerateScripts;
		size = new System.Drawing.Size(110, 23);
		button28.Size = size;
		this.btnGenerateScripts.TabIndex = 28;
		this.btnGenerateScripts.Text = "Generate Scripts";
		this.btnGenerateScripts.UseVisualStyleBackColor = true;
		this.Label30.AutoSize = true;
		this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label30.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.Label30;
		location = new System.Drawing.Point(551, 9);
		label9.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label10 = this.Label30;
		size = new System.Drawing.Size(427, 17);
		label10.Size = size;
		this.Label30.TabIndex = 27;
		this.Label30.Text = "Data base Recovery Model must be \"Full\" in order to use this utility";
		this.GroupBox5.Controls.Add(this.btnIntegrityCheck);
		this.GroupBox5.Controls.Add(this.grpmonthlyIC);
		this.GroupBox5.Controls.Add(this.grpweeklyIC);
		this.GroupBox5.Controls.Add(this.dtpIC);
		this.GroupBox5.Controls.Add(this.Label18);
		this.GroupBox5.Controls.Add(this.Label19);
		this.GroupBox5.Controls.Add(this.txtRecurIC);
		this.GroupBox5.Controls.Add(this.cmbIC);
		this.GroupBox5.Controls.Add(this.Label20);
		this.GroupBox5.Controls.Add(this.Label21);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(6, 290);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(971, 92);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 25;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Integrity Check";
		System.Windows.Forms.Button button29 = this.btnIntegrityCheck;
		location = new System.Drawing.Point(862, 26);
		button29.Location = location;
		this.btnIntegrityCheck.Name = "btnIntegrityCheck";
		System.Windows.Forms.Button button30 = this.btnIntegrityCheck;
		size = new System.Drawing.Size(76, 37);
		button30.Size = size;
		this.btnIntegrityCheck.TabIndex = 3;
		this.btnIntegrityCheck.Text = "Integrity Check";
		this.btnIntegrityCheck.UseVisualStyleBackColor = true;
		this.grpmonthlyIC.Controls.Add(this.Label14);
		this.grpmonthlyIC.Controls.Add(this.txtMonthsTheIC);
		this.grpmonthlyIC.Controls.Add(this.Label15);
		this.grpmonthlyIC.Controls.Add(this.cmbDayIC);
		this.grpmonthlyIC.Controls.Add(this.cmbWeekIC);
		this.grpmonthlyIC.Controls.Add(this.Label16);
		this.grpmonthlyIC.Controls.Add(this.txtDayIC);
		this.grpmonthlyIC.Controls.Add(this.Label17);
		this.grpmonthlyIC.Controls.Add(this.txtMonthsDayIC);
		this.grpmonthlyIC.Controls.Add(this.rdoTheIC);
		this.grpmonthlyIC.Controls.Add(this.rdoDayIC);
		this.grpmonthlyIC.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.grpmonthlyIC;
		location = new System.Drawing.Point(287, 15);
		groupBox9.Location = location;
		this.grpmonthlyIC.Name = "grpmonthlyIC";
		System.Windows.Forms.GroupBox groupBox10 = this.grpmonthlyIC;
		size = new System.Drawing.Size(493, 61);
		groupBox10.Size = size;
		this.grpmonthlyIC.TabIndex = 4;
		this.grpmonthlyIC.TabStop = false;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label14;
		location = new System.Drawing.Point(437, 40);
		label11.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label12 = this.Label14;
		size = new System.Drawing.Size(48, 13);
		label12.Size = size;
		this.Label14.TabIndex = 33;
		this.Label14.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown4 = this.txtMonthsTheIC;
		location = new System.Drawing.Point(367, 36);
		numericUpDown4.Location = location;
		maximum = (this.txtMonthsTheIC.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsTheIC.Name = "txtMonthsTheIC";
		System.Windows.Forms.NumericUpDown numericUpDown5 = this.txtMonthsTheIC;
		size = new System.Drawing.Size(66, 20);
		numericUpDown5.Size = size;
		this.txtMonthsTheIC.TabIndex = 32;
		maximum = (this.txtMonthsTheIC.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label15;
		location = new System.Drawing.Point(311, 39);
		label13.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label14 = this.Label15;
		size = new System.Drawing.Size(45, 13);
		label14.Size = size;
		this.Label15.TabIndex = 31;
		this.Label15.Text = "of every";
		this.cmbDayIC.FormattingEnabled = true;
		this.cmbDayIC.Items.AddRange(new object[10] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Day", "Weekday", "Weekend Day" });
		System.Windows.Forms.ComboBox comboBox = this.cmbDayIC;
		location = new System.Drawing.Point(182, 36);
		comboBox.Location = location;
		this.cmbDayIC.Name = "cmbDayIC";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDayIC;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbDayIC.TabIndex = 30;
		this.cmbWeekIC.FormattingEnabled = true;
		this.cmbWeekIC.Items.AddRange(new object[5] { "First", "Second", "Third", "Fourth", "Last" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbWeekIC;
		location = new System.Drawing.Point(69, 36);
		comboBox3.Location = location;
		this.cmbWeekIC.Name = "cmbWeekIC";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbWeekIC;
		size = new System.Drawing.Size(103, 21);
		comboBox4.Size = size;
		this.cmbWeekIC.TabIndex = 29;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label16;
		location = new System.Drawing.Point(142, 14);
		label15.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label16 = this.Label16;
		size = new System.Drawing.Size(45, 13);
		label16.Size = size;
		this.Label16.TabIndex = 28;
		this.Label16.Text = "of every";
		System.Windows.Forms.NumericUpDown numericUpDown6 = this.txtDayIC;
		location = new System.Drawing.Point(70, 11);
		numericUpDown6.Location = location;
		maximum = (this.txtDayIC.Maximum = new decimal(new int[4] { 31, 0, 0, 0 }));
		this.txtDayIC.Name = "txtDayIC";
		System.Windows.Forms.NumericUpDown numericUpDown7 = this.txtDayIC;
		size = new System.Drawing.Size(66, 20);
		numericUpDown7.Size = size;
		this.txtDayIC.TabIndex = 27;
		maximum = (this.txtDayIC.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label17;
		location = new System.Drawing.Point(273, 13);
		label17.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label18 = this.Label17;
		size = new System.Drawing.Size(48, 13);
		label18.Size = size;
		this.Label17.TabIndex = 26;
		this.Label17.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown8 = this.txtMonthsDayIC;
		location = new System.Drawing.Point(201, 11);
		numericUpDown8.Location = location;
		maximum = (this.txtMonthsDayIC.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsDayIC.Name = "txtMonthsDayIC";
		System.Windows.Forms.NumericUpDown numericUpDown9 = this.txtMonthsDayIC;
		size = new System.Drawing.Size(66, 20);
		numericUpDown9.Size = size;
		this.txtMonthsDayIC.TabIndex = 25;
		maximum = (this.txtMonthsDayIC.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.rdoTheIC.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoTheIC;
		location = new System.Drawing.Point(10, 38);
		radioButton.Location = location;
		this.rdoTheIC.Name = "rdoTheIC";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoTheIC;
		size = new System.Drawing.Size(44, 17);
		radioButton2.Size = size;
		this.rdoTheIC.TabIndex = 24;
		this.rdoTheIC.TabStop = true;
		this.rdoTheIC.Text = "The";
		this.rdoTheIC.UseVisualStyleBackColor = true;
		this.rdoDayIC.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDayIC;
		location = new System.Drawing.Point(10, 11);
		radioButton3.Location = location;
		this.rdoDayIC.Name = "rdoDayIC";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDayIC;
		size = new System.Drawing.Size(44, 17);
		radioButton4.Size = size;
		this.rdoDayIC.TabIndex = 23;
		this.rdoDayIC.TabStop = true;
		this.rdoDayIC.Text = "Day";
		this.rdoDayIC.UseVisualStyleBackColor = true;
		this.grpweeklyIC.Controls.Add(this.chkSunIC);
		this.grpweeklyIC.Controls.Add(this.chkTueIC);
		this.grpweeklyIC.Controls.Add(this.chkSatIC);
		this.grpweeklyIC.Controls.Add(this.chkMonIC);
		this.grpweeklyIC.Controls.Add(this.chkFriIC);
		this.grpweeklyIC.Controls.Add(this.chkWedIC);
		this.grpweeklyIC.Controls.Add(this.chkThuIC);
		this.grpweeklyIC.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.grpweeklyIC;
		location = new System.Drawing.Point(311, 8);
		groupBox11.Location = location;
		this.grpweeklyIC.Name = "grpweeklyIC";
		System.Windows.Forms.GroupBox groupBox12 = this.grpweeklyIC;
		size = new System.Drawing.Size(392, 61);
		groupBox12.Size = size;
		this.grpweeklyIC.TabIndex = 1;
		this.grpweeklyIC.TabStop = false;
		this.chkSunIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSunIC;
		location = new System.Drawing.Point(204, 31);
		checkBox.Location = location;
		this.chkSunIC.Name = "chkSunIC";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSunIC;
		size = new System.Drawing.Size(62, 17);
		checkBox2.Size = size;
		this.chkSunIC.TabIndex = 5;
		this.chkSunIC.Text = "Sunday";
		this.chkSunIC.UseVisualStyleBackColor = true;
		this.chkTueIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkTueIC;
		location = new System.Drawing.Point(103, 11);
		checkBox3.Location = location;
		this.chkTueIC.Name = "chkTueIC";
		System.Windows.Forms.CheckBox checkBox4 = this.chkTueIC;
		size = new System.Drawing.Size(67, 17);
		checkBox4.Size = size;
		this.chkTueIC.TabIndex = 1;
		this.chkTueIC.Text = "Tuesday";
		this.chkTueIC.UseVisualStyleBackColor = true;
		this.chkSatIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkSatIC;
		location = new System.Drawing.Point(103, 31);
		checkBox5.Location = location;
		this.chkSatIC.Name = "chkSatIC";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSatIC;
		size = new System.Drawing.Size(68, 17);
		checkBox6.Size = size;
		this.chkSatIC.TabIndex = 4;
		this.chkSatIC.Text = "Saturday";
		this.chkSatIC.UseVisualStyleBackColor = true;
		this.chkMonIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkMonIC;
		location = new System.Drawing.Point(9, 11);
		checkBox7.Location = location;
		this.chkMonIC.Name = "chkMonIC";
		System.Windows.Forms.CheckBox checkBox8 = this.chkMonIC;
		size = new System.Drawing.Size(64, 17);
		checkBox8.Size = size;
		this.chkMonIC.TabIndex = 0;
		this.chkMonIC.Text = "Monday";
		this.chkMonIC.UseVisualStyleBackColor = true;
		this.chkFriIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkFriIC;
		location = new System.Drawing.Point(9, 30);
		checkBox9.Location = location;
		this.chkFriIC.Name = "chkFriIC";
		System.Windows.Forms.CheckBox checkBox10 = this.chkFriIC;
		size = new System.Drawing.Size(54, 17);
		checkBox10.Size = size;
		this.chkFriIC.TabIndex = 3;
		this.chkFriIC.Text = "Friday";
		this.chkFriIC.UseVisualStyleBackColor = true;
		this.chkWedIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkWedIC;
		location = new System.Drawing.Point(204, 11);
		checkBox11.Location = location;
		this.chkWedIC.Name = "chkWedIC";
		System.Windows.Forms.CheckBox checkBox12 = this.chkWedIC;
		size = new System.Drawing.Size(83, 17);
		checkBox12.Size = size;
		this.chkWedIC.TabIndex = 1;
		this.chkWedIC.Text = "Wednesday";
		this.chkWedIC.UseVisualStyleBackColor = true;
		this.chkThuIC.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkThuIC;
		location = new System.Drawing.Point(315, 11);
		checkBox13.Location = location;
		this.chkThuIC.Name = "chkThuIC";
		System.Windows.Forms.CheckBox checkBox14 = this.chkThuIC;
		size = new System.Drawing.Size(70, 17);
		checkBox14.Size = size;
		this.chkThuIC.TabIndex = 2;
		this.chkThuIC.Text = "Thursday";
		this.chkThuIC.UseVisualStyleBackColor = true;
		this.dtpIC.Checked = false;
		this.dtpIC.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpIC;
		location = new System.Drawing.Point(138, 38);
		dateTimePicker7.Location = location;
		this.dtpIC.Name = "dtpIC";
		this.dtpIC.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpIC;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker8.Size = size;
		this.dtpIC.TabIndex = 1;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label18;
		location = new System.Drawing.Point(212, 67);
		label19.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label20 = this.Label18;
		size = new System.Drawing.Size(37, 13);
		label20.Size = size;
		this.Label18.TabIndex = 17;
		this.Label18.Text = "Day(s)";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label19;
		location = new System.Drawing.Point(6, 41);
		label21.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label22 = this.Label19;
		size = new System.Drawing.Size(77, 13);
		label22.Size = size;
		this.Label19.TabIndex = 0;
		this.Label19.Text = "Occur Once at";
		System.Windows.Forms.NumericUpDown numericUpDown10 = this.txtRecurIC;
		location = new System.Drawing.Point(139, 62);
		numericUpDown10.Location = location;
		this.txtRecurIC.Name = "txtRecurIC";
		System.Windows.Forms.NumericUpDown numericUpDown11 = this.txtRecurIC;
		size = new System.Drawing.Size(66, 20);
		numericUpDown11.Size = size;
		this.txtRecurIC.TabIndex = 2;
		maximum = (this.txtRecurIC.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.cmbIC.FormattingEnabled = true;
		this.cmbIC.Items.AddRange(new object[3] { "Daily", "Weekly", "Monthly" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbIC;
		location = new System.Drawing.Point(138, 11);
		comboBox5.Location = location;
		this.cmbIC.Name = "cmbIC";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbIC;
		size = new System.Drawing.Size(133, 21);
		comboBox6.Size = size;
		this.cmbIC.TabIndex = 0;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label20;
		location = new System.Drawing.Point(6, 16);
		label23.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label24 = this.Label20;
		size = new System.Drawing.Size(115, 13);
		label24.Size = size;
		this.Label20.TabIndex = 0;
		this.Label20.Text = "Integrity Check Occurs";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label21;
		location = new System.Drawing.Point(6, 67);
		label25.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label26 = this.Label21;
		size = new System.Drawing.Size(71, 13);
		label26.Size = size;
		this.Label21.TabIndex = 2;
		this.Label21.Text = "Recurs Every";
		this.GroupBox8.Controls.Add(this.btnIndexOptimization);
		this.GroupBox8.Controls.Add(this.grpMonthlyIO);
		this.GroupBox8.Controls.Add(this.grpWeeklyIO);
		this.GroupBox8.Controls.Add(this.dtpIO);
		this.GroupBox8.Controls.Add(this.Label26);
		this.GroupBox8.Controls.Add(this.Label27);
		this.GroupBox8.Controls.Add(this.txtRecurIO);
		this.GroupBox8.Controls.Add(this.cmbIO);
		this.GroupBox8.Controls.Add(this.Label28);
		this.GroupBox8.Controls.Add(this.Label29);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(6, 401);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(971, 91);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 26;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Index Optimization";
		System.Windows.Forms.Button button31 = this.btnIndexOptimization;
		location = new System.Drawing.Point(862, 24);
		button31.Location = location;
		this.btnIndexOptimization.Name = "btnIndexOptimization";
		System.Windows.Forms.Button button32 = this.btnIndexOptimization;
		size = new System.Drawing.Size(76, 37);
		button32.Size = size;
		this.btnIndexOptimization.TabIndex = 3;
		this.btnIndexOptimization.Text = "Index Optimization";
		this.btnIndexOptimization.UseVisualStyleBackColor = true;
		this.grpMonthlyIO.Controls.Add(this.Label22);
		this.grpMonthlyIO.Controls.Add(this.txtMonthsTheIO);
		this.grpMonthlyIO.Controls.Add(this.Label23);
		this.grpMonthlyIO.Controls.Add(this.cmbDayIO);
		this.grpMonthlyIO.Controls.Add(this.cmbWeekIO);
		this.grpMonthlyIO.Controls.Add(this.Label24);
		this.grpMonthlyIO.Controls.Add(this.txtDayIO);
		this.grpMonthlyIO.Controls.Add(this.Label25);
		this.grpMonthlyIO.Controls.Add(this.txtMonthsDayIO);
		this.grpMonthlyIO.Controls.Add(this.rdoTheIO);
		this.grpMonthlyIO.Controls.Add(this.rdoDayIO);
		this.grpMonthlyIO.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.grpMonthlyIO;
		location = new System.Drawing.Point(287, 21);
		groupBox15.Location = location;
		this.grpMonthlyIO.Name = "grpMonthlyIO";
		System.Windows.Forms.GroupBox groupBox16 = this.grpMonthlyIO;
		size = new System.Drawing.Size(493, 61);
		groupBox16.Size = size;
		this.grpMonthlyIO.TabIndex = 4;
		this.grpMonthlyIO.TabStop = false;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label22;
		location = new System.Drawing.Point(437, 40);
		label27.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label28 = this.Label22;
		size = new System.Drawing.Size(48, 13);
		label28.Size = size;
		this.Label22.TabIndex = 33;
		this.Label22.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown12 = this.txtMonthsTheIO;
		location = new System.Drawing.Point(367, 36);
		numericUpDown12.Location = location;
		maximum = (this.txtMonthsTheIO.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsTheIO.Name = "txtMonthsTheIO";
		System.Windows.Forms.NumericUpDown numericUpDown13 = this.txtMonthsTheIO;
		size = new System.Drawing.Size(66, 20);
		numericUpDown13.Size = size;
		this.txtMonthsTheIO.TabIndex = 32;
		maximum = (this.txtMonthsTheIO.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label23;
		location = new System.Drawing.Point(311, 39);
		label29.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label30 = this.Label23;
		size = new System.Drawing.Size(45, 13);
		label30.Size = size;
		this.Label23.TabIndex = 31;
		this.Label23.Text = "of every";
		this.cmbDayIO.FormattingEnabled = true;
		this.cmbDayIO.Items.AddRange(new object[10] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Day", "Weekday", "Weekend Day" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbDayIO;
		location = new System.Drawing.Point(182, 36);
		comboBox7.Location = location;
		this.cmbDayIO.Name = "cmbDayIO";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbDayIO;
		size = new System.Drawing.Size(121, 21);
		comboBox8.Size = size;
		this.cmbDayIO.TabIndex = 30;
		this.cmbWeekIO.FormattingEnabled = true;
		this.cmbWeekIO.Items.AddRange(new object[5] { "First", "Second", "Third", "Fourth", "Last" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbWeekIO;
		location = new System.Drawing.Point(69, 36);
		comboBox9.Location = location;
		this.cmbWeekIO.Name = "cmbWeekIO";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbWeekIO;
		size = new System.Drawing.Size(103, 21);
		comboBox10.Size = size;
		this.cmbWeekIO.TabIndex = 29;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label24;
		location = new System.Drawing.Point(142, 14);
		label31.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label32 = this.Label24;
		size = new System.Drawing.Size(45, 13);
		label32.Size = size;
		this.Label24.TabIndex = 28;
		this.Label24.Text = "of every";
		System.Windows.Forms.NumericUpDown numericUpDown14 = this.txtDayIO;
		location = new System.Drawing.Point(70, 11);
		numericUpDown14.Location = location;
		maximum = (this.txtDayIO.Maximum = new decimal(new int[4] { 31, 0, 0, 0 }));
		this.txtDayIO.Name = "txtDayIO";
		System.Windows.Forms.NumericUpDown numericUpDown15 = this.txtDayIO;
		size = new System.Drawing.Size(66, 20);
		numericUpDown15.Size = size;
		this.txtDayIO.TabIndex = 27;
		maximum = (this.txtDayIO.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label25;
		location = new System.Drawing.Point(273, 13);
		label33.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label34 = this.Label25;
		size = new System.Drawing.Size(48, 13);
		label34.Size = size;
		this.Label25.TabIndex = 26;
		this.Label25.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown16 = this.txtMonthsDayIO;
		location = new System.Drawing.Point(201, 11);
		numericUpDown16.Location = location;
		maximum = (this.txtMonthsDayIO.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsDayIO.Name = "txtMonthsDayIO";
		System.Windows.Forms.NumericUpDown numericUpDown17 = this.txtMonthsDayIO;
		size = new System.Drawing.Size(66, 20);
		numericUpDown17.Size = size;
		this.txtMonthsDayIO.TabIndex = 25;
		maximum = (this.txtMonthsDayIO.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.rdoTheIO.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoTheIO;
		location = new System.Drawing.Point(10, 38);
		radioButton5.Location = location;
		this.rdoTheIO.Name = "rdoTheIO";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoTheIO;
		size = new System.Drawing.Size(44, 17);
		radioButton6.Size = size;
		this.rdoTheIO.TabIndex = 24;
		this.rdoTheIO.TabStop = true;
		this.rdoTheIO.Text = "The";
		this.rdoTheIO.UseVisualStyleBackColor = true;
		this.rdoDayIO.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoDayIO;
		location = new System.Drawing.Point(10, 11);
		radioButton7.Location = location;
		this.rdoDayIO.Name = "rdoDayIO";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoDayIO;
		size = new System.Drawing.Size(44, 17);
		radioButton8.Size = size;
		this.rdoDayIO.TabIndex = 23;
		this.rdoDayIO.TabStop = true;
		this.rdoDayIO.Text = "Day";
		this.rdoDayIO.UseVisualStyleBackColor = true;
		this.grpWeeklyIO.Controls.Add(this.chkSunIO);
		this.grpWeeklyIO.Controls.Add(this.chkTueIO);
		this.grpWeeklyIO.Controls.Add(this.chkSatIO);
		this.grpWeeklyIO.Controls.Add(this.chkMonIO);
		this.grpWeeklyIO.Controls.Add(this.chkFriIO);
		this.grpWeeklyIO.Controls.Add(this.chkWedIO);
		this.grpWeeklyIO.Controls.Add(this.chkThuIO);
		this.grpWeeklyIO.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpWeeklyIO;
		location = new System.Drawing.Point(321, 11);
		groupBox17.Location = location;
		this.grpWeeklyIO.Name = "grpWeeklyIO";
		System.Windows.Forms.GroupBox groupBox18 = this.grpWeeklyIO;
		size = new System.Drawing.Size(392, 61);
		groupBox18.Size = size;
		this.grpWeeklyIO.TabIndex = 1;
		this.grpWeeklyIO.TabStop = false;
		this.chkSunIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkSunIO;
		location = new System.Drawing.Point(204, 31);
		checkBox15.Location = location;
		this.chkSunIO.Name = "chkSunIO";
		System.Windows.Forms.CheckBox checkBox16 = this.chkSunIO;
		size = new System.Drawing.Size(62, 17);
		checkBox16.Size = size;
		this.chkSunIO.TabIndex = 5;
		this.chkSunIO.Text = "Sunday";
		this.chkSunIO.UseVisualStyleBackColor = true;
		this.chkTueIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkTueIO;
		location = new System.Drawing.Point(103, 11);
		checkBox17.Location = location;
		this.chkTueIO.Name = "chkTueIO";
		System.Windows.Forms.CheckBox checkBox18 = this.chkTueIO;
		size = new System.Drawing.Size(67, 17);
		checkBox18.Size = size;
		this.chkTueIO.TabIndex = 1;
		this.chkTueIO.Text = "Tuesday";
		this.chkTueIO.UseVisualStyleBackColor = true;
		this.chkSatIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkSatIO;
		location = new System.Drawing.Point(103, 31);
		checkBox19.Location = location;
		this.chkSatIO.Name = "chkSatIO";
		System.Windows.Forms.CheckBox checkBox20 = this.chkSatIO;
		size = new System.Drawing.Size(68, 17);
		checkBox20.Size = size;
		this.chkSatIO.TabIndex = 4;
		this.chkSatIO.Text = "Saturday";
		this.chkSatIO.UseVisualStyleBackColor = true;
		this.chkMonIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkMonIO;
		location = new System.Drawing.Point(9, 11);
		checkBox21.Location = location;
		this.chkMonIO.Name = "chkMonIO";
		System.Windows.Forms.CheckBox checkBox22 = this.chkMonIO;
		size = new System.Drawing.Size(64, 17);
		checkBox22.Size = size;
		this.chkMonIO.TabIndex = 0;
		this.chkMonIO.Text = "Monday";
		this.chkMonIO.UseVisualStyleBackColor = true;
		this.chkFriIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkFriIO;
		location = new System.Drawing.Point(9, 30);
		checkBox23.Location = location;
		this.chkFriIO.Name = "chkFriIO";
		System.Windows.Forms.CheckBox checkBox24 = this.chkFriIO;
		size = new System.Drawing.Size(54, 17);
		checkBox24.Size = size;
		this.chkFriIO.TabIndex = 3;
		this.chkFriIO.Text = "Friday";
		this.chkFriIO.UseVisualStyleBackColor = true;
		this.chkWedIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkWedIO;
		location = new System.Drawing.Point(204, 11);
		checkBox25.Location = location;
		this.chkWedIO.Name = "chkWedIO";
		System.Windows.Forms.CheckBox checkBox26 = this.chkWedIO;
		size = new System.Drawing.Size(83, 17);
		checkBox26.Size = size;
		this.chkWedIO.TabIndex = 1;
		this.chkWedIO.Text = "Wednesday";
		this.chkWedIO.UseVisualStyleBackColor = true;
		this.chkThuIO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkThuIO;
		location = new System.Drawing.Point(315, 11);
		checkBox27.Location = location;
		this.chkThuIO.Name = "chkThuIO";
		System.Windows.Forms.CheckBox checkBox28 = this.chkThuIO;
		size = new System.Drawing.Size(70, 17);
		checkBox28.Size = size;
		this.chkThuIO.TabIndex = 2;
		this.chkThuIO.Text = "Thursday";
		this.chkThuIO.UseVisualStyleBackColor = true;
		this.dtpIO.Checked = false;
		this.dtpIO.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpIO;
		location = new System.Drawing.Point(138, 38);
		dateTimePicker9.Location = location;
		this.dtpIO.Name = "dtpIO";
		this.dtpIO.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpIO;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker10.Size = size;
		this.dtpIO.TabIndex = 1;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label26;
		location = new System.Drawing.Point(212, 67);
		label35.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label36 = this.Label26;
		size = new System.Drawing.Size(37, 13);
		label36.Size = size;
		this.Label26.TabIndex = 17;
		this.Label26.Text = "Day(s)";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label27;
		location = new System.Drawing.Point(6, 41);
		label37.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label38 = this.Label27;
		size = new System.Drawing.Size(77, 13);
		label38.Size = size;
		this.Label27.TabIndex = 0;
		this.Label27.Text = "Occur Once at";
		System.Windows.Forms.NumericUpDown numericUpDown18 = this.txtRecurIO;
		location = new System.Drawing.Point(139, 62);
		numericUpDown18.Location = location;
		this.txtRecurIO.Name = "txtRecurIO";
		System.Windows.Forms.NumericUpDown numericUpDown19 = this.txtRecurIO;
		size = new System.Drawing.Size(66, 20);
		numericUpDown19.Size = size;
		this.txtRecurIO.TabIndex = 2;
		maximum = (this.txtRecurIO.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.cmbIO.FormattingEnabled = true;
		this.cmbIO.Items.AddRange(new object[3] { "Daily", "Weekly", "Monthly" });
		System.Windows.Forms.ComboBox comboBox11 = this.cmbIO;
		location = new System.Drawing.Point(138, 11);
		comboBox11.Location = location;
		this.cmbIO.Name = "cmbIO";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbIO;
		size = new System.Drawing.Size(133, 21);
		comboBox12.Size = size;
		this.cmbIO.TabIndex = 0;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label28;
		location = new System.Drawing.Point(6, 16);
		label39.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label40 = this.Label28;
		size = new System.Drawing.Size(130, 13);
		label40.Size = size;
		this.Label28.TabIndex = 0;
		this.Label28.Text = "Index Optimization Occurs";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label29;
		location = new System.Drawing.Point(6, 67);
		label41.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label42 = this.Label29;
		size = new System.Drawing.Size(71, 13);
		label42.Size = size;
		this.Label29.TabIndex = 2;
		this.Label29.Text = "Recurs Every";
		this.GroupBox4.Controls.Add(this.cmbTransOccur);
		this.GroupBox4.Controls.Add(this.txtTransOccur);
		this.GroupBox4.Controls.Add(this.Label34);
		this.GroupBox4.Controls.Add(this.dtpTransBackupStart);
		this.GroupBox4.Controls.Add(this.Label32);
		this.GroupBox4.Controls.Add(this.btnTransBackup);
		this.GroupBox4.Controls.Add(this.grpMonthlyTrans);
		this.GroupBox4.Controls.Add(this.grpWeeklyTrans);
		this.GroupBox4.Controls.Add(this.dtpTransBackupEnd);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.Label11);
		this.GroupBox4.Controls.Add(this.txtRecurTrans);
		this.GroupBox4.Controls.Add(this.cmbTransBackup);
		this.GroupBox4.Controls.Add(this.Label12);
		this.GroupBox4.Controls.Add(this.Label13);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(6, 133);
		groupBox19.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		size = new System.Drawing.Size(971, 138);
		groupBox20.Size = size;
		this.GroupBox4.TabIndex = 24;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Transactional DB Backup";
		this.cmbTransOccur.FormattingEnabled = true;
		this.cmbTransOccur.Items.AddRange(new object[3] { "hour(s)", "minute(s)", "second(s)" });
		System.Windows.Forms.ComboBox comboBox13 = this.cmbTransOccur;
		location = new System.Drawing.Point(215, 76);
		comboBox13.Location = location;
		this.cmbTransOccur.Name = "cmbTransOccur";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbTransOccur;
		size = new System.Drawing.Size(98, 21);
		comboBox14.Size = size;
		this.cmbTransOccur.TabIndex = 31;
		System.Windows.Forms.NumericUpDown numericUpDown20 = this.txtTransOccur;
		location = new System.Drawing.Point(139, 77);
		numericUpDown20.Location = location;
		maximum = (this.txtTransOccur.Maximum = new decimal(new int[4] { 60, 0, 0, 0 }));
		this.txtTransOccur.Name = "txtTransOccur";
		System.Windows.Forms.NumericUpDown numericUpDown21 = this.txtTransOccur;
		size = new System.Drawing.Size(66, 20);
		numericUpDown21.Size = size;
		this.txtTransOccur.TabIndex = 10;
		maximum = (this.txtTransOccur.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label34;
		location = new System.Drawing.Point(6, 82);
		label43.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label44 = this.Label34;
		size = new System.Drawing.Size(71, 13);
		label44.Size = size;
		this.Label34.TabIndex = 8;
		this.Label34.Text = "Occurs Every";
		this.dtpTransBackupStart.Checked = false;
		this.dtpTransBackupStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpTransBackupStart;
		location = new System.Drawing.Point(500, 75);
		dateTimePicker11.Location = location;
		this.dtpTransBackupStart.Name = "dtpTransBackupStart";
		this.dtpTransBackupStart.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpTransBackupStart;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker12.Size = size;
		this.dtpTransBackupStart.TabIndex = 7;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label32;
		location = new System.Drawing.Point(368, 78);
		label45.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label46 = this.Label32;
		size = new System.Drawing.Size(55, 13);
		label46.Size = size;
		this.Label32.TabIndex = 6;
		this.Label32.Text = "Starting at";
		System.Windows.Forms.Button button33 = this.btnTransBackup;
		location = new System.Drawing.Point(862, 52);
		button33.Location = location;
		this.btnTransBackup.Name = "btnTransBackup";
		System.Windows.Forms.Button button34 = this.btnTransBackup;
		size = new System.Drawing.Size(76, 37);
		button34.Size = size;
		this.btnTransBackup.TabIndex = 5;
		this.btnTransBackup.Text = "Transaction DB Backup";
		this.btnTransBackup.UseVisualStyleBackColor = true;
		this.grpMonthlyTrans.Controls.Add(this.Label5);
		this.grpMonthlyTrans.Controls.Add(this.txtMonthsTheTrans);
		this.grpMonthlyTrans.Controls.Add(this.Label7);
		this.grpMonthlyTrans.Controls.Add(this.cmbDayTrans);
		this.grpMonthlyTrans.Controls.Add(this.cmbWeekTrans);
		this.grpMonthlyTrans.Controls.Add(this.Label8);
		this.grpMonthlyTrans.Controls.Add(this.txtDayTrans);
		this.grpMonthlyTrans.Controls.Add(this.Label9);
		this.grpMonthlyTrans.Controls.Add(this.txtMonthsDayTrans);
		this.grpMonthlyTrans.Controls.Add(this.rdoTheTrans);
		this.grpMonthlyTrans.Controls.Add(this.rdoDayTrans);
		this.grpMonthlyTrans.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.grpMonthlyTrans;
		location = new System.Drawing.Point(287, 9);
		groupBox21.Location = location;
		this.grpMonthlyTrans.Name = "grpMonthlyTrans";
		System.Windows.Forms.GroupBox groupBox22 = this.grpMonthlyTrans;
		size = new System.Drawing.Size(493, 61);
		groupBox22.Size = size;
		this.grpMonthlyTrans.TabIndex = 4;
		this.grpMonthlyTrans.TabStop = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label5;
		location = new System.Drawing.Point(437, 40);
		label47.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label48 = this.Label5;
		size = new System.Drawing.Size(48, 13);
		label48.Size = size;
		this.Label5.TabIndex = 33;
		this.Label5.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown22 = this.txtMonthsTheTrans;
		location = new System.Drawing.Point(367, 36);
		numericUpDown22.Location = location;
		maximum = (this.txtMonthsTheTrans.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsTheTrans.Name = "txtMonthsTheTrans";
		System.Windows.Forms.NumericUpDown numericUpDown23 = this.txtMonthsTheTrans;
		size = new System.Drawing.Size(66, 20);
		numericUpDown23.Size = size;
		this.txtMonthsTheTrans.TabIndex = 32;
		maximum = (this.txtMonthsTheTrans.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label7;
		location = new System.Drawing.Point(311, 39);
		label49.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label50 = this.Label7;
		size = new System.Drawing.Size(45, 13);
		label50.Size = size;
		this.Label7.TabIndex = 31;
		this.Label7.Text = "of every";
		this.cmbDayTrans.FormattingEnabled = true;
		this.cmbDayTrans.Items.AddRange(new object[10] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Day", "Weekday", "Weekend Day" });
		System.Windows.Forms.ComboBox comboBox15 = this.cmbDayTrans;
		location = new System.Drawing.Point(182, 36);
		comboBox15.Location = location;
		this.cmbDayTrans.Name = "cmbDayTrans";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbDayTrans;
		size = new System.Drawing.Size(121, 21);
		comboBox16.Size = size;
		this.cmbDayTrans.TabIndex = 30;
		this.cmbWeekTrans.FormattingEnabled = true;
		this.cmbWeekTrans.Items.AddRange(new object[5] { "First", "Second", "Third", "Fourth", "Last" });
		System.Windows.Forms.ComboBox comboBox17 = this.cmbWeekTrans;
		location = new System.Drawing.Point(69, 36);
		comboBox17.Location = location;
		this.cmbWeekTrans.Name = "cmbWeekTrans";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbWeekTrans;
		size = new System.Drawing.Size(103, 21);
		comboBox18.Size = size;
		this.cmbWeekTrans.TabIndex = 29;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label8;
		location = new System.Drawing.Point(142, 14);
		label51.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label52 = this.Label8;
		size = new System.Drawing.Size(45, 13);
		label52.Size = size;
		this.Label8.TabIndex = 28;
		this.Label8.Text = "of every";
		System.Windows.Forms.NumericUpDown numericUpDown24 = this.txtDayTrans;
		location = new System.Drawing.Point(70, 11);
		numericUpDown24.Location = location;
		maximum = (this.txtDayTrans.Maximum = new decimal(new int[4] { 31, 0, 0, 0 }));
		this.txtDayTrans.Name = "txtDayTrans";
		System.Windows.Forms.NumericUpDown numericUpDown25 = this.txtDayTrans;
		size = new System.Drawing.Size(66, 20);
		numericUpDown25.Size = size;
		this.txtDayTrans.TabIndex = 27;
		maximum = (this.txtDayTrans.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label9;
		location = new System.Drawing.Point(273, 13);
		label53.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label54 = this.Label9;
		size = new System.Drawing.Size(48, 13);
		label54.Size = size;
		this.Label9.TabIndex = 26;
		this.Label9.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown26 = this.txtMonthsDayTrans;
		location = new System.Drawing.Point(201, 11);
		numericUpDown26.Location = location;
		maximum = (this.txtMonthsDayTrans.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsDayTrans.Name = "txtMonthsDayTrans";
		System.Windows.Forms.NumericUpDown numericUpDown27 = this.txtMonthsDayTrans;
		size = new System.Drawing.Size(66, 20);
		numericUpDown27.Size = size;
		this.txtMonthsDayTrans.TabIndex = 25;
		maximum = (this.txtMonthsDayTrans.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.rdoTheTrans.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoTheTrans;
		location = new System.Drawing.Point(10, 38);
		radioButton9.Location = location;
		this.rdoTheTrans.Name = "rdoTheTrans";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoTheTrans;
		size = new System.Drawing.Size(44, 17);
		radioButton10.Size = size;
		this.rdoTheTrans.TabIndex = 24;
		this.rdoTheTrans.TabStop = true;
		this.rdoTheTrans.Text = "The";
		this.rdoTheTrans.UseVisualStyleBackColor = true;
		this.rdoDayTrans.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoDayTrans;
		location = new System.Drawing.Point(10, 11);
		radioButton11.Location = location;
		this.rdoDayTrans.Name = "rdoDayTrans";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoDayTrans;
		size = new System.Drawing.Size(44, 17);
		radioButton12.Size = size;
		this.rdoDayTrans.TabIndex = 23;
		this.rdoDayTrans.TabStop = true;
		this.rdoDayTrans.Text = "Day";
		this.rdoDayTrans.UseVisualStyleBackColor = true;
		this.grpWeeklyTrans.Controls.Add(this.chkSun);
		this.grpWeeklyTrans.Controls.Add(this.chkTue);
		this.grpWeeklyTrans.Controls.Add(this.chkSat);
		this.grpWeeklyTrans.Controls.Add(this.chkMon);
		this.grpWeeklyTrans.Controls.Add(this.chkFri);
		this.grpWeeklyTrans.Controls.Add(this.chkWed);
		this.grpWeeklyTrans.Controls.Add(this.chkThu);
		this.grpWeeklyTrans.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.grpWeeklyTrans;
		location = new System.Drawing.Point(312, 8);
		groupBox23.Location = location;
		this.grpWeeklyTrans.Name = "grpWeeklyTrans";
		System.Windows.Forms.GroupBox groupBox24 = this.grpWeeklyTrans;
		size = new System.Drawing.Size(392, 61);
		groupBox24.Size = size;
		this.grpWeeklyTrans.TabIndex = 1;
		this.grpWeeklyTrans.TabStop = false;
		this.chkSun.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chkSun;
		location = new System.Drawing.Point(204, 31);
		checkBox29.Location = location;
		this.chkSun.Name = "chkSun";
		System.Windows.Forms.CheckBox checkBox30 = this.chkSun;
		size = new System.Drawing.Size(62, 17);
		checkBox30.Size = size;
		this.chkSun.TabIndex = 5;
		this.chkSun.Text = "Sunday";
		this.chkSun.UseVisualStyleBackColor = true;
		this.chkTue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chkTue;
		location = new System.Drawing.Point(103, 11);
		checkBox31.Location = location;
		this.chkTue.Name = "chkTue";
		System.Windows.Forms.CheckBox checkBox32 = this.chkTue;
		size = new System.Drawing.Size(67, 17);
		checkBox32.Size = size;
		this.chkTue.TabIndex = 1;
		this.chkTue.Text = "Tuesday";
		this.chkTue.UseVisualStyleBackColor = true;
		this.chkSat.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox33 = this.chkSat;
		location = new System.Drawing.Point(103, 31);
		checkBox33.Location = location;
		this.chkSat.Name = "chkSat";
		System.Windows.Forms.CheckBox checkBox34 = this.chkSat;
		size = new System.Drawing.Size(68, 17);
		checkBox34.Size = size;
		this.chkSat.TabIndex = 4;
		this.chkSat.Text = "Saturday";
		this.chkSat.UseVisualStyleBackColor = true;
		this.chkMon.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chkMon;
		location = new System.Drawing.Point(9, 11);
		checkBox35.Location = location;
		this.chkMon.Name = "chkMon";
		System.Windows.Forms.CheckBox checkBox36 = this.chkMon;
		size = new System.Drawing.Size(64, 17);
		checkBox36.Size = size;
		this.chkMon.TabIndex = 0;
		this.chkMon.Text = "Monday";
		this.chkMon.UseVisualStyleBackColor = true;
		this.chkFri.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox37 = this.chkFri;
		location = new System.Drawing.Point(9, 30);
		checkBox37.Location = location;
		this.chkFri.Name = "chkFri";
		System.Windows.Forms.CheckBox checkBox38 = this.chkFri;
		size = new System.Drawing.Size(54, 17);
		checkBox38.Size = size;
		this.chkFri.TabIndex = 3;
		this.chkFri.Text = "Friday";
		this.chkFri.UseVisualStyleBackColor = true;
		this.chkWed.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox39 = this.chkWed;
		location = new System.Drawing.Point(204, 11);
		checkBox39.Location = location;
		this.chkWed.Name = "chkWed";
		System.Windows.Forms.CheckBox checkBox40 = this.chkWed;
		size = new System.Drawing.Size(83, 17);
		checkBox40.Size = size;
		this.chkWed.TabIndex = 1;
		this.chkWed.Text = "Wednesday";
		this.chkWed.UseVisualStyleBackColor = true;
		this.chkThu.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox41 = this.chkThu;
		location = new System.Drawing.Point(315, 11);
		checkBox41.Location = location;
		this.chkThu.Name = "chkThu";
		System.Windows.Forms.CheckBox checkBox42 = this.chkThu;
		size = new System.Drawing.Size(70, 17);
		checkBox42.Size = size;
		this.chkThu.TabIndex = 2;
		this.chkThu.Text = "Thursday";
		this.chkThu.UseVisualStyleBackColor = true;
		this.dtpTransBackupEnd.Checked = false;
		this.dtpTransBackupEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpTransBackupEnd;
		location = new System.Drawing.Point(500, 99);
		dateTimePicker13.Location = location;
		this.dtpTransBackupEnd.Name = "dtpTransBackupEnd";
		this.dtpTransBackupEnd.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpTransBackupEnd;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker14.Size = size;
		this.dtpTransBackupEnd.TabIndex = 1;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label10;
		location = new System.Drawing.Point(212, 48);
		label55.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label56 = this.Label10;
		size = new System.Drawing.Size(37, 13);
		label56.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Day(s)";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label11;
		location = new System.Drawing.Point(368, 101);
		label57.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label58 = this.Label11;
		size = new System.Drawing.Size(52, 13);
		label58.Size = size;
		this.Label11.TabIndex = 0;
		this.Label11.Text = "Ending at";
		System.Windows.Forms.NumericUpDown numericUpDown28 = this.txtRecurTrans;
		location = new System.Drawing.Point(139, 43);
		numericUpDown28.Location = location;
		this.txtRecurTrans.Name = "txtRecurTrans";
		System.Windows.Forms.NumericUpDown numericUpDown29 = this.txtRecurTrans;
		size = new System.Drawing.Size(66, 20);
		numericUpDown29.Size = size;
		this.txtRecurTrans.TabIndex = 4;
		maximum = (this.txtRecurTrans.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.cmbTransBackup.FormattingEnabled = true;
		this.cmbTransBackup.Items.AddRange(new object[3] { "Daily", "Weekly", "Monthly" });
		System.Windows.Forms.ComboBox comboBox19 = this.cmbTransBackup;
		location = new System.Drawing.Point(138, 11);
		comboBox19.Location = location;
		this.cmbTransBackup.Name = "cmbTransBackup";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbTransBackup;
		size = new System.Drawing.Size(133, 21);
		comboBox20.Size = size;
		this.cmbTransBackup.TabIndex = 0;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label12;
		location = new System.Drawing.Point(6, 16);
		label59.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label60 = this.Label12;
		size = new System.Drawing.Size(81, 13);
		label60.Size = size;
		this.Label12.TabIndex = 0;
		this.Label12.Text = "Backup Occurs";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label13;
		location = new System.Drawing.Point(6, 48);
		label61.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label62 = this.Label13;
		size = new System.Drawing.Size(71, 13);
		label62.Size = size;
		this.Label13.TabIndex = 2;
		this.Label13.Text = "Recurs Every";
		this.grpFullBackup.Controls.Add(this.btnFullBackup);
		this.grpFullBackup.Controls.Add(this.grpMonthlyFull);
		this.grpFullBackup.Controls.Add(this.grpWeeklyFull);
		this.grpFullBackup.Controls.Add(this.dtpFullBackup);
		this.grpFullBackup.Controls.Add(this.lblRecurs);
		this.grpFullBackup.Controls.Add(this.Label6);
		this.grpFullBackup.Controls.Add(this.txtRecurFull);
		this.grpFullBackup.Controls.Add(this.cmbFullBackup);
		this.grpFullBackup.Controls.Add(this.Label4);
		this.grpFullBackup.Controls.Add(this.lblRecursEvery);
		this.grpFullBackup.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.grpFullBackup;
		location = new System.Drawing.Point(6, 34);
		groupBox25.Location = location;
		this.grpFullBackup.Name = "grpFullBackup";
		System.Windows.Forms.GroupBox groupBox26 = this.grpFullBackup;
		size = new System.Drawing.Size(971, 90);
		groupBox26.Size = size;
		this.grpFullBackup.TabIndex = 0;
		this.grpFullBackup.TabStop = false;
		this.grpFullBackup.Text = "Full DB Backup";
		System.Windows.Forms.Button button35 = this.btnFullBackup;
		location = new System.Drawing.Point(862, 27);
		button35.Location = location;
		this.btnFullBackup.Name = "btnFullBackup";
		System.Windows.Forms.Button button36 = this.btnFullBackup;
		size = new System.Drawing.Size(76, 37);
		button36.Size = size;
		this.btnFullBackup.TabIndex = 3;
		this.btnFullBackup.Text = "Full DB Backup";
		this.btnFullBackup.UseVisualStyleBackColor = true;
		this.grpMonthlyFull.Controls.Add(this.lblMonths);
		this.grpMonthlyFull.Controls.Add(this.txtMonthsTheFull);
		this.grpMonthlyFull.Controls.Add(this.lblevery);
		this.grpMonthlyFull.Controls.Add(this.cmbDayFull);
		this.grpMonthlyFull.Controls.Add(this.cmbWeekFull);
		this.grpMonthlyFull.Controls.Add(this.lbleveryday);
		this.grpMonthlyFull.Controls.Add(this.txtDayFull);
		this.grpMonthlyFull.Controls.Add(this.lblEveryMonth);
		this.grpMonthlyFull.Controls.Add(this.txtMonthsDayFull);
		this.grpMonthlyFull.Controls.Add(this.rdoTheFull);
		this.grpMonthlyFull.Controls.Add(this.rdoDayFull);
		this.grpMonthlyFull.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.grpMonthlyFull;
		location = new System.Drawing.Point(287, 16);
		groupBox27.Location = location;
		this.grpMonthlyFull.Name = "grpMonthlyFull";
		System.Windows.Forms.GroupBox groupBox28 = this.grpMonthlyFull;
		size = new System.Drawing.Size(493, 61);
		groupBox28.Size = size;
		this.grpMonthlyFull.TabIndex = 4;
		this.grpMonthlyFull.TabStop = false;
		this.grpMonthlyFull.Visible = false;
		this.lblMonths.AutoSize = true;
		System.Windows.Forms.Label label63 = this.lblMonths;
		location = new System.Drawing.Point(437, 40);
		label63.Location = location;
		this.lblMonths.Name = "lblMonths";
		System.Windows.Forms.Label label64 = this.lblMonths;
		size = new System.Drawing.Size(48, 13);
		label64.Size = size;
		this.lblMonths.TabIndex = 33;
		this.lblMonths.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown30 = this.txtMonthsTheFull;
		location = new System.Drawing.Point(367, 36);
		numericUpDown30.Location = location;
		maximum = (this.txtMonthsTheFull.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsTheFull.Name = "txtMonthsTheFull";
		System.Windows.Forms.NumericUpDown numericUpDown31 = this.txtMonthsTheFull;
		size = new System.Drawing.Size(66, 20);
		numericUpDown31.Size = size;
		this.txtMonthsTheFull.TabIndex = 32;
		maximum = (this.txtMonthsTheFull.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.lblevery.AutoSize = true;
		System.Windows.Forms.Label label65 = this.lblevery;
		location = new System.Drawing.Point(311, 39);
		label65.Location = location;
		this.lblevery.Name = "lblevery";
		System.Windows.Forms.Label label66 = this.lblevery;
		size = new System.Drawing.Size(45, 13);
		label66.Size = size;
		this.lblevery.TabIndex = 31;
		this.lblevery.Text = "of every";
		this.cmbDayFull.FormattingEnabled = true;
		this.cmbDayFull.Items.AddRange(new object[10] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Day", "Weekday", "Weekend Day" });
		System.Windows.Forms.ComboBox comboBox21 = this.cmbDayFull;
		location = new System.Drawing.Point(182, 36);
		comboBox21.Location = location;
		this.cmbDayFull.Name = "cmbDayFull";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbDayFull;
		size = new System.Drawing.Size(121, 21);
		comboBox22.Size = size;
		this.cmbDayFull.TabIndex = 30;
		this.cmbWeekFull.FormattingEnabled = true;
		this.cmbWeekFull.Items.AddRange(new object[5] { "First", "Second", "Third", "Fourth", "Last" });
		System.Windows.Forms.ComboBox comboBox23 = this.cmbWeekFull;
		location = new System.Drawing.Point(69, 36);
		comboBox23.Location = location;
		this.cmbWeekFull.Name = "cmbWeekFull";
		System.Windows.Forms.ComboBox comboBox24 = this.cmbWeekFull;
		size = new System.Drawing.Size(103, 21);
		comboBox24.Size = size;
		this.cmbWeekFull.TabIndex = 29;
		this.lbleveryday.AutoSize = true;
		System.Windows.Forms.Label label67 = this.lbleveryday;
		location = new System.Drawing.Point(142, 14);
		label67.Location = location;
		this.lbleveryday.Name = "lbleveryday";
		System.Windows.Forms.Label label68 = this.lbleveryday;
		size = new System.Drawing.Size(45, 13);
		label68.Size = size;
		this.lbleveryday.TabIndex = 28;
		this.lbleveryday.Text = "of every";
		System.Windows.Forms.NumericUpDown numericUpDown32 = this.txtDayFull;
		location = new System.Drawing.Point(70, 11);
		numericUpDown32.Location = location;
		maximum = (this.txtDayFull.Maximum = new decimal(new int[4] { 31, 0, 0, 0 }));
		this.txtDayFull.Name = "txtDayFull";
		System.Windows.Forms.NumericUpDown numericUpDown33 = this.txtDayFull;
		size = new System.Drawing.Size(66, 20);
		numericUpDown33.Size = size;
		this.txtDayFull.TabIndex = 27;
		maximum = (this.txtDayFull.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.lblEveryMonth.AutoSize = true;
		System.Windows.Forms.Label label69 = this.lblEveryMonth;
		location = new System.Drawing.Point(273, 13);
		label69.Location = location;
		this.lblEveryMonth.Name = "lblEveryMonth";
		System.Windows.Forms.Label label70 = this.lblEveryMonth;
		size = new System.Drawing.Size(48, 13);
		label70.Size = size;
		this.lblEveryMonth.TabIndex = 26;
		this.lblEveryMonth.Text = "Month(s)";
		System.Windows.Forms.NumericUpDown numericUpDown34 = this.txtMonthsDayFull;
		location = new System.Drawing.Point(201, 11);
		numericUpDown34.Location = location;
		maximum = (this.txtMonthsDayFull.Maximum = new decimal(new int[4] { 99, 0, 0, 0 }));
		this.txtMonthsDayFull.Name = "txtMonthsDayFull";
		System.Windows.Forms.NumericUpDown numericUpDown35 = this.txtMonthsDayFull;
		size = new System.Drawing.Size(66, 20);
		numericUpDown35.Size = size;
		this.txtMonthsDayFull.TabIndex = 25;
		maximum = (this.txtMonthsDayFull.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.rdoTheFull.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoTheFull;
		location = new System.Drawing.Point(10, 38);
		radioButton13.Location = location;
		this.rdoTheFull.Name = "rdoTheFull";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoTheFull;
		size = new System.Drawing.Size(44, 17);
		radioButton14.Size = size;
		this.rdoTheFull.TabIndex = 24;
		this.rdoTheFull.TabStop = true;
		this.rdoTheFull.Text = "The";
		this.rdoTheFull.UseVisualStyleBackColor = true;
		this.rdoDayFull.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoDayFull;
		location = new System.Drawing.Point(10, 11);
		radioButton15.Location = location;
		this.rdoDayFull.Name = "rdoDayFull";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoDayFull;
		size = new System.Drawing.Size(44, 17);
		radioButton16.Size = size;
		this.rdoDayFull.TabIndex = 23;
		this.rdoDayFull.TabStop = true;
		this.rdoDayFull.Text = "Day";
		this.rdoDayFull.UseVisualStyleBackColor = true;
		this.grpWeeklyFull.Controls.Add(this.chkSunday);
		this.grpWeeklyFull.Controls.Add(this.chkTuesday);
		this.grpWeeklyFull.Controls.Add(this.chkSaturday);
		this.grpWeeklyFull.Controls.Add(this.chkMonday);
		this.grpWeeklyFull.Controls.Add(this.chkFriday);
		this.grpWeeklyFull.Controls.Add(this.chkWednesday);
		this.grpWeeklyFull.Controls.Add(this.chkThursday);
		this.grpWeeklyFull.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox29 = this.grpWeeklyFull;
		location = new System.Drawing.Point(320, 19);
		groupBox29.Location = location;
		this.grpWeeklyFull.Name = "grpWeeklyFull";
		System.Windows.Forms.GroupBox groupBox30 = this.grpWeeklyFull;
		size = new System.Drawing.Size(392, 61);
		groupBox30.Size = size;
		this.grpWeeklyFull.TabIndex = 1;
		this.grpWeeklyFull.TabStop = false;
		this.grpWeeklyFull.Visible = false;
		this.chkSunday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox43 = this.chkSunday;
		location = new System.Drawing.Point(204, 31);
		checkBox43.Location = location;
		this.chkSunday.Name = "chkSunday";
		System.Windows.Forms.CheckBox checkBox44 = this.chkSunday;
		size = new System.Drawing.Size(62, 17);
		checkBox44.Size = size;
		this.chkSunday.TabIndex = 5;
		this.chkSunday.Text = "Sunday";
		this.chkSunday.UseVisualStyleBackColor = true;
		this.chkTuesday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox45 = this.chkTuesday;
		location = new System.Drawing.Point(103, 11);
		checkBox45.Location = location;
		this.chkTuesday.Name = "chkTuesday";
		System.Windows.Forms.CheckBox checkBox46 = this.chkTuesday;
		size = new System.Drawing.Size(67, 17);
		checkBox46.Size = size;
		this.chkTuesday.TabIndex = 1;
		this.chkTuesday.Text = "Tuesday";
		this.chkTuesday.UseVisualStyleBackColor = true;
		this.chkSaturday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox47 = this.chkSaturday;
		location = new System.Drawing.Point(103, 31);
		checkBox47.Location = location;
		this.chkSaturday.Name = "chkSaturday";
		System.Windows.Forms.CheckBox checkBox48 = this.chkSaturday;
		size = new System.Drawing.Size(68, 17);
		checkBox48.Size = size;
		this.chkSaturday.TabIndex = 4;
		this.chkSaturday.Text = "Saturday";
		this.chkSaturday.UseVisualStyleBackColor = true;
		this.chkMonday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox49 = this.chkMonday;
		location = new System.Drawing.Point(9, 11);
		checkBox49.Location = location;
		this.chkMonday.Name = "chkMonday";
		System.Windows.Forms.CheckBox checkBox50 = this.chkMonday;
		size = new System.Drawing.Size(64, 17);
		checkBox50.Size = size;
		this.chkMonday.TabIndex = 0;
		this.chkMonday.Text = "Monday";
		this.chkMonday.UseVisualStyleBackColor = true;
		this.chkFriday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox51 = this.chkFriday;
		location = new System.Drawing.Point(9, 30);
		checkBox51.Location = location;
		this.chkFriday.Name = "chkFriday";
		System.Windows.Forms.CheckBox checkBox52 = this.chkFriday;
		size = new System.Drawing.Size(54, 17);
		checkBox52.Size = size;
		this.chkFriday.TabIndex = 3;
		this.chkFriday.Text = "Friday";
		this.chkFriday.UseVisualStyleBackColor = true;
		this.chkWednesday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox53 = this.chkWednesday;
		location = new System.Drawing.Point(204, 11);
		checkBox53.Location = location;
		this.chkWednesday.Name = "chkWednesday";
		System.Windows.Forms.CheckBox checkBox54 = this.chkWednesday;
		size = new System.Drawing.Size(83, 17);
		checkBox54.Size = size;
		this.chkWednesday.TabIndex = 1;
		this.chkWednesday.Text = "Wednesday";
		this.chkWednesday.UseVisualStyleBackColor = true;
		this.chkThursday.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox55 = this.chkThursday;
		location = new System.Drawing.Point(315, 11);
		checkBox55.Location = location;
		this.chkThursday.Name = "chkThursday";
		System.Windows.Forms.CheckBox checkBox56 = this.chkThursday;
		size = new System.Drawing.Size(70, 17);
		checkBox56.Size = size;
		this.chkThursday.TabIndex = 2;
		this.chkThursday.Text = "Thursday";
		this.chkThursday.UseVisualStyleBackColor = true;
		this.dtpFullBackup.Checked = false;
		this.dtpFullBackup.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpFullBackup;
		location = new System.Drawing.Point(138, 38);
		dateTimePicker15.Location = location;
		this.dtpFullBackup.Name = "dtpFullBackup";
		this.dtpFullBackup.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpFullBackup;
		size = new System.Drawing.Size(133, 20);
		dateTimePicker16.Size = size;
		this.dtpFullBackup.TabIndex = 1;
		this.lblRecurs.AutoSize = true;
		System.Windows.Forms.Label label71 = this.lblRecurs;
		location = new System.Drawing.Point(212, 67);
		label71.Location = location;
		this.lblRecurs.Name = "lblRecurs";
		System.Windows.Forms.Label label72 = this.lblRecurs;
		size = new System.Drawing.Size(37, 13);
		label72.Size = size;
		this.lblRecurs.TabIndex = 3;
		this.lblRecurs.Text = "Day(s)";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label6;
		location = new System.Drawing.Point(6, 41);
		label73.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label74 = this.Label6;
		size = new System.Drawing.Size(77, 13);
		label74.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Occur Once at";
		System.Windows.Forms.NumericUpDown numericUpDown36 = this.txtRecurFull;
		location = new System.Drawing.Point(139, 62);
		numericUpDown36.Location = location;
		this.txtRecurFull.Name = "txtRecurFull";
		System.Windows.Forms.NumericUpDown numericUpDown37 = this.txtRecurFull;
		size = new System.Drawing.Size(66, 20);
		numericUpDown37.Size = size;
		this.txtRecurFull.TabIndex = 2;
		maximum = (this.txtRecurFull.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.cmbFullBackup.FormattingEnabled = true;
		this.cmbFullBackup.Items.AddRange(new object[3] { "Daily", "Weekly", "Monthly" });
		System.Windows.Forms.ComboBox comboBox25 = this.cmbFullBackup;
		location = new System.Drawing.Point(138, 11);
		comboBox25.Location = location;
		this.cmbFullBackup.Name = "cmbFullBackup";
		System.Windows.Forms.ComboBox comboBox26 = this.cmbFullBackup;
		size = new System.Drawing.Size(133, 21);
		comboBox26.Size = size;
		this.cmbFullBackup.TabIndex = 0;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label4;
		location = new System.Drawing.Point(6, 16);
		label75.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label76 = this.Label4;
		size = new System.Drawing.Size(81, 13);
		label76.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Backup Occurs";
		this.lblRecursEvery.AutoSize = true;
		System.Windows.Forms.Label label77 = this.lblRecursEvery;
		location = new System.Drawing.Point(6, 67);
		label77.Location = location;
		this.lblRecursEvery.Name = "lblRecursEvery";
		System.Windows.Forms.Label label78 = this.lblRecursEvery;
		size = new System.Drawing.Size(71, 13);
		label78.Size = size;
		this.lblRecursEvery.TabIndex = 2;
		this.lblRecursEvery.Text = "Recurs Every";
		this.tabPgBackupRestore.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage4 = this.tabPgBackupRestore;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabPgBackupRestore.Name = "tabPgBackupRestore";
		System.Windows.Forms.TabPage tabPage5 = this.tabPgBackupRestore;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.tabPgBackupRestore;
		size = new System.Drawing.Size(1020, 526);
		tabPage6.Size = size;
		this.tabPgBackupRestore.TabIndex = 2;
		this.tabPgBackupRestore.Text = "Restore Backup";
		this.tabPgBackupRestore.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.Label31);
		this.GroupBox6.Controls.Add(this.txtDBName);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.Controls.Add(this.btnRestore);
		this.GroupBox6.Controls.Add(this.txtTransPath);
		this.GroupBox6.Controls.Add(this.txtFullPath);
		this.GroupBox6.Controls.Add(this.btnTrans);
		this.GroupBox6.Controls.Add(this.btnFull);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox6;
		location = new System.Drawing.Point(3, 6);
		groupBox31.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox6;
		size = new System.Drawing.Size(1014, 514);
		groupBox32.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label79 = this.Label31;
		location = new System.Drawing.Point(845, 38);
		label79.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label80 = this.Label31;
		size = new System.Drawing.Size(84, 13);
		label80.Size = size;
		this.Label31.TabIndex = 11;
		this.Label31.Text = "Database Name";
		System.Windows.Forms.TextBox textBox3 = this.txtDBName;
		location = new System.Drawing.Point(846, 54);
		textBox3.Location = location;
		this.txtDBName.Name = "txtDBName";
		System.Windows.Forms.TextBox textBox4 = this.txtDBName;
		size = new System.Drawing.Size(155, 20);
		textBox4.Size = size;
		this.txtDBName.TabIndex = 10;
		this.GroupBox9.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox9;
		location = new System.Drawing.Point(6, 266);
		groupBox33.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox9;
		size = new System.Drawing.Size(1000, 209);
		groupBox34.Size = size;
		this.GroupBox9.TabIndex = 9;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Transactional Database Backups";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 19);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 184);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox7.Controls.Add(this.grdFullBackup);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox7;
		location = new System.Drawing.Point(5, 95);
		groupBox35.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox7;
		size = new System.Drawing.Size(1001, 155);
		groupBox36.Size = size;
		this.GroupBox7.TabIndex = 8;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Full Database Backups";
		this.grdFullBackup.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdFullBackup.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdFullBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdFullBackup.GroupByBoxVisible = false;
		this.grdFullBackup.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdFullBackup;
		location = new System.Drawing.Point(9, 18);
		gridEX3.Location = location;
		this.grdFullBackup.Name = "grdFullBackup";
		this.grdFullBackup.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdFullBackup;
		size = new System.Drawing.Size(986, 131);
		gridEX4.Size = size;
		this.grdFullBackup.TabIndex = 6;
		this.grdFullBackup.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdFullBackup.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button37 = this.btnRestore;
		location = new System.Drawing.Point(902, 481);
		button37.Location = location;
		this.btnRestore.Name = "btnRestore";
		System.Windows.Forms.Button button38 = this.btnRestore;
		size = new System.Drawing.Size(104, 23);
		button38.Size = size;
		this.btnRestore.TabIndex = 7;
		this.btnRestore.Text = "Restore Backup";
		this.btnRestore.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtTransPath;
		location = new System.Drawing.Point(6, 56);
		textBox5.Location = location;
		this.txtTransPath.Name = "txtTransPath";
		this.txtTransPath.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtTransPath;
		size = new System.Drawing.Size(609, 20);
		textBox6.Size = size;
		this.txtTransPath.TabIndex = 3;
		System.Windows.Forms.TextBox textBox7 = this.txtFullPath;
		location = new System.Drawing.Point(6, 21);
		textBox7.Location = location;
		this.txtFullPath.Name = "txtFullPath";
		this.txtFullPath.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtFullPath;
		size = new System.Drawing.Size(609, 20);
		textBox8.Size = size;
		this.txtFullPath.TabIndex = 2;
		System.Windows.Forms.Button button39 = this.btnTrans;
		location = new System.Drawing.Point(628, 54);
		button39.Location = location;
		this.btnTrans.Name = "btnTrans";
		System.Windows.Forms.Button button40 = this.btnTrans;
		size = new System.Drawing.Size(192, 23);
		button40.Size = size;
		this.btnTrans.TabIndex = 2;
		this.btnTrans.Text = "Browse Transactional Backup Path";
		this.btnTrans.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnFull;
		location = new System.Drawing.Point(628, 18);
		button41.Location = location;
		this.btnFull.Name = "btnFull";
		System.Windows.Forms.Button button42 = this.btnFull;
		size = new System.Drawing.Size(192, 23);
		button42.Size = size;
		this.btnFull.TabIndex = 1;
		this.btnFull.Text = "Browse Full Backup Path";
		this.btnFull.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 742);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabPgSummary);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAutoBackup";
		this.Text = "Auto backup and replication configuration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel2.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.TabPgSummary.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMins).EndInit();
		this.tabpgBackupSchedule.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpmonthlyIC.ResumeLayout(false);
		this.grpmonthlyIC.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheIC).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayIC).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayIC).EndInit();
		this.grpweeklyIC.ResumeLayout(false);
		this.grpweeklyIC.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurIC).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.grpMonthlyIO.ResumeLayout(false);
		this.grpMonthlyIO.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheIO).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayIO).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayIO).EndInit();
		this.grpWeeklyIO.ResumeLayout(false);
		this.grpWeeklyIO.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurIO).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTransOccur).EndInit();
		this.grpMonthlyTrans.ResumeLayout(false);
		this.grpMonthlyTrans.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheTrans).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayTrans).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayTrans).EndInit();
		this.grpWeeklyTrans.ResumeLayout(false);
		this.grpWeeklyTrans.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurTrans).EndInit();
		this.grpFullBackup.ResumeLayout(false);
		this.grpFullBackup.PerformLayout();
		this.grpMonthlyFull.ResumeLayout(false);
		this.grpMonthlyFull.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsTheFull).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDayFull).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMonthsDayFull).EndInit();
		this.grpWeeklyFull.ResumeLayout(false);
		this.grpWeeklyFull.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRecurFull).EndInit();
		this.tabPgBackupRestore.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdFullBackup).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdFullBackup.RootTable.Columns[0].Width = 116;
			grdFullBackup.RootTable.Columns[1].Width = 846;
			grdFullBackup.RootTable.Columns[0].FormatString = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridSettings2()
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Width = 116;
			grdAllRecords.RootTable.Columns[1].Width = 846;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			btnCancel.Enabled = true;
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
			if ((!dtpTime1.Checked && !dtpTime2.Checked && !dtpTime3.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterTimeStamp"));
				return false;
			}
			if (Operators.CompareString(txtDefaultBackupPath.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidDesPath"));
				return false;
			}
			if ((dtpTime1.Checked && dtpTime2.Checked && dtpTime3.Checked) ? true : false)
			{
				if (DateTime.Compare(dtpTime1.Value, dtpTime2.Value) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
					return false;
				}
				if (DateTime.Compare(dtpTime2.Value, dtpTime3.Value) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
					return false;
				}
				if (DateTime.Compare(dtpTime1.Value, dtpTime3.Value) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
					return false;
				}
			}
			else if ((dtpTime1.Checked && dtpTime2.Checked) ? true : false)
			{
				if (DateTime.Compare(dtpTime1.Value, dtpTime2.Value) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
					return false;
				}
			}
			else if ((dtpTime2.Checked && dtpTime3.Checked) ? true : false)
			{
				if (DateTime.Compare(dtpTime2.Value, dtpTime3.Value) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
					return false;
				}
			}
			else if (((dtpTime1.Checked && dtpTime3.Checked) ? true : false) && DateTime.Compare(dtpTime1.Value, dtpTime3.Value) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidTimeStamp"));
				return false;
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
			if (global::Utility.Utility.GetSystemConfigurationValue("BackupTime1").ToString().Length > 0)
			{
				dtpTime1.Value = Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + global::Utility.Utility.GetSystemConfigurationValue("BackupTime1").ToString());
				dtpTime1.Checked = true;
			}
			else
			{
				dtpTime1.Checked = false;
			}
			if (global::Utility.Utility.GetSystemConfigurationValue("BackupTime2").ToString().Length > 0)
			{
				dtpTime2.Value = Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + global::Utility.Utility.GetSystemConfigurationValue("BackupTime2").ToString());
				dtpTime2.Checked = true;
			}
			else
			{
				dtpTime2.Checked = false;
			}
			if (global::Utility.Utility.GetSystemConfigurationValue("BackupTime3").ToString().Length > 0)
			{
				dtpTime3.Value = Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + global::Utility.Utility.GetSystemConfigurationValue("BackupTime3").ToString());
				dtpTime3.Checked = true;
			}
			else
			{
				dtpTime3.Checked = false;
			}
			txtMins.Value = new decimal(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("ReplicationInterval").ToString()));
			Font font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular);
			Label30.Font = font;
			cmbFullBackup.SelectedIndex = 0;
			cmbWeekFull.SelectedIndex = 0;
			cmbDayFull.SelectedIndex = 0;
			rdoDayFull.Checked = true;
			cmbTransBackup.SelectedIndex = 0;
			cmbWeekTrans.SelectedIndex = 0;
			cmbDayTrans.SelectedIndex = 0;
			rdoDayTrans.Checked = true;
			cmbIC.SelectedIndex = 0;
			cmbWeekIC.SelectedIndex = 0;
			cmbDayIC.SelectedIndex = 0;
			rdoDayIC.Checked = true;
			cmbIO.SelectedIndex = 0;
			cmbWeekIO.SelectedIndex = 0;
			cmbDayIO.SelectedIndex = 0;
			rdoDayIO.Checked = true;
			txtFullPath.Text = string.Empty;
			txtTransPath.Text = string.Empty;
			txtDBName.Text = string.Empty;
			grdAllRecords.DataSource = null;
			grdFullBackup.DataSource = null;
			cmbTransOccur.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnUpdate.Enabled = false;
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
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		try
		{
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if ((Conversions.ToDouble(value) == 1.0) | (Conversions.ToDouble(value) == 2.0))
			{
				txtMins.Enabled = false;
				txtMins.Value = 0m;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
					systemConfigurationDAL.UpdateRCMSKey("BackupTime1", Conversions.ToString(Interaction.IIf(dtpTime1.Checked, dtpTime1.Value.ToShortTimeString(), "")));
					systemConfigurationDAL.UpdateRCMSKey("BackupTime2", Conversions.ToString(Interaction.IIf(dtpTime2.Checked, dtpTime2.Value.ToShortTimeString(), "")));
					systemConfigurationDAL.UpdateRCMSKey("BackupTime3", Conversions.ToString(Interaction.IIf(dtpTime3.Checked, dtpTime3.Value.ToShortTimeString(), "")));
					systemConfigurationDAL.UpdateRCMSKey("Default_backup_location", txtDefaultBackupPath.Text);
					ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAfetrUpdateDBBAckup"));
					}
				}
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDefArea_Activated(object sender, EventArgs e)
	{
	}

	private void frmDefArea_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefArea_Load(object sender, EventArgs e)
	{
		try
		{
			conStr = SQLHelper.CON_STR;
			conStr = "Password=" + conStr.Split(';')[0].Split('=')[1] + ";Persist Security Info=True;User ID=sa;Initial Catalog=master;Data Source=" + dataSource;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			ReSetControls();
			SetConfigurationBaseSetting();
			txtDefaultBackupPath.Text = global::Utility.Utility.GetSystemConfigurationValue("Default_backup_location");
			if (Operators.CompareString(txtDefaultBackupPath.Text, string.Empty, TextCompare: false) == 0)
			{
				txtDefaultBackupPath.Enabled = true;
				btnBackuplocation.Enabled = true;
			}
			else
			{
				btnBackuplocation.Enabled = false;
				txtDefaultBackupPath.Enabled = false;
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

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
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
				GetAllRecords();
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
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

	private void btnBackuplocation_Click(object sender, EventArgs e)
	{
		if (BackupLocation.ShowDialog() == DialogResult.OK)
		{
			txtDefaultBackupPath.Text = BackupLocation.SelectedPath.ToString() + "\\";
		}
	}

	private void cmbFullBackup_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbFullBackup.SelectedIndex == 0)
			{
				lblRecursEvery.Visible = true;
				txtRecurFull.Visible = true;
				lblRecurs.Visible = true;
				lblRecurs.Text = "Day(s)";
				grpMonthlyFull.Visible = false;
				grpWeeklyFull.Visible = false;
			}
			else if (cmbFullBackup.SelectedIndex == 1)
			{
				lblRecursEvery.Visible = true;
				txtRecurFull.Visible = true;
				lblRecurs.Visible = true;
				lblRecurs.Text = "Weeks(s) on";
				grpMonthlyFull.Visible = false;
				grpWeeklyFull.Visible = true;
			}
			else if (cmbFullBackup.SelectedIndex == 2)
			{
				lblRecursEvery.Visible = false;
				txtRecurFull.Visible = false;
				lblRecurs.Visible = false;
				grpMonthlyFull.Visible = true;
				grpWeeklyFull.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbTransBackup_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbTransBackup.SelectedIndex == 0)
			{
				Label10.Visible = true;
				txtRecurTrans.Visible = true;
				Label13.Visible = true;
				Label10.Text = "Day(s)";
				grpMonthlyTrans.Visible = false;
				grpWeeklyTrans.Visible = false;
				Label32.Text = "First time starting at";
				Label11.Text = "Ending at";
			}
			else if (cmbTransBackup.SelectedIndex == 1)
			{
				Label10.Visible = true;
				txtRecurTrans.Visible = true;
				Label13.Visible = true;
				Label10.Text = "Weeks(s) on";
				grpMonthlyTrans.Visible = false;
				grpWeeklyTrans.Visible = true;
			}
			else if (cmbTransBackup.SelectedIndex == 2)
			{
				Label10.Visible = false;
				txtRecurTrans.Visible = false;
				Label13.Visible = false;
				grpMonthlyTrans.Visible = true;
				grpWeeklyTrans.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbIC_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbIC.SelectedIndex == 0)
			{
				Label18.Visible = true;
				txtRecurIC.Visible = true;
				Label21.Visible = true;
				Label18.Text = "Day(s)";
				grpmonthlyIC.Visible = false;
				grpweeklyIC.Visible = false;
			}
			else if (cmbIC.SelectedIndex == 1)
			{
				Label18.Visible = true;
				txtRecurIC.Visible = true;
				Label21.Visible = true;
				Label18.Text = "Weeks(s) on";
				grpmonthlyIC.Visible = false;
				grpweeklyIC.Visible = true;
			}
			else if (cmbIC.SelectedIndex == 2)
			{
				Label18.Visible = false;
				txtRecurIC.Visible = false;
				Label21.Visible = false;
				grpmonthlyIC.Visible = true;
				grpweeklyIC.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbIO_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbIO.SelectedIndex == 0)
			{
				Label29.Visible = true;
				txtRecurIO.Visible = true;
				Label29.Visible = true;
				Label26.Text = "Day(s)";
				grpMonthlyIO.Visible = false;
				grpWeeklyIO.Visible = false;
			}
			else if (cmbIO.SelectedIndex == 1)
			{
				Label29.Visible = true;
				txtRecurIO.Visible = true;
				Label29.Visible = true;
				Label26.Text = "Weeks(s) on";
				grpMonthlyIO.Visible = false;
				grpWeeklyIO.Visible = true;
			}
			else if (cmbIO.SelectedIndex == 2)
			{
				Label29.Visible = false;
				txtRecurIO.Visible = false;
				Label26.Visible = false;
				grpMonthlyIO.Visible = true;
				grpWeeklyIO.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoDayFull_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoDayFull.Checked)
			{
				rdoTheFull.Checked = false;
				cmbWeekFull.Enabled = false;
				cmbDayFull.Enabled = false;
				txtMonthsTheFull.Enabled = false;
				lblevery.Enabled = false;
				lblMonths.Enabled = false;
				rdoDayFull.Checked = true;
				txtDayFull.Enabled = true;
				lbleveryday.Enabled = true;
				txtMonthsDayFull.Enabled = true;
				lblEveryMonth.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoDayTrans_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoDayTrans.Checked)
			{
				rdoTheTrans.Checked = false;
				cmbWeekTrans.Enabled = false;
				cmbDayTrans.Enabled = false;
				txtMonthsTheTrans.Enabled = false;
				Label7.Enabled = false;
				Label5.Enabled = false;
				rdoDayTrans.Checked = true;
				txtDayTrans.Enabled = true;
				Label8.Enabled = true;
				txtMonthsDayTrans.Enabled = true;
				Label9.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoDayIC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoDayIC.Checked)
			{
				rdoTheIC.Checked = false;
				cmbWeekIC.Enabled = false;
				cmbDayIC.Enabled = false;
				txtMonthsTheIC.Enabled = false;
				Label14.Enabled = false;
				Label15.Enabled = false;
				rdoDayIC.Checked = true;
				txtDayIC.Enabled = true;
				Label16.Enabled = true;
				txtMonthsDayIC.Enabled = true;
				Label17.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoDayIO_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoDayIO.Checked)
			{
				rdoTheIO.Checked = false;
				cmbWeekIO.Enabled = false;
				cmbDayIO.Enabled = false;
				txtMonthsTheIO.Enabled = false;
				Label23.Enabled = false;
				Label22.Enabled = false;
				rdoDayIO.Checked = true;
				txtDayIO.Enabled = true;
				Label24.Enabled = true;
				txtMonthsDayIO.Enabled = true;
				Label25.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoTheFull_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoTheFull.Checked)
			{
				rdoTheFull.Checked = true;
				cmbWeekFull.Enabled = true;
				cmbDayFull.Enabled = true;
				txtMonthsTheFull.Enabled = true;
				lblevery.Enabled = true;
				lblMonths.Enabled = true;
				rdoDayFull.Checked = false;
				txtDayFull.Enabled = false;
				lbleveryday.Enabled = false;
				txtMonthsDayFull.Enabled = false;
				lblEveryMonth.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoTheTrans_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoTheTrans.Checked)
			{
				rdoTheTrans.Checked = true;
				cmbWeekTrans.Enabled = true;
				cmbDayTrans.Enabled = true;
				txtMonthsTheTrans.Enabled = true;
				Label7.Enabled = true;
				Label5.Enabled = true;
				rdoDayTrans.Checked = false;
				txtDayTrans.Enabled = false;
				Label8.Enabled = false;
				txtMonthsDayTrans.Enabled = false;
				Label9.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoTheIC_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoTheIC.Checked)
			{
				rdoTheIC.Checked = true;
				cmbWeekIC.Enabled = true;
				cmbDayIC.Enabled = true;
				txtMonthsTheIC.Enabled = true;
				Label15.Enabled = true;
				Label14.Enabled = true;
				rdoDayIC.Checked = false;
				txtDayIC.Enabled = false;
				Label16.Enabled = false;
				txtMonthsDayIC.Enabled = false;
				Label17.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoTheIO_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoTheIO.Checked)
			{
				rdoTheIO.Checked = true;
				cmbWeekIO.Enabled = true;
				cmbDayIO.Enabled = true;
				txtMonthsTheIO.Enabled = true;
				Label23.Enabled = true;
				Label22.Enabled = true;
				rdoDayIO.Checked = false;
				txtDayIO.Enabled = false;
				Label24.Enabled = false;
				txtMonthsDayIO.Enabled = false;
				Label25.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void setParametersForFullBackup(ref short enabled, ref int freq_type, ref int freq_interval, ref int freq_subday_type, ref int freq_subday_interval, ref int freq_relative_interval, ref int freq_recurrence_factor, ref int active_start_date, ref int active_end_date, ref int active_start_time, ref int active_end_time)
	{
		checked
		{
			try
			{
				enabled = 1;
				if (cmbFullBackup.SelectedIndex == 0)
				{
					freq_type = 4;
				}
				else if (cmbFullBackup.SelectedIndex == 1)
				{
					freq_type = 8;
				}
				else if (cmbFullBackup.SelectedIndex == 2)
				{
					freq_type = 16;
				}
				if (freq_type == 4)
				{
					freq_interval = (int)Math.Round(Conversion.Val(txtRecurFull.Value));
				}
				if (freq_type == 8)
				{
					if (chkSunday.Checked)
					{
						freq_interval++;
					}
					if (chkMonday.Checked)
					{
						freq_interval += 2;
					}
					if (chkTuesday.Checked)
					{
						freq_interval += 4;
					}
					if (chkWednesday.Checked)
					{
						freq_interval += 8;
					}
					if (chkThursday.Checked)
					{
						freq_interval += 16;
					}
					if (chkFriday.Checked)
					{
						freq_interval += 32;
					}
					if (chkSaturday.Checked)
					{
						freq_interval += 64;
					}
				}
				if (freq_type == 16)
				{
					if (rdoDayFull.Checked)
					{
						freq_interval = (int)Math.Round(Conversion.Val(txtDayFull.Value));
					}
					else
					{
						freq_type = 32;
					}
				}
				if (freq_type == 32)
				{
					if (cmbDayFull.SelectedIndex == 0)
					{
						freq_interval = 2;
					}
					else if (cmbDayFull.SelectedIndex == 1)
					{
						freq_interval = 3;
					}
					else if (cmbDayFull.SelectedIndex == 2)
					{
						freq_interval = 4;
					}
					else if (cmbDayFull.SelectedIndex == 3)
					{
						freq_interval = 5;
					}
					else if (cmbDayFull.SelectedIndex == 4)
					{
						freq_interval = 6;
					}
					else if (cmbDayFull.SelectedIndex == 5)
					{
						freq_interval = 7;
					}
					else if (cmbDayFull.SelectedIndex == 6)
					{
						freq_interval = 1;
					}
					else if (cmbDayFull.SelectedIndex == 7)
					{
						freq_interval = 8;
					}
					else if (cmbDayFull.SelectedIndex == 8)
					{
						freq_interval = 9;
					}
					else if (cmbDayFull.SelectedIndex == 9)
					{
						freq_interval = 10;
					}
				}
				freq_subday_type = 0;
				freq_subday_interval = 0;
				if (freq_type == 4)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 8)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 16)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 32)
				{
					if (cmbWeekFull.SelectedIndex == 0)
					{
						freq_relative_interval = 1;
					}
					else if (cmbWeekFull.SelectedIndex == 1)
					{
						freq_relative_interval = 2;
					}
					else if (cmbWeekFull.SelectedIndex == 2)
					{
						freq_relative_interval = 4;
					}
					else if (cmbWeekFull.SelectedIndex == 3)
					{
						freq_relative_interval = 8;
					}
					else if (cmbWeekFull.SelectedIndex == 4)
					{
						freq_relative_interval = 16;
					}
				}
				if (freq_type == 4)
				{
					freq_recurrence_factor = 1;
				}
				else if (freq_type == 8)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtRecurFull.Value));
				}
				else if (freq_type == 16)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsDayFull.Value));
				}
				else if (freq_type == 32)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsTheFull.Value));
				}
				DateTime date = DateTime.Now.Date;
				string text = date.Year.ToString();
				string text2 = date.Month.ToString().PadLeft(2, '0');
				string text3 = date.Day.ToString().PadLeft(2, '0');
				string inputStr = text + text2 + text3;
				active_start_date = (int)Math.Round(Conversion.Val(inputStr));
				active_end_date = 99991231;
				string text4 = dtpFullBackup.Value.TimeOfDay.ToString();
				string[] array = text4.Split('.');
				string[] array2 = array[0].Split(':');
				string text5 = array2[0].PadLeft(2, '0');
				string text6 = array2[1].PadLeft(2, '0');
				string text7 = array2[2].PadLeft(2, '0');
				text4 = text5 + text6 + text7;
				active_start_time = (int)Math.Round(Conversion.Val(text4));
				active_end_time = 235959;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void setParametersForTransBackup(ref short enabled, ref int freq_type, ref int freq_interval, ref int freq_subday_type, ref int freq_subday_interval, ref int freq_relative_interval, ref int freq_recurrence_factor, ref int active_start_date, ref int active_end_date, ref int active_start_time, ref int active_end_time)
	{
		checked
		{
			try
			{
				enabled = 1;
				if (cmbTransBackup.SelectedIndex == 0)
				{
					freq_type = 4;
				}
				else if (cmbTransBackup.SelectedIndex == 1)
				{
					freq_type = 8;
				}
				else if (cmbTransBackup.SelectedIndex == 2)
				{
					freq_type = 16;
				}
				if (freq_type == 4)
				{
					freq_interval = (int)Math.Round(Conversion.Val(txtRecurTrans.Value));
				}
				if (freq_type == 8)
				{
					if (chkSun.Checked)
					{
						freq_interval++;
					}
					if (chkMon.Checked)
					{
						freq_interval += 2;
					}
					if (chkTue.Checked)
					{
						freq_interval += 4;
					}
					if (chkWed.Checked)
					{
						freq_interval += 8;
					}
					if (chkThu.Checked)
					{
						freq_interval += 16;
					}
					if (chkFri.Checked)
					{
						freq_interval += 32;
					}
					if (chkSat.Checked)
					{
						freq_interval += 64;
					}
				}
				if (freq_type == 16)
				{
					if (rdoDayTrans.Checked)
					{
						freq_interval = (int)Math.Round(Conversion.Val(txtDayTrans.Value));
					}
					else
					{
						freq_type = 32;
					}
				}
				if (freq_type == 32)
				{
					if (cmbDayTrans.SelectedIndex == 0)
					{
						freq_interval = 2;
					}
					else if (cmbDayTrans.SelectedIndex == 1)
					{
						freq_interval = 3;
					}
					else if (cmbDayTrans.SelectedIndex == 2)
					{
						freq_interval = 4;
					}
					else if (cmbDayTrans.SelectedIndex == 3)
					{
						freq_interval = 5;
					}
					else if (cmbDayTrans.SelectedIndex == 4)
					{
						freq_interval = 6;
					}
					else if (cmbDayTrans.SelectedIndex == 5)
					{
						freq_interval = 7;
					}
					else if (cmbDayTrans.SelectedIndex == 6)
					{
						freq_interval = 1;
					}
					else if (cmbDayTrans.SelectedIndex == 7)
					{
						freq_interval = 8;
					}
					else if (cmbDayTrans.SelectedIndex == 8)
					{
						freq_interval = 9;
					}
					else if (cmbDayTrans.SelectedIndex == 9)
					{
						freq_interval = 10;
					}
				}
				if (cmbTransOccur.SelectedIndex == 0)
				{
					freq_subday_type = 8;
				}
				else if (cmbTransOccur.SelectedIndex == 1)
				{
					freq_subday_type = 4;
				}
				else if (cmbTransOccur.SelectedIndex == 2)
				{
					freq_subday_type = 2;
				}
				freq_subday_interval = (int)Math.Round(Conversion.Val(txtTransOccur.Value));
				if (freq_type == 4)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 8)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 16)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 32)
				{
					if (cmbWeekTrans.SelectedIndex == 0)
					{
						freq_relative_interval = 1;
					}
					else if (cmbWeekTrans.SelectedIndex == 1)
					{
						freq_relative_interval = 2;
					}
					else if (cmbWeekTrans.SelectedIndex == 2)
					{
						freq_relative_interval = 4;
					}
					else if (cmbWeekTrans.SelectedIndex == 3)
					{
						freq_relative_interval = 8;
					}
					else if (cmbWeekTrans.SelectedIndex == 4)
					{
						freq_relative_interval = 16;
					}
				}
				if (freq_type == 4)
				{
					freq_recurrence_factor = 1;
				}
				else if (freq_type == 8)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtRecurTrans.Value));
				}
				else if (freq_type == 16)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsDayTrans.Value));
				}
				else if (freq_type == 32)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsTheTrans.Value));
				}
				DateTime date = DateTime.Now.Date;
				string text = date.Year.ToString();
				string text2 = date.Month.ToString().PadLeft(2, '0');
				string text3 = date.Day.ToString().PadLeft(2, '0');
				string inputStr = text + text2 + text3;
				active_start_date = (int)Math.Round(Conversion.Val(inputStr));
				active_end_date = 99991231;
				string text4 = dtpTransBackupStart.Value.TimeOfDay.ToString();
				string[] array = text4.Split('.');
				string[] array2 = array[0].Split(':');
				string text5 = array2[0].PadLeft(2, '0');
				string text6 = array2[1].PadLeft(2, '0');
				string text7 = array2[2].PadLeft(2, '0');
				text4 = text5 + text6 + text7;
				active_start_time = (int)Math.Round(Conversion.Val(text4));
				string text8 = dtpTransBackupEnd.Value.TimeOfDay.ToString();
				string[] array3 = text8.Split('.');
				string[] array4 = array3[0].Split(':');
				string text9 = array4[0].PadLeft(2, '0');
				string text10 = array4[1].PadLeft(2, '0');
				string text11 = array4[2].PadLeft(2, '0');
				text8 = text9 + text10 + text11;
				active_end_time = (int)Math.Round(Conversion.Val(text8));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void setParametersForIC(ref short enabled, ref int freq_type, ref int freq_interval, ref int freq_subday_type, ref int freq_subday_interval, ref int freq_relative_interval, ref int freq_recurrence_factor, ref int active_start_date, ref int active_end_date, ref int active_start_time, ref int active_end_time)
	{
		checked
		{
			try
			{
				enabled = 1;
				if (cmbIC.SelectedIndex == 0)
				{
					freq_type = 4;
				}
				else if (cmbIC.SelectedIndex == 1)
				{
					freq_type = 8;
				}
				else if (cmbIC.SelectedIndex == 2)
				{
					freq_type = 16;
				}
				if (freq_type == 4)
				{
					freq_interval = (int)Math.Round(Conversion.Val(txtRecurIC.Value));
				}
				if (freq_type == 8)
				{
					if (chkSunIC.Checked)
					{
						freq_interval++;
					}
					if (chkMonIC.Checked)
					{
						freq_interval += 2;
					}
					if (chkTueIC.Checked)
					{
						freq_interval += 4;
					}
					if (chkWedIC.Checked)
					{
						freq_interval += 8;
					}
					if (chkThuIC.Checked)
					{
						freq_interval += 16;
					}
					if (chkFriIC.Checked)
					{
						freq_interval += 32;
					}
					if (chkSatIC.Checked)
					{
						freq_interval += 64;
					}
				}
				if (freq_type == 16)
				{
					if (rdoDayIC.Checked)
					{
						freq_interval = (int)Math.Round(Conversion.Val(txtDayIC.Value));
					}
					else
					{
						freq_type = 32;
					}
				}
				if (freq_type == 32)
				{
					if (cmbDayIC.SelectedIndex == 0)
					{
						freq_interval = 2;
					}
					else if (cmbDayIC.SelectedIndex == 1)
					{
						freq_interval = 3;
					}
					else if (cmbDayIC.SelectedIndex == 2)
					{
						freq_interval = 4;
					}
					else if (cmbDayIC.SelectedIndex == 3)
					{
						freq_interval = 5;
					}
					else if (cmbDayIC.SelectedIndex == 4)
					{
						freq_interval = 6;
					}
					else if (cmbDayIC.SelectedIndex == 5)
					{
						freq_interval = 7;
					}
					else if (cmbDayIC.SelectedIndex == 6)
					{
						freq_interval = 1;
					}
					else if (cmbDayIC.SelectedIndex == 7)
					{
						freq_interval = 8;
					}
					else if (cmbDayIC.SelectedIndex == 8)
					{
						freq_interval = 9;
					}
					else if (cmbDayIC.SelectedIndex == 9)
					{
						freq_interval = 10;
					}
				}
				freq_subday_type = 0;
				freq_subday_interval = 0;
				if (freq_type == 4)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 8)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 16)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 32)
				{
					if (cmbWeekIC.SelectedIndex == 0)
					{
						freq_relative_interval = 1;
					}
					else if (cmbWeekIC.SelectedIndex == 1)
					{
						freq_relative_interval = 2;
					}
					else if (cmbWeekIC.SelectedIndex == 2)
					{
						freq_relative_interval = 4;
					}
					else if (cmbWeekIC.SelectedIndex == 3)
					{
						freq_relative_interval = 8;
					}
					else if (cmbWeekIC.SelectedIndex == 4)
					{
						freq_relative_interval = 16;
					}
				}
				if (freq_type == 4)
				{
					freq_recurrence_factor = 1;
				}
				else if (freq_type == 8)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtRecurIC.Value));
				}
				else if (freq_type == 16)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsDayIC.Value));
				}
				else if (freq_type == 32)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsTheIC.Value));
				}
				DateTime date = DateTime.Now.Date;
				string text = date.Year.ToString();
				string text2 = date.Month.ToString().PadLeft(2, '0');
				string text3 = date.Day.ToString().PadLeft(2, '0');
				string inputStr = text + text2 + text3;
				active_start_date = (int)Math.Round(Conversion.Val(inputStr));
				active_end_date = 99991231;
				string text4 = dtpIC.Value.TimeOfDay.ToString();
				string[] array = text4.Split('.');
				string[] array2 = array[0].Split(':');
				string text5 = array2[0].PadLeft(2, '0');
				string text6 = array2[1].PadLeft(2, '0');
				string text7 = array2[2].PadLeft(2, '0');
				text4 = text5 + text6 + text7;
				active_start_time = (int)Math.Round(Conversion.Val(text4));
				active_end_time = 235959;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void setParametersForIO(ref short enabled, ref int freq_type, ref int freq_interval, ref int freq_subday_type, ref int freq_subday_interval, ref int freq_relative_interval, ref int freq_recurrence_factor, ref int active_start_date, ref int active_end_date, ref int active_start_time, ref int active_end_time)
	{
		checked
		{
			try
			{
				enabled = 1;
				if (cmbIO.SelectedIndex == 0)
				{
					freq_type = 4;
				}
				else if (cmbIO.SelectedIndex == 1)
				{
					freq_type = 8;
				}
				else if (cmbIO.SelectedIndex == 2)
				{
					freq_type = 16;
				}
				if (freq_type == 4)
				{
					freq_interval = (int)Math.Round(Conversion.Val(txtRecurIO.Value));
				}
				if (freq_type == 8)
				{
					if (chkSunIO.Checked)
					{
						freq_interval++;
					}
					if (chkMonIO.Checked)
					{
						freq_interval += 2;
					}
					if (chkTueIO.Checked)
					{
						freq_interval += 4;
					}
					if (chkWedIO.Checked)
					{
						freq_interval += 8;
					}
					if (chkThuIO.Checked)
					{
						freq_interval += 16;
					}
					if (chkFriIO.Checked)
					{
						freq_interval += 32;
					}
					if (chkSatIO.Checked)
					{
						freq_interval += 64;
					}
				}
				if (freq_type == 16)
				{
					if (rdoDayIO.Checked)
					{
						freq_interval = (int)Math.Round(Conversion.Val(txtDayIO.Value));
					}
					else
					{
						freq_type = 32;
					}
				}
				if (freq_type == 32)
				{
					if (cmbDayIO.SelectedIndex == 0)
					{
						freq_interval = 2;
					}
					else if (cmbDayIO.SelectedIndex == 1)
					{
						freq_interval = 3;
					}
					else if (cmbDayIO.SelectedIndex == 2)
					{
						freq_interval = 4;
					}
					else if (cmbDayIO.SelectedIndex == 3)
					{
						freq_interval = 5;
					}
					else if (cmbDayIO.SelectedIndex == 4)
					{
						freq_interval = 6;
					}
					else if (cmbDayIO.SelectedIndex == 5)
					{
						freq_interval = 7;
					}
					else if (cmbDayIO.SelectedIndex == 6)
					{
						freq_interval = 1;
					}
					else if (cmbDayIO.SelectedIndex == 7)
					{
						freq_interval = 8;
					}
					else if (cmbDayIO.SelectedIndex == 8)
					{
						freq_interval = 9;
					}
					else if (cmbDayIO.SelectedIndex == 9)
					{
						freq_interval = 10;
					}
				}
				freq_subday_type = 0;
				freq_subday_interval = 0;
				if (freq_type == 4)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 8)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 16)
				{
					freq_relative_interval = 0;
				}
				else if (freq_type == 32)
				{
					if (cmbWeekIO.SelectedIndex == 0)
					{
						freq_relative_interval = 1;
					}
					else if (cmbWeekIO.SelectedIndex == 1)
					{
						freq_relative_interval = 2;
					}
					else if (cmbWeekIO.SelectedIndex == 2)
					{
						freq_relative_interval = 4;
					}
					else if (cmbWeekIO.SelectedIndex == 3)
					{
						freq_relative_interval = 8;
					}
					else if (cmbWeekIO.SelectedIndex == 4)
					{
						freq_relative_interval = 16;
					}
				}
				if (freq_type == 4)
				{
					freq_recurrence_factor = 1;
				}
				else if (freq_type == 8)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtRecurIO.Value));
				}
				else if (freq_type == 16)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsDayIO.Value));
				}
				else if (freq_type == 32)
				{
					freq_recurrence_factor = (int)Math.Round(Conversion.Val(txtMonthsTheIO.Value));
				}
				DateTime date = DateTime.Now.Date;
				string text = date.Year.ToString();
				string text2 = date.Month.ToString().PadLeft(2, '0');
				string text3 = date.Day.ToString().PadLeft(2, '0');
				string inputStr = text + text2 + text3;
				active_start_date = (int)Math.Round(Conversion.Val(inputStr));
				active_end_date = 99991231;
				string text4 = dtpIO.Value.TimeOfDay.ToString();
				string[] array = text4.Split('.');
				string[] array2 = array[0].Split(':');
				string text5 = array2[0].PadLeft(2, '0');
				string text6 = array2[1].PadLeft(2, '0');
				string text7 = array2[2].PadLeft(2, '0');
				text4 = text5 + text6 + text7;
				active_start_time = (int)Math.Round(Conversion.Val(text4));
				active_end_time = 235959;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void CreateJobStepFullDBBackup()
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(conStr);
			try
			{
				sqlConnection.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			string text = " DECLARE @Version numeric(18,10)   DECLARE @TokenServer nvarchar(max)   DECLARE @TokenJobID nvarchar(max)  DECLARE @TokenStepID nvarchar(max)  DECLARE @TokenDate nvarchar(max)   DECLARE @TokenTime nvarchar(max)   DECLARE @TokenLogDirectory nvarchar(max)  DECLARE @JobCommand nvarchar(max)   DECLARE @BackupDirectory nvarchar(max) DECLARE @CleanupTime int  DECLARE @LogToTable nvarchar(max)  SET @LogToTable = 'Y' SET @CleanupTime =\t0  SET @BackupDirectory = Null   SET @Version = CAST(LEFT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)),CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - 1) + '.' + REPLACE(RIGHT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)), LEN(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)))),'.','') AS numeric(18,10))   IF @Version >= 9.002047   BEGIN   SET @TokenServer = '$' + '(ESCAPE_SQUOTE(SRVR))'  SET @TokenJobID = '$' + '(ESCAPE_SQUOTE(JOBID))'  SET @TokenStepID = '$' + '(ESCAPE_SQUOTE(STEPID))'  SET @TokenDate = '$' + '(ESCAPE_SQUOTE(STRTDT))'  SET @TokenTime = '$' + '(ESCAPE_SQUOTE(STRTTM))'  End    Else   BEGIN   SET @TokenServer = '$' + '(SRVR)'  SET @TokenJobID = '$' + '(JOBID)'  SET @TokenStepID = '$' + '(STEPID)'  SET @TokenDate = '$' + '(STRTDT)'  SET @TokenTime = '$' + '(STRTTM)'   End    IF @Version >= 12   BEGIN   SET @TokenLogDirectory = '$' + '(ESCAPE_SQUOTE(SQLLOGDIR))'  End    DECLARE @ReturnCode int    SET @JobCommand = 'sqlcmd -E -S ' + @TokenServer + ' -d master -Q \"EXECUTE [dbo].[DatabaseBackup] @Databases = ''" + db + "'', @Directory = ' + ISNULL('N''' + REPLACE(@BackupDirectory,'''','''''') + '''','NULL') + ', @BackupType = ''FULL'', @Verify = ''Y'', @CleanupTime = ' + ISNULL(CAST(@CleanupTime AS nvarchar),'NULL') + ', @CheckSum = ''Y''' + CASE WHEN @LogToTable = 'Y' THEN ', @LogToTable = ''Y''' ELSE '' END + '\" -b'    EXEC @ReturnCode = msdb.dbo.sp_add_jobstep   @job_name=N'DatabaseBackup - USER_DATABASES - FULL',   @step_name=N'DatabaseBackup - USER_DATABASES - FULL',    @subsystem=N'CmdExec',   @command= @JobCommand ";
			SQLHelper.ExecuteScaler(sqlConnection.ConnectionString, CommandType.Text, text.ToString(), null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void CreateJobStepTranDBBackup()
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(conStr);
			try
			{
				sqlConnection.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			string text = " DECLARE @Version numeric(18,10)   DECLARE @TokenServer nvarchar(max)   DECLARE @TokenJobID nvarchar(max)  DECLARE @TokenStepID nvarchar(max)  DECLARE @TokenDate nvarchar(max)   DECLARE @TokenTime nvarchar(max)   DECLARE @TokenLogDirectory nvarchar(max)  DECLARE @JobCommand nvarchar(max)   DECLARE @BackupDirectory nvarchar(max) DECLARE @CleanupTime int  DECLARE @LogToTable nvarchar(max)  SET @LogToTable = 'Y' SET @CleanupTime =\t0  SET @BackupDirectory = Null   SET @Version = CAST(LEFT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)),CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - 1) + '.' + REPLACE(RIGHT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)), LEN(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)))),'.','') AS numeric(18,10))   IF @Version >= 9.002047   BEGIN   SET @TokenServer = '$' + '(ESCAPE_SQUOTE(SRVR))'  SET @TokenJobID = '$' + '(ESCAPE_SQUOTE(JOBID))'  SET @TokenStepID = '$' + '(ESCAPE_SQUOTE(STEPID))'  SET @TokenDate = '$' + '(ESCAPE_SQUOTE(STRTDT))'  SET @TokenTime = '$' + '(ESCAPE_SQUOTE(STRTTM))'  End    Else   BEGIN   SET @TokenServer = '$' + '(SRVR)'  SET @TokenJobID = '$' + '(JOBID)'  SET @TokenStepID = '$' + '(STEPID)'  SET @TokenDate = '$' + '(STRTDT)'  SET @TokenTime = '$' + '(STRTTM)'   End    IF @Version >= 12   BEGIN   SET @TokenLogDirectory = '$' + '(ESCAPE_SQUOTE(SQLLOGDIR))'  End    DECLARE @ReturnCode int    SET @JobCommand = 'sqlcmd -E -S ' + @TokenServer + ' -d master -Q \"EXECUTE [dbo].[DatabaseBackup] @Databases = ''" + db + "'',@Directory = ' + ISNULL('N''' + REPLACE(@BackupDirectory,'''','''''') + '''','NULL') + ', @BackupType = ''LOG'', @Verify = ''Y'', @CleanupTime = NULL, @CheckSum = ''Y'', @LogToTable = ''Y''\" -b'   EXEC @ReturnCode = msdb.dbo.sp_add_jobstep   @job_name=N'DatabaseBackup - USER_DATABASES - LOG',   @step_name=N'DatabaseBackup - USER_DATABASES - LOG',    @subsystem=N'CmdExec',   @command= @JobCommand ";
			SQLHelper.ExecuteScaler(sqlConnection.ConnectionString, CommandType.Text, text.ToString(), null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void CreateJobStepIC()
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(conStr);
			try
			{
				sqlConnection.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			string text = " DECLARE @Version numeric(18,10)   DECLARE @TokenServer nvarchar(max)   DECLARE @TokenJobID nvarchar(max)  DECLARE @TokenStepID nvarchar(max)  DECLARE @TokenDate nvarchar(max)   DECLARE @TokenTime nvarchar(max)   DECLARE @TokenLogDirectory nvarchar(max)  DECLARE @JobCommand nvarchar(max)   DECLARE @BackupDirectory nvarchar(max) DECLARE @CleanupTime int  DECLARE @LogToTable nvarchar(max)  SET @LogToTable = 'Y' SET @CleanupTime =\t0  SET @BackupDirectory = Null   SET @Version = CAST(LEFT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)),CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - 1) + '.' + REPLACE(RIGHT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)), LEN(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)))),'.','') AS numeric(18,10))   IF @Version >= 9.002047   BEGIN   SET @TokenServer = '$' + '(ESCAPE_SQUOTE(SRVR))'  SET @TokenJobID = '$' + '(ESCAPE_SQUOTE(JOBID))'  SET @TokenStepID = '$' + '(ESCAPE_SQUOTE(STEPID))'  SET @TokenDate = '$' + '(ESCAPE_SQUOTE(STRTDT))'  SET @TokenTime = '$' + '(ESCAPE_SQUOTE(STRTTM))'  End    Else   BEGIN   SET @TokenServer = '$' + '(SRVR)'  SET @TokenJobID = '$' + '(JOBID)'  SET @TokenStepID = '$' + '(STEPID)'  SET @TokenDate = '$' + '(STRTDT)'  SET @TokenTime = '$' + '(STRTTM)'   End    IF @Version >= 12   BEGIN   SET @TokenLogDirectory = '$' + '(ESCAPE_SQUOTE(SQLLOGDIR))'  End    DECLARE @ReturnCode int    SET @JobCommand = 'sqlcmd -E -S ' + @TokenServer + ' -d master -Q \"EXECUTE [dbo].[DatabaseIntegrityCheck] @Databases = ''" + db + "''' + CASE WHEN @LogToTable = 'Y' THEN ', @LogToTable = ''Y''' ELSE '' END + '\" -b'  EXEC @ReturnCode = msdb.dbo.sp_add_jobstep   @job_name=N'DatabaseIntegrityCheck - USER_DATABASES',   @step_name=N'DatabaseIntegrityCheck - USER_DATABASES',    @subsystem=N'CmdExec',   @command= @JobCommand ";
			SQLHelper.ExecuteScaler(sqlConnection.ConnectionString, CommandType.Text, text.ToString(), null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void CreateJobStepIO()
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(conStr);
			try
			{
				sqlConnection.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			string text = " DECLARE @Version numeric(18,10)   DECLARE @TokenServer nvarchar(max)   DECLARE @TokenJobID nvarchar(max)  DECLARE @TokenStepID nvarchar(max)  DECLARE @TokenDate nvarchar(max)   DECLARE @TokenTime nvarchar(max)   DECLARE @TokenLogDirectory nvarchar(max)  DECLARE @JobCommand nvarchar(max)   DECLARE @BackupDirectory nvarchar(max) DECLARE @CleanupTime int  DECLARE @LogToTable nvarchar(max)  SET @LogToTable = 'Y' SET @CleanupTime =\t0  SET @BackupDirectory = Null   SET @Version = CAST(LEFT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)),CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - 1) + '.' + REPLACE(RIGHT(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)), LEN(CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max))) - CHARINDEX('.',CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(max)))),'.','') AS numeric(18,10))   IF @Version >= 9.002047   BEGIN   SET @TokenServer = '$' + '(ESCAPE_SQUOTE(SRVR))'  SET @TokenJobID = '$' + '(ESCAPE_SQUOTE(JOBID))'  SET @TokenStepID = '$' + '(ESCAPE_SQUOTE(STEPID))'  SET @TokenDate = '$' + '(ESCAPE_SQUOTE(STRTDT))'  SET @TokenTime = '$' + '(ESCAPE_SQUOTE(STRTTM))'  End    Else   BEGIN   SET @TokenServer = '$' + '(SRVR)'  SET @TokenJobID = '$' + '(JOBID)'  SET @TokenStepID = '$' + '(STEPID)'  SET @TokenDate = '$' + '(STRTDT)'  SET @TokenTime = '$' + '(STRTTM)'   End    IF @Version >= 12   BEGIN   SET @TokenLogDirectory = '$' + '(ESCAPE_SQUOTE(SQLLOGDIR))'  End    DECLARE @ReturnCode int    SET @JobCommand = 'sqlcmd -E -S ' + @TokenServer + ' -d master -Q \"EXECUTE [dbo].[IndexOptimize] @Databases = ''" + db + "''' + CASE WHEN @LogToTable = 'Y' THEN ', @LogToTable = ''Y''' ELSE '' END + '\" -b'    EXEC @ReturnCode = msdb.dbo.sp_add_jobstep   @job_name=N'IndexOptimize - USER_DATABASES',   @step_name=N'IndexOptimize - USER_DATABASES',    @subsystem=N'CmdExec',   @command= @JobCommand ";
			SQLHelper.ExecuteScaler(sqlConnection.ConnectionString, CommandType.Text, text.ToString(), null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void btnFullDBBackup_Click(object sender, EventArgs e)
	{
		try
		{
			short enabled = 0;
			int freq_type = 0;
			int freq_interval = 0;
			int freq_subday_type = 0;
			int freq_subday_interval = 0;
			int freq_relative_interval = 0;
			int freq_recurrence_factor = 0;
			int active_start_date = 0;
			int active_end_date = 0;
			int active_start_time = 0;
			int active_end_time = 0;
			setParametersForFullBackup(ref enabled, ref freq_type, ref freq_interval, ref freq_subday_type, ref freq_subday_interval, ref freq_relative_interval, ref freq_recurrence_factor, ref active_start_date, ref active_end_date, ref active_start_time, ref active_end_time);
			CreateJobStepFullDBBackup();
			try
			{
				string empty = string.Empty;
				empty = " use master DECLARE @schedule_id int  EXEC msdb.dbo.sp_add_jobschedule @job_name='DatabaseBackup - USER_DATABASES - FULL', @name='DatabaseBackup - USER_DATABASES - FULL',  @enabled = '" + Conversions.ToString((int)enabled) + "' ,  @freq_type = '" + Conversions.ToString(freq_type) + "' ,  @freq_interval = '" + Conversions.ToString(freq_interval) + "' ,  @freq_subday_type = '" + Conversions.ToString(freq_subday_type) + "' ,  @freq_subday_interval = '" + Conversions.ToString(freq_subday_interval) + "' ,  @freq_relative_interval = '" + Conversions.ToString(freq_relative_interval) + "' ,  @freq_recurrence_factor = '" + Conversions.ToString(freq_recurrence_factor) + "' ,  @active_start_date = '" + Conversions.ToString(active_start_date) + "' ,  @active_end_date = '" + Conversions.ToString(active_end_date) + "' ,  @active_start_time = '" + Conversions.ToString(active_start_time) + "' ,  @active_end_time = '" + Conversions.ToString(active_end_time) + "' , @schedule_id = @schedule_id OUTPUT  select isnull(@schedule_id, 0) ";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty.ToString(), null));
				if (num > 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgFullBackupSuccessfull"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTransBackup_Click(object sender, EventArgs e)
	{
		try
		{
			short enabled = 0;
			int freq_type = 0;
			int freq_interval = 0;
			int freq_subday_type = 0;
			int freq_subday_interval = 0;
			int freq_relative_interval = 0;
			int freq_recurrence_factor = 0;
			int active_start_date = 0;
			int active_end_date = 0;
			int active_start_time = 0;
			int active_end_time = 0;
			setParametersForTransBackup(ref enabled, ref freq_type, ref freq_interval, ref freq_subday_type, ref freq_subday_interval, ref freq_relative_interval, ref freq_recurrence_factor, ref active_start_date, ref active_end_date, ref active_start_time, ref active_end_time);
			CreateJobStepTranDBBackup();
			try
			{
				string empty = string.Empty;
				empty = " use master DECLARE @schedule_id int  EXEC msdb.dbo.sp_add_jobschedule @job_name='DatabaseBackup - USER_DATABASES - LOG', @name='DatabaseBackup - USER_DATABASES - LOG',  @enabled = '" + Conversions.ToString((int)enabled) + "' ,  @freq_type = '" + Conversions.ToString(freq_type) + "' ,  @freq_interval = '" + Conversions.ToString(freq_interval) + "' ,  @freq_subday_type = '" + Conversions.ToString(freq_subday_type) + "' ,  @freq_subday_interval = '" + Conversions.ToString(freq_subday_interval) + "' ,  @freq_relative_interval = '" + Conversions.ToString(freq_relative_interval) + "' ,  @freq_recurrence_factor = '" + Conversions.ToString(freq_recurrence_factor) + "' ,  @active_start_date = '" + Conversions.ToString(active_start_date) + "' ,  @active_end_date = '" + Conversions.ToString(active_end_date) + "' ,  @active_start_time = '" + Conversions.ToString(active_start_time) + "' ,  @active_end_time = '" + Conversions.ToString(active_end_time) + "' , @schedule_id = @schedule_id OUTPUT  select isnull(@schedule_id, 0) ";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty.ToString(), null));
				if (num > 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgTransBackupSuccessfull"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnIntegrityCheck_Click(object sender, EventArgs e)
	{
		try
		{
			short enabled = 0;
			int freq_type = 0;
			int freq_interval = 0;
			int freq_subday_type = 0;
			int freq_subday_interval = 0;
			int freq_relative_interval = 0;
			int freq_recurrence_factor = 0;
			int active_start_date = 0;
			int active_end_date = 0;
			int active_start_time = 0;
			int active_end_time = 0;
			setParametersForIC(ref enabled, ref freq_type, ref freq_interval, ref freq_subday_type, ref freq_subday_interval, ref freq_relative_interval, ref freq_recurrence_factor, ref active_start_date, ref active_end_date, ref active_start_time, ref active_end_time);
			CreateJobStepIC();
			try
			{
				string empty = string.Empty;
				empty = " use master DECLARE @schedule_id int  EXEC msdb.dbo.sp_add_jobschedule @job_name='DatabaseIntegrityCheck - USER_DATABASES', @name='DatabaseIntegrityCheck - USER_DATABASES',  @enabled = '" + Conversions.ToString((int)enabled) + "' ,  @freq_type = '" + Conversions.ToString(freq_type) + "' ,  @freq_interval = '" + Conversions.ToString(freq_interval) + "' ,  @freq_subday_type = '" + Conversions.ToString(freq_subday_type) + "' ,  @freq_subday_interval = '" + Conversions.ToString(freq_subday_interval) + "' ,  @freq_relative_interval = '" + Conversions.ToString(freq_relative_interval) + "' ,  @freq_recurrence_factor = '" + Conversions.ToString(freq_recurrence_factor) + "' ,  @active_start_date = '" + Conversions.ToString(active_start_date) + "' ,  @active_end_date = '" + Conversions.ToString(active_end_date) + "' ,  @active_start_time = '" + Conversions.ToString(active_start_time) + "' ,  @active_end_time = '" + Conversions.ToString(active_end_time) + "' , @schedule_id = @schedule_id OUTPUT  select isnull(@schedule_id, 0) ";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty.ToString(), null));
				if (num > 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgICSuccessfull"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnIndexOptimization_Click(object sender, EventArgs e)
	{
		try
		{
			short enabled = 0;
			int freq_type = 0;
			int freq_interval = 0;
			int freq_subday_type = 0;
			int freq_subday_interval = 0;
			int freq_relative_interval = 0;
			int freq_recurrence_factor = 0;
			int active_start_date = 0;
			int active_end_date = 0;
			int active_start_time = 0;
			int active_end_time = 0;
			setParametersForIO(ref enabled, ref freq_type, ref freq_interval, ref freq_subday_type, ref freq_subday_interval, ref freq_relative_interval, ref freq_recurrence_factor, ref active_start_date, ref active_end_date, ref active_start_time, ref active_end_time);
			CreateJobStepIO();
			try
			{
				string empty = string.Empty;
				empty = " use master DECLARE @schedule_id int  EXEC msdb.dbo.sp_add_jobschedule @job_name='IndexOptimize - USER_DATABASES', @name='IndexOptimize - USER_DATABASES',  @enabled = '" + Conversions.ToString((int)enabled) + "' ,  @freq_type = '" + Conversions.ToString(freq_type) + "' ,  @freq_interval = '" + Conversions.ToString(freq_interval) + "' ,  @freq_subday_type = '" + Conversions.ToString(freq_subday_type) + "' ,  @freq_subday_interval = '" + Conversions.ToString(freq_subday_interval) + "' ,  @freq_relative_interval = '" + Conversions.ToString(freq_relative_interval) + "' ,  @freq_recurrence_factor = '" + Conversions.ToString(freq_recurrence_factor) + "' ,  @active_start_date = '" + Conversions.ToString(active_start_date) + "' ,  @active_end_date = '" + Conversions.ToString(active_end_date) + "' ,  @active_start_time = '" + Conversions.ToString(active_start_time) + "' ,  @active_end_time = '" + Conversions.ToString(active_end_time) + "' , @schedule_id = @schedule_id OUTPUT  select isnull(@schedule_id, 0) ";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty.ToString(), null));
				if (num > 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgIOSuccessfull"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabPgSummary_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabPgSummary.SelectedIndex == 1)
			{
				btnUpdate.Enabled = false;
			}
			else if (TabPgSummary.SelectedIndex == 0)
			{
				btnUpdate.Enabled = true;
			}
			else if (TabPgSummary.SelectedIndex == 2)
			{
				btnUpdate.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateScripts_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = " use master  DECLARE @agent NVARCHAR(512)  SELECT @agent = COALESCE(N'SQLAgent$' + CONVERT(SYSNAME, SERVERPROPERTY('InstanceName')), N'SQLServerAgent')  EXEC master.dbo.xp_servicecontrol 'QueryState', @agent ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (Conversions.ToBoolean(Operators.AndObject(dataRow[0] != null, Operators.CompareObjectEqual(dataRow[0], "Running.", TextCompare: false))))
			{
				SqlConnection sqlConnection = new SqlConnection(conStr);
				try
				{
					sqlConnection.Open();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					MessageBox.Show(ex2.Message);
					ProjectData.ClearProjectError();
				}
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					string commandText = " use master  IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DatabaseBackup]') )  DROP PROCEDURE DatabaseBackup ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
					string commandText2 = " use master  IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DatabaseIntegrityCheck]') )  DROP PROCEDURE DatabaseIntegrityCheck ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null);
					string commandText3 = " use master  IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CommandExecute]') )  DROP PROCEDURE CommandExecute ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText3, null);
					string commandText4 = " use master  IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IndexOptimize]') )  DROP PROCEDURE IndexOptimize ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText4, null);
					string commandText5 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'CommandLog Cleanup')   EXEC msdb.dbo.sp_delete_job @job_name = N'CommandLog Cleanup' , @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText5, null);
					string commandText6 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - SYSTEM_DATABASES - FULL')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseBackup - SYSTEM_DATABASES - FULL', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText6, null);
					string commandText7 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - USER_DATABASES - DIFF')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseBackup - USER_DATABASES - DIFF', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText7, null);
					string commandText8 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - USER_DATABASES - FULL')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseBackup - USER_DATABASES - FULL' , @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText8, null);
					string commandText9 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - USER_DATABASES - LOG')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseBackup - USER_DATABASES - LOG', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText9, null);
					string commandText10 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseIntegrityCheck - SYSTEM_DATABASES')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseIntegrityCheck - SYSTEM_DATABASES', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText10, null);
					string commandText11 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseIntegrityCheck - USER_DATABASES')  EXEC msdb.dbo.sp_delete_job @job_name = N'DatabaseIntegrityCheck - USER_DATABASES', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText11, null);
					string commandText12 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'IndexOptimize - USER_DATABASES')  EXEC msdb.dbo.sp_delete_job @job_name = N'IndexOptimize - USER_DATABASES', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText12, null);
					string commandText13 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'Output File Cleanup')  EXEC msdb.dbo.sp_delete_job @job_name = N'Output File Cleanup', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText13, null);
					string commandText14 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'sp_delete_backuphistory')  EXEC msdb.dbo.sp_delete_job @job_name = N'sp_delete_backuphistory', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText14, null);
					string commandText15 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'sp_purge_jobhistory')  EXEC msdb.dbo.sp_delete_job @job_name = N'sp_purge_jobhistory', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText15, null);
					string commandText16 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - USER_DATABASES - FULL')  EXEC msdb.dbo.sp_delete_jobstep @job_name = N'DatabaseBackup - USER_DATABASES - FULL', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText16, null);
					string commandText17 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseBackup - USER_DATABASES - LOG')  EXEC msdb.dbo.sp_delete_jobstep @job_name = N'DatabaseBackup - USER_DATABASES - LOG', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText17, null);
					string commandText18 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'DatabaseIntegrityCheck - USER_DATABASES')  EXEC msdb.dbo.sp_delete_jobstep @job_name = N'DatabaseIntegrityCheck - USER_DATABASES', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText18, null);
					string commandText19 = " USE [msdb]  IF  EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'IndexOptimize - USER_DATABASES')  EXEC msdb.dbo.sp_delete_jobstep @job_name = N'IndexOptimize - USER_DATABASES', @delete_unused_schedule=1 ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText19, null);
					string empty = string.Empty;
					empty = ModUtlVariables.gstrReportPath + "\\..\\Maintenance Plan";
					string commandText20 = "use master ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText20, null);
					string commandText21 = File.ReadAllText(empty + "\\tableCommandLog.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText21, null);
					string commandText22 = File.ReadAllText(empty + "\\spCommandExecute.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText22, null);
					string commandText23 = File.ReadAllText(empty + "\\spDatabaseBackup.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText23, null);
					string commandText24 = File.ReadAllText(empty + "\\spDatabaseIntegrityCheck.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText24, null);
					string commandText25 = File.ReadAllText(empty + "\\spIndexOptimize.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText25, null);
					string commandText26 = File.ReadAllText(empty + "\\tableConfig.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText26, null);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText20, null);
					string commandText27 = File.ReadAllText(empty + "\\createJobs.txt");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText27, null);
					sqlTransaction.Commit();
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgScriptsGenerated"));
					return;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					sqlTransaction.Rollback();
					MessageBox.Show(ex4.Message);
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					sqlConnection.Close();
				}
			}
			if (Conversions.ToBoolean(Operators.AndObject(dataRow[0] != null, Operators.CompareObjectEqual(dataRow[0], "Stopped.", TextCompare: false))))
			{
				MessageBox.Show("SQL Server Agent Services are " + dataRow[0].ToString());
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw new Exception("Sql Server Agent is not configured.");
		}
	}

	private void btnFull_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
				folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
				string text = string.Empty;
				folderBrowserDialog.Description = "Select Full Backup Path";
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					text = folderBrowserDialog.SelectedPath;
					txtFullPath.Text = text;
				}
				SqlConnection sqlConnection = new SqlConnection(conStr);
				try
				{
					sqlConnection.Open();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					MessageBox.Show(ex2.Message);
					ProjectData.ClearProjectError();
				}
				try
				{
					string empty = string.Empty;
					empty = " DECLARE @BackupDirectory SYSNAME  set @BackupDirectory  = '" + text + "'  IF OBJECT_ID('tempdb..#DirTree') IS NOT NULL  DROP TABLE #DirTree  CREATE TABLE #DirTree (  Id int identity(1,1),  SubDirectory nvarchar(255),  Depth smallint,  FileFlag bit,  ParentDirectoryID int  )  INSERT INTO #DirTree (SubDirectory, Depth, FileFlag)  EXEC master..xp_dirtree @BackupDirectory, 10, 1  UPDATE #DirTree  SET ParentDirectoryID = (  SELECT MAX(Id) FROM #DirTree d2  WHERE Depth = d.Depth - 1 AND d2.Id < d.Id  )  FROM #DirTree d  DECLARE   @ID INT,  @BackupFile VARCHAR(MAX),  @Depth TINYINT,  @FileFlag BIT,  @ParentDirectoryID INT,  @wkSubParentDirectoryID INT,  @wkSubDirectory VARCHAR(MAX)  DECLARE @BackupFiles TABLE  (  FileNamePath VARCHAR(MAX),  TransLogFlag BIT,  BackupFile VARCHAR(MAX),      DatabaseName VARCHAR(MAX)  )  DECLARE FileCursor CURSOR LOCAL FORWARD_ONLY FOR  SELECT * FROM #DirTree WHERE FileFlag = 1  OPEN FileCursor  FETCH NEXT FROM FileCursor INTO   @ID,  @BackupFile,  @Depth,  @FileFlag,  @ParentDirectoryID    SET @wkSubParentDirectoryID = @ParentDirectoryID  WHILE @@FETCH_STATUS = 0  BEGIN  WHILE @wkSubParentDirectoryID IS NOT NULL  BEGIN  SELECT @wkSubDirectory = SubDirectory, @wkSubParentDirectoryID = ParentDirectoryID   FROM #DirTree   WHERE ID = @wkSubParentDirectoryID  SELECT @BackupFile = @wkSubDirectory + '\\' + @BackupFile  END  SELECT @BackupFile = @BackupDirectory + @BackupFile  INSERT INTO @BackupFiles (FileNamePath) VALUES(@BackupFile)  FETCH NEXT FROM FileCursor INTO   @ID,  @BackupFile,  @Depth,  @FileFlag,  @ParentDirectoryID   SET @wkSubParentDirectoryID = @ParentDirectoryID        END  CLOSE FileCursor  DEALLOCATE FileCursor  select ID, SubDirectory from #DirTree ";
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, conStr);
					DataTable dataTable = new DataTable();
					sqlDataAdapter.Fill(dataTable);
					grdFullBackup.DataSource = dataTable;
					grdFullBackup.RetrieveStructure();
					string empty2 = string.Empty;
					empty2 = dataTable.Rows[0][1].ToString();
					string[] array = empty2.Split('.');
					string[] array2 = array[0].Split('_');
					int num = array2.Length;
					string inputStr = array2[num - 2];
					string inputStr2 = array2[num - 1];
					FullBackupDate = (int)Math.Round(Conversion.Val(inputStr));
					FullBackupTime = (int)Math.Round(Conversion.Val(inputStr2));
					FullBackupPath = Conversions.ToString(Operators.ConcatenateObject(text + "\\", dataTable.Rows[0][1]));
					ApplyGridSettings();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					MessageBox.Show(ex4.Message);
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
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
	}

	private void btnTrans_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(txtFullPath.Text, string.Empty, TextCompare: false) == 0)
				{
					MessageBox.Show("Select Full backup path first.");
					btnFull.Focus();
					return;
				}
				FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
				folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
				string text = string.Empty;
				folderBrowserDialog.Description = "Select Transactional Backups Path";
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					text = folderBrowserDialog.SelectedPath;
					txtTransPath.Text = text;
				}
				SqlConnection sqlConnection = new SqlConnection(conStr);
				try
				{
					sqlConnection.Open();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					MessageBox.Show(ex2.Message);
					ProjectData.ClearProjectError();
				}
				try
				{
					string empty = string.Empty;
					empty = "DECLARE @BackupDirectory SYSNAME  set @BackupDirectory  = '" + text + "'  IF OBJECT_ID('tempdb..#DirTree') IS NOT NULL  DROP TABLE #DirTree  CREATE TABLE #DirTree (  Id int identity(1,1),  SubDirectory nvarchar(255),  Depth smallint,  FileFlag bit,  ParentDirectoryID int  )  INSERT INTO #DirTree (SubDirectory, Depth, FileFlag)  EXEC master..xp_dirtree @BackupDirectory, 10, 1  UPDATE #DirTree  SET ParentDirectoryID = (  SELECT MAX(Id) FROM #DirTree d2  WHERE Depth = d.Depth - 1 AND d2.Id < d.Id  )  FROM #DirTree d  DECLARE   @ID INT,  @BackupFile VARCHAR(MAX),  @Depth TINYINT,  @FileFlag BIT,  @ParentDirectoryID INT,  @wkSubParentDirectoryID INT,  @wkSubDirectory VARCHAR(MAX)  DECLARE @BackupFiles TABLE  (  FileNamePath VARCHAR(MAX),  TransLogFlag BIT,  BackupFile VARCHAR(MAX),      DatabaseName VARCHAR(MAX)  )  DECLARE FileCursor CURSOR LOCAL FORWARD_ONLY FOR  SELECT * FROM #DirTree WHERE FileFlag = 1  OPEN FileCursor  FETCH NEXT FROM FileCursor INTO   @ID,  @BackupFile,  @Depth,  @FileFlag,  @ParentDirectoryID    SET @wkSubParentDirectoryID = @ParentDirectoryID  WHILE @@FETCH_STATUS = 0  BEGIN  WHILE @wkSubParentDirectoryID IS NOT NULL  BEGIN  SELECT @wkSubDirectory = SubDirectory, @wkSubParentDirectoryID = ParentDirectoryID   FROM #DirTree   WHERE ID = @wkSubParentDirectoryID  SELECT @BackupFile = @wkSubDirectory + '\\' + @BackupFile  END  SELECT @BackupFile = @BackupDirectory + @BackupFile  INSERT INTO @BackupFiles (FileNamePath) VALUES(@BackupFile)  FETCH NEXT FROM FileCursor INTO   @ID,  @BackupFile,  @Depth,  @FileFlag,  @ParentDirectoryID   SET @wkSubParentDirectoryID = @ParentDirectoryID        END  CLOSE FileCursor  DEALLOCATE FileCursor  select ID, SubDirectory from #DirTree ";
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, conStr);
					DataTable dataTable = new DataTable();
					sqlDataAdapter.Fill(dataTable);
					DataTable dataTable2 = new DataTable();
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					dataColumn.ColumnName = "ID";
					dataTable2.Columns.Add(dataColumn);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(string);
					dataColumn2.ColumnName = "SubDirectory";
					dataTable2.Columns.Add(dataColumn2);
					string empty2 = string.Empty;
					List<string> list = new List<string>();
					int count = dataTable.Rows.Count;
					int num = count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						empty2 = dataTable.Rows[num2][1].ToString();
						string[] array = empty2.Split('.');
						string[] array2 = array[0].Split('_');
						int num5 = array2.Length;
						int num6 = (int)Math.Round(Conversion.Val(array2[num5 - 2]));
						int num7 = (int)Math.Round(Conversion.Val(array2[num5 - 1]));
						if ((num6 >= FullBackupDate) & (num7 >= FullBackupTime))
						{
							dataTable2.ImportRow(dataTable.Rows[num2]);
							dataTable2.AcceptChanges();
							list.Add(Conversions.ToString(Operators.ConcatenateObject(text + "\\", dataTable.Rows[num2][1])));
						}
						num2++;
					}
					TransBackupPath = list.ToArray();
					dataTable2.DefaultView.Sort = "ID asc";
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings2();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					MessageBox.Show(ex4.Message);
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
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
	}

	private void btnRestore_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(txtDBName.Text, string.Empty, TextCompare: false) == 0)
				{
					MessageBox.Show("Enter Database name to Restore.");
					txtDBName.Focus();
					return;
				}
				if (Operators.CompareString(txtFullPath.Text, string.Empty, TextCompare: false) == 0)
				{
					MessageBox.Show("Select Full backup path first.");
					btnFull.Focus();
					return;
				}
				if (Operators.CompareString(txtTransPath.Text, string.Empty, TextCompare: false) == 0)
				{
					MessageBox.Show("Select Transactional backup path first.");
					btnTrans.Focus();
					return;
				}
				SqlConnection sqlConnection = new SqlConnection(conStr);
				try
				{
					sqlConnection.Open();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					MessageBox.Show(ex2.Message);
					ProjectData.ClearProjectError();
				}
				string empty = string.Empty;
				try
				{
					empty = " RESTORE DATABASE " + txtDBName.Text.ToString() + " FROM DISK = '" + FullBackupPath + "' WITH NORECOVERY";
					SQLHelper.ExecuteScaler(conStr, CommandType.Text, empty, null);
					int num = TransBackupPath.Length;
					int num2 = num - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						empty = " RESTORE LOG " + txtDBName.Text.ToString() + " FROM DISK = '" + TransBackupPath[num3] + "' WITH NORECOVERY";
						SQLHelper.ExecuteScaler(conStr, CommandType.Text, empty, null);
						num3++;
					}
					empty = " RESTORE DATABASE " + txtDBName.Text.ToString() + " WITH RECOVERY ";
					SQLHelper.ExecuteScaler(conStr, CommandType.Text, empty, null);
					MessageBox.Show("Database Restored.");
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					throw ex4;
				}
				finally
				{
					sqlConnection.Close();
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
	}
}
