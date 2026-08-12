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
using System.Management;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCheckList : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDiagnoseEnvironment
	{
		DiagnosticEnvironment,
		HO,
		Shop
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPerformCheck")]
	private Button _btnPerformCheck;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("PrgBar")]
	private ProgressBar _PrgBar;

	[AccessedThroughProperty("lblstatus")]
	private Label _lblstatus;

	[AccessedThroughProperty("grpServerType")]
	private GroupBox _grpServerType;

	[AccessedThroughProperty("rdoShop")]
	private RadioButton _rdoShop;

	[AccessedThroughProperty("rdoHeadOffice")]
	private RadioButton _rdoHeadOffice;

	[AccessedThroughProperty("btnVerifydata")]
	private Button _btnVerifydata;

	[AccessedThroughProperty("dgvChecklist")]
	private GridEX _dgvChecklist;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	private NameValueCollection mobjControlList;

	private DataTable dtFileList;

	private string CallingForm;

	private string HoMachineName;

	private string HoIPAddress;

	private string strShopCode;

	private string Application_Path;

	public SqlConnection gConn;

	internal virtual Button btnPerformCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPerformCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnPerformCheck != null)
			{
				_btnPerformCheck.Click -= value2;
			}
			_btnPerformCheck = value;
			if (_btnPerformCheck != null)
			{
				_btnPerformCheck.Click += value2;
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

	internal virtual ProgressBar PrgBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrgBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrgBar = value;
		}
	}

	internal virtual Label lblstatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblstatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblstatus = value;
		}
	}

	internal virtual GroupBox grpServerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpServerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpServerType = value;
		}
	}

	internal virtual RadioButton rdoShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoShop_CheckedChanged;
			if (_rdoShop != null)
			{
				_rdoShop.CheckedChanged -= value2;
			}
			_rdoShop = value;
			if (_rdoShop != null)
			{
				_rdoShop.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoHeadOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoHeadOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoHeadOffice_CheckedChanged;
			if (_rdoHeadOffice != null)
			{
				_rdoHeadOffice.CheckedChanged -= value2;
			}
			_rdoHeadOffice = value;
			if (_rdoHeadOffice != null)
			{
				_rdoHeadOffice.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnVerifydata
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnVerifydata;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnVerifydata_Click;
			if (_btnVerifydata != null)
			{
				_btnVerifydata.Click -= value2;
			}
			_btnVerifydata = value;
			if (_btnVerifydata != null)
			{
				_btnVerifydata.Click += value2;
			}
		}
	}

	internal virtual GridEX dgvChecklist
	{
		[DebuggerNonUserCode]
		get
		{
			return _dgvChecklist;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dgvChecklist = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCheckList));
		this.btnPerformCheck = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.PrgBar = new System.Windows.Forms.ProgressBar();
		this.lblstatus = new System.Windows.Forms.Label();
		this.grpServerType = new System.Windows.Forms.GroupBox();
		this.rdoShop = new System.Windows.Forms.RadioButton();
		this.rdoHeadOffice = new System.Windows.Forms.RadioButton();
		this.btnVerifydata = new System.Windows.Forms.Button();
		this.dgvChecklist = new Janus.Windows.GridEX.GridEX();
		this.lstShopInfo = new Candela.uiListControl();
		this.grpServerType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvChecklist).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPerformCheck;
		System.Drawing.Point location = new System.Drawing.Point(452, 495);
		button.Location = location;
		this.btnPerformCheck.Name = "btnPerformCheck";
		System.Windows.Forms.Button button2 = this.btnPerformCheck;
		System.Drawing.Size size = new System.Drawing.Size(71, 23);
		button2.Size = size;
		this.btnPerformCheck.TabIndex = 4;
		this.btnPerformCheck.Text = "Diagnose";
		this.btnPerformCheck.UseVisualStyleBackColor = true;
		this.btnPerformCheck.Visible = false;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(363, 333);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar prgBar = this.PrgBar;
		location = new System.Drawing.Point(90, 496);
		prgBar.Location = location;
		this.PrgBar.Name = "PrgBar";
		System.Windows.Forms.ProgressBar prgBar2 = this.PrgBar;
		size = new System.Drawing.Size(358, 23);
		prgBar2.Size = size;
		this.PrgBar.TabIndex = 6;
		this.PrgBar.Visible = false;
		this.lblstatus.AutoSize = true;
		this.lblstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblstatus;
		location = new System.Drawing.Point(9, 496);
		label.Location = location;
		this.lblstatus.Name = "lblstatus";
		System.Windows.Forms.Label label2 = this.lblstatus;
		size = new System.Drawing.Size(47, 15);
		label2.Size = size;
		this.lblstatus.TabIndex = 7;
		this.lblstatus.Text = "Ready";
		this.lblstatus.Visible = false;
		this.grpServerType.Controls.Add(this.rdoShop);
		this.grpServerType.Controls.Add(this.rdoHeadOffice);
		this.grpServerType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.grpServerType;
		location = new System.Drawing.Point(28, 352);
		groupBox.Location = location;
		this.grpServerType.Name = "grpServerType";
		System.Windows.Forms.GroupBox groupBox2 = this.grpServerType;
		size = new System.Drawing.Size(200, 52);
		groupBox2.Size = size;
		this.grpServerType.TabIndex = 0;
		this.grpServerType.TabStop = false;
		this.grpServerType.Text = "Server Type";
		this.grpServerType.Visible = false;
		this.rdoShop.AutoSize = true;
		this.rdoShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.rdoShop;
		location = new System.Drawing.Point(127, 22);
		radioButton.Location = location;
		this.rdoShop.Name = "rdoShop";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoShop;
		size = new System.Drawing.Size(50, 17);
		radioButton2.Size = size;
		this.rdoShop.TabIndex = 2;
		this.rdoShop.TabStop = true;
		this.rdoShop.Text = "Shop";
		this.rdoShop.UseVisualStyleBackColor = true;
		this.rdoHeadOffice.AutoSize = true;
		this.rdoHeadOffice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.rdoHeadOffice;
		location = new System.Drawing.Point(27, 22);
		radioButton3.Location = location;
		this.rdoHeadOffice.Name = "rdoHeadOffice";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoHeadOffice;
		size = new System.Drawing.Size(82, 17);
		radioButton4.Size = size;
		this.rdoHeadOffice.TabIndex = 1;
		this.rdoHeadOffice.TabStop = true;
		this.rdoHeadOffice.Text = "Head Office";
		this.rdoHeadOffice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnVerifydata;
		location = new System.Drawing.Point(525, 495);
		button5.Location = location;
		this.btnVerifydata.Name = "btnVerifydata";
		System.Windows.Forms.Button button6 = this.btnVerifydata;
		size = new System.Drawing.Size(72, 23);
		button6.Size = size;
		this.btnVerifydata.TabIndex = 11;
		this.btnVerifydata.Text = "Verify Data";
		this.btnVerifydata.UseVisualStyleBackColor = true;
		this.btnVerifydata.Visible = false;
		this.dgvChecklist.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.dgvChecklist.CellToolTip = Janus.Windows.GridEX.CellToolTip.TruncatedText;
		gridEXLayout.LayoutString = resources.GetString("dgvChecklist_DesignTimeLayout.LayoutString");
		this.dgvChecklist.DesignTimeLayout = gridEXLayout;
		this.dgvChecklist.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		Janus.Windows.GridEX.GridEX gridEX = this.dgvChecklist;
		location = new System.Drawing.Point(2, 17);
		gridEX.Location = location;
		this.dgvChecklist.Name = "dgvChecklist";
		Janus.Windows.GridEX.GridEX gridEX2 = this.dgvChecklist;
		size = new System.Drawing.Size(409, 310);
		gridEX2.Size = size;
		this.dgvChecklist.TabIndex = 12;
		this.dgvChecklist.Tag = "notSearchScreen";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(406, 328);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 164);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 13;
		this.lstShopInfo.Visible = false;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(418, 387);
		this.ClientSize = size;
		this.Controls.Add(this.lstShopInfo);
		this.Controls.Add(this.dgvChecklist);
		this.Controls.Add(this.btnVerifydata);
		this.Controls.Add(this.grpServerType);
		this.Controls.Add(this.lblstatus);
		this.Controls.Add(this.PrgBar);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnPerformCheck);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCheckList";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Check List for DB Validation";
		this.grpServerType.ResumeLayout(false);
		this.grpServerType.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvChecklist).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmCheckList(string CallingFormName, string HoName = "", string HoIP = "")
	{
		base.Activated += frmCheckList_Activated;
		base.KeyDown += frmCheckList_KeyDown;
		base.Load += frmCheckList_Load;
		__ENCAddToList(this);
		dtFileList = new DataTable();
		Application_Path = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
		gConn = new SqlConnection();
		InitializeComponent();
		if (!string.IsNullOrEmpty(CallingFormName))
		{
			CallingForm = CallingFormName;
			HoMachineName = HoName;
			HoIPAddress = HoIP;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				btnPerformCheck.Enabled = false;
				btnVerifydata.Enabled = false;
				Cursor = Cursors.WaitCursor;
				lblstatus.Text = "Checking...";
				PrgBar.Value = 0;
				PrgBar.Maximum = dgvChecklist.RowCount;
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				if (Operators.CompareString(dtFileList.Rows[0]["Status"].ToString(), null, TextCompare: false) != 0)
				{
					dtFileList.Columns.Remove("Status");
					dtFileList.Columns.Remove("Resolve Issues");
					dtFileList.Columns.Add("Status");
					dtFileList.Columns.Add("Resolve Issues");
					dgvChecklist.RetrieveStructure();
					ApplyGridSettings();
				}
				string text = "";
				try
				{
					text = MyProject.Computer.Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Lumensoft", "Candela Path", null).ToString().Trim('"');
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text = "";
					ProjectData.ClearProjectError();
				}
				if (Operators.CompareString(Strings.Mid(Application_Path, Application_Path.Length), "\\", TextCompare: false) != 0)
				{
					Application_Path += "\\";
				}
				try
				{
					if (rdoHeadOffice.Checked & (Operators.CompareString(text, "", TextCompare: false) == 0))
					{
						string strSql = "select config_value from tblrcmsconfiguration where config_name='HoCandelaPath'";
						DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
						text = dataTable.Rows[0][0].ToString();
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					text = "";
					ProjectData.ClearProjectError();
				}
				if (Operators.CompareString(text, "", TextCompare: false) != 0 && Operators.CompareString(Strings.Mid(text, text.Length), "\\", TextCompare: false) != 0)
				{
					text += "\\";
				}
				int num = dgvChecklist.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					PrgBar.Value++;
					Application.DoEvents();
					Application.DoEvents();
					DataTable dataTable2 = new DataTable();
					string text2 = dgvChecklist.GetRow(num2).Cells["Object List"].Value.ToString();
					switch (dgvChecklist.GetRow(num2).Cells["Object Type"].Value.ToString())
					{
					case "Registry Value":
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							UpdateStatus(num2, null, "Exist \"" + text + "\"");
						}
						else
						{
							UpdateStatus(num2, null, "Not Exist");
						}
						break;
					case "Path Verification":
						if (string.Equals(Application_Path, text))
						{
							UpdateStatus(num2, null, "Path Verified \"" + Application_Path + "\"");
						}
						else
						{
							UpdateStatus(num2, null, "Not Verified");
						}
						break;
					case "Structure":
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							FolderStructureStatus(num2, text);
						}
						else
						{
							FolderStructureStatus(num2, Application_Path + "\\");
						}
						break;
					case "Sharing":
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							SharedFolderStatus(num2, text);
						}
						else
						{
							SharedFolderStatus(num2, Application_Path + "\\");
						}
						break;
					case "Rights":
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							FolderRightsStatus(num2, text);
						}
						else
						{
							FolderRightsStatus(num2, Application_Path + "\\");
						}
						break;
					case "Table":
						if (Operators.CompareString(text2, "tblListOfReplicatedTables", TextCompare: false) == 0)
						{
							string strSql2 = "select count(TableName) from tblListOfReplicatedTables";
							dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
							if (Conversions.ToInteger(dataTable2.Rows[0][0]) < 141)
							{
								UpdateStatus(num2, null, "Records missing. " + dataTable2.Rows[0][0].ToString() + " rows found.");
							}
							else
							{
								UpdateStatus(num2, null, "Record exists. " + dataTable2.Rows[0][0].ToString() + " rows found.");
							}
						}
						else
						{
							string strSql2 = "if exists(select * from sys.tables where name = '" + text2 + "')begin select 'yes' end else begin select 'no' end";
							dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
							UpdateStatus(num2, dataTable2);
						}
						break;
					case "RCMS Configuration":
					{
						string strSql2 = "if exists(select config_name from tblRCMSConfiguration where config_name = '" + text2 + "')begin select 'yes' end else begin select 'no' end";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						UpdateStatus(num2, dataTable2);
						break;
					}
					case "Shop Configuration":
					{
						string strSql2 = "if exists(select config_name from tblShopConfiguration where config_name = '" + text2 + "' and shop_id= " + lstShopInfo.SelectedIDs + ") begin select 'yes' end else begin select 'no' end";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						UpdateStatus(num2, dataTable2);
						break;
					}
					case "Column":
					{
						string[] array2 = text2.Split(':');
						string strSql2 = "IF EXISTS( SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '" + array2[0] + "' AND  COLUMN_NAME = '" + array2[1] + "')begin select 'yes' end else begin select 'no' end";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						UpdateStatus(num2, dataTable2);
						break;
					}
					case "Stored Procedure":
					{
						string strSql2 = "if exists(select * from sys.procedures where name = '" + text2 + "')begin select 'yes' end else begin select 'no' end";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						UpdateStatus(num2, dataTable2);
						break;
					}
					case "Assembly":
					{
						string strSql2 = "if exists(select * from sys.assemblies where name = '" + text2 + "')begin select 'yes' end else begin select 'no' end";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						UpdateStatus(num2, dataTable2);
						break;
					}
					case "SQL Server Configuration":
					{
						string strSql2 = "select * from sys.configurations where name='" + text2 + "'";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["value"], 1, TextCompare: false))
						{
							UpdateStatus(num2, null, "Enabled");
						}
						else
						{
							UpdateStatus(num2, null, "Disabled");
						}
						break;
					}
					case "Linked Server":
					{
						string strSql2 = "declare @HoSqlInstanceName nvarchar(30) select @HoSqlInstanceName= config_value from tblrcmsconfiguration where config_name='HoSqlInstanceName' if not @HoSqlInstanceName is null or @HoSqlInstanceName='' select [name] from sys.servers where data_source=@HoSqlInstanceName else Return ";
						dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						if (dataTable2.Rows.Count > 0)
						{
							string text4 = Conversions.ToString(MergeDataTableValues(dataTable2));
							if (Operators.CompareString(text4, "", TextCompare: false) != 0)
							{
								UpdateStatus(num2, null, "Exist \"" + text4 + "\"");
							}
							else
							{
								UpdateStatus(num2, null, "Not Exist");
							}
						}
						else
						{
							UpdateStatus(num2, null, "Not Exist");
						}
						break;
					}
					case "Database Configuration":
						switch (text2)
						{
						case "Compatibility Level":
						{
							string strSql2 = "select compatibility_level from sys.databases where name='" + sqlConnection.Database + "'";
							dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
							UpdateStatus(num2, null, dataTable2.Rows[0]["compatibility_level"].ToString());
							break;
						}
						case "Trustworthy":
						{
							string strSql2 = "select is_trustworthy_on from sys.databases where name='" + sqlConnection.Database + "'";
							dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
							if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["is_trustworthy_on"], true, TextCompare: false))
							{
								UpdateStatus(num2, null, "ON");
							}
							else
							{
								UpdateStatus(num2, null, "OFF");
							}
							break;
						}
						case "Authorization":
						{
							string strSql2 = "select suser_sname(owner_sid) from sys.databases where name='" + sqlConnection.Database + "'";
							dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
							if (Operators.CompareString(dataTable2.Rows[0][0].ToString().ToUpper(), "SA", TextCompare: false) == 0)
							{
								UpdateStatus(num2, null, "True [" + dataTable2.Rows[0][0].ToString() + "]");
							}
							else
							{
								UpdateStatus(num2, null, "False [" + dataTable2.Rows[0][0].ToString() + "]");
							}
							break;
						}
						}
						break;
					case "Hosts File Configuration":
						if ((Operators.CompareString(CallingForm, "frmSychData", TextCompare: false) == 0) | (Operators.CompareString(CallingForm, "frmSychDataFtp", TextCompare: false) == 0))
						{
							if (File.Exists("C:\\WINDOWS\\system32\\drivers\\etc\\hosts"))
							{
								string text3 = "";
								string[] array = File.ReadAllLines("C:\\WINDOWS\\system32\\drivers\\etc\\hosts");
								int num5 = array.Length - 1;
								int num6 = 0;
								while (true)
								{
									int num7 = num6;
									num4 = num5;
									if (num7 > num4)
									{
										break;
									}
									if (array[num6].Contains(HoIPAddress) & array[num6].Contains(HoMachineName.ToLower()))
									{
										text3 = array[num6];
										UpdateStatus(num2, null, "True [" + text3 + "]");
										break;
									}
									num6++;
								}
								if (Operators.CompareString(text3, "", TextCompare: false) == 0)
								{
									UpdateStatus(num2, null, "False [Head Office IP not found.]");
								}
							}
							else
							{
								UpdateStatus(num2, null, "False [Hosts file not found.]");
							}
						}
						else if ((Operators.CompareString(CallingForm, "MDIParent1", TextCompare: false) == 0) | (Operators.CompareString(CallingForm, "frmSychDataAtHO", TextCompare: false) == 0))
						{
							UpdateStatus(num2, null, "Not Required");
						}
						break;
					case "Disk Drive":
					{
						string driveLetter = text.Substring(0, text.IndexOf("\\") + 1);
						GetSpaceInDrive(Conversions.ToString(num2), driveLetter);
						break;
					}
					}
					Thread.Sleep(150);
					Application.DoEvents();
					Application.DoEvents();
					num2++;
				}
				lblstatus.Text = "Done";
				ApplyGridSettings();
				int num8 = dgvChecklist.RowCount - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					string text5 = dgvChecklist.GetRow(num9).Cells["Status"].Value.ToString().ToUpper();
					if (text5.Contains("NOT EXIST") | text5.Contains("NOT VERIFIED") | text5.Contains("FOLDER 'DATALOGFILES'") | text5.Contains("LIMITED ACCESS") | text5.Contains("NOT SHARED") | text5.Contains("OFF") | text5.Contains("DISABLED") | text5.Contains("RECORDS MISSING") | text5.Contains("70") | text5.Contains("80") | text5.Contains("FALSE"))
					{
						GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
						gridEXFormatStyle.ForeColor = Color.Red;
						dgvChecklist.GetRow(num9).RowStyle = gridEXFormatStyle;
						MessageBox.Show("Perform check completed with some issues. Please resolve them and try again later for data transfer or contact Lumensoft for further assistance. ", "Perform Check", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						Cursor = Cursors.Default;
						btnPerformCheck.Enabled = true;
						return;
					}
					num9++;
				}
				MessageBox.Show("Perform check completed successfully.", "Perform Check", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				lblstatus.Text = "Error";
				MessageBox.Show("Perform check failed. " + ex6.Message, "Perform Check", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
				btnPerformCheck.Enabled = true;
				btnVerifydata.Enabled = true;
			}
		}
	}

	public void FolderRightsStatus(int counter, string CandelaPath)
	{
		try
		{
			if (Directory.Exists(CandelaPath + "DatalogFiles"))
			{
				if (Conversions.ToBoolean(GetDirectorySecurity(CandelaPath + "DatalogFiles", "Everyone")))
				{
					UpdateStatus(counter, null, "Full Access");
				}
				else
				{
					UpdateStatus(counter, null, "Limited Access");
				}
			}
			else
			{
				UpdateStatus(counter, null, "Folder 'DatalogFiles' doesn't exist.");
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

	public void FolderStructureStatus(int counter, string CandelaPath)
	{
		try
		{
			if (rdoShop.Checked)
			{
				if (Directory.Exists(CandelaPath + "DatalogFiles\\HO\\Sent\\Transferred") & Directory.Exists(CandelaPath + "DatalogFiles\\HO\\Received\\Executed"))
				{
					UpdateStatus(counter, null, "Exist");
				}
				else if (!Directory.Exists(CandelaPath + "DatalogFiles\\HO\\Sent\\Transferred"))
				{
					UpdateStatus(counter, null, "Not Exist. " + CandelaPath + "DatalogFiles\\HO\\Sent\\Transferred");
				}
				else if (!Directory.Exists(CandelaPath + "DatalogFiles\\HO\\Received\\Executed"))
				{
					UpdateStatus(counter, null, "Not Exist. " + CandelaPath + "DatalogFiles\\HO\\Received\\Executed");
				}
				else
				{
					UpdateStatus(counter, null, "Not Exist");
				}
			}
			else if (rdoHeadOffice.Checked)
			{
				if (Directory.Exists(CandelaPath + "DatalogFiles\\" + strShopCode + "\\Sent\\Transferred") & Directory.Exists(CandelaPath + "DatalogFiles\\" + strShopCode + "\\Received\\Executed"))
				{
					UpdateStatus(counter, null, "Exist" + CandelaPath);
				}
				else if (!Directory.Exists(CandelaPath + "DatalogFiles\\" + strShopCode + "\\Sent\\Transferred"))
				{
					UpdateStatus(counter, null, "Not Exist. " + CandelaPath + "DatalogFiles\\" + strShopCode + "\\Sent\\Transferred");
				}
				else if (!Directory.Exists(CandelaPath + "DatalogFiles\\" + strShopCode + "\\Received\\Executed"))
				{
					UpdateStatus(counter, null, "Not Exist. " + CandelaPath + "DatalogFiles\\" + strShopCode + "\\Received\\Executed");
				}
				else
				{
					UpdateStatus(counter, null, "Not Exist");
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

	public void SharedFolderStatus(int counter, string CandelaPath)
	{
		try
		{
			if (Directory.Exists(CandelaPath + "DatalogFiles"))
			{
				string sharedFolders = GetSharedFolders();
				if (Operators.CompareString(sharedFolders, "Shared", TextCompare: false) == 0)
				{
					UpdateStatus(counter, null, "Shared");
				}
				else
				{
					UpdateStatus(counter, null, "Not Shared");
				}
			}
			else
			{
				UpdateStatus(counter, null, "Folder 'DatalogFiles' doesn't exist.");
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

	private void frmCheckList_Activated(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			dgvChecklist.GroupByBoxVisible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCheckList_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
			else if ((e.Control & (e.KeyCode == Keys.D)) && btnPerformCheck.Enabled)
			{
				Button1_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmCheckList_Load(object sender, EventArgs e)
	{
		try
		{
			LoadDiagonisticEnvironmentData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Loading Check List failed. " + ex2.Message, "Load Check List", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			btnPerformCheck.Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	public object FillGrid()
	{
		object result = default(object);
		try
		{
			List<string> list = new List<string>();
			list.Add("Candela Path-Registry Value");
			list.Add("Candela Actual Path-Path Verification");
			list.Add("Folders Created-Structure");
			list.Add("Folders Shared-Sharing");
			list.Add("Folders Permissions-Rights");
			list.Add("Available Free Space-Disk Drive");
			list.Add("tblFileNo-Table");
			list.Add("tblDataLog-Table");
			list.Add("tblDataLogShopWise-Table");
			list.Add("tblDataLogTemp-Table");
			list.Add("tblDataLogShopWiseTemp-Table");
			list.Add("tblTmpDataSync-Table");
			list.Add("tblSSB_ErrorLog-Table");
			list.Add("tblSSBMessageStatus-Table");
			list.Add("tblListOfReplicatedTables-Table");
			list.Add("DataLogEntery-RCMS Configuration");
			list.Add("Total Send Record Per Queue-RCMS Configuration");
			list.Add("RsInfo-RCMS Configuration");
			list.Add("HoCandelaPath-RCMS Configuration");
			list.Add("HoIPAddress-RCMS Configuration");
			list.Add("HoSqlInstanceName-RCMS Configuration");
			list.Add("FTPTransferMode-RCMS Configuration");
			list.Add("FTPCompany-RCMS Configuration");
			list.Add("FTPServer-RCMS Configuration");
			list.Add("FTPUser-RCMS Configuration");
			list.Add("FTPPassword-RCMS Configuration");
			list.Add("IsNewWayTransfer-RCMS Configuration");
			list.Add("AutoFTPFilesCopy-RCMS Configuration");
			list.Add("Shop_IP_Address-Shop Configuration");
			list.Add("Shop_SQLInst_Name-Shop Configuration");
			list.Add("Shop_Window_UserName-Shop Configuration");
			list.Add("Shop_Windows_Password-Shop Configuration");
			list.Add("Shop_Candela_Path-Shop Configuration");
			list.Add("Shop_Auto_Replication-Shop Configuration");
			list.Add("SSB_Status-Shop Configuration");
			list.Add("LastSyncDateTime-Shop Configuration");
			list.Add("tblPurchaseOrders:UserType-Column");
			list.Add("tblPurchaseOrderDetail:UserType-Column");
			list.Add("tblSupplierInvoice:UserType-Column");
			list.Add("tblStrItemAdjustment:Str_ID-Column");
			list.Add("tblDataLog:temp_id-Column");
			list.Add("usp_Dsync_SyncProcess-Stored Procedure");
			list.Add("usp_DSync_ExecuteDataAtHO-Stored Procedure");
			list.Add("usp_DSync_ExecuteDataAtShop-Stored Procedure");
			list.Add("usp_Dsync_PrepareDataForHO-Stored Procedure");
			list.Add("usp_Dsync_PrepareDataForShop-Stored Procedure");
			list.Add("usp_Dsync_FileOperation-Stored Procedure");
			list.Add("ftpCreateDirectory-Stored Procedure");
			list.Add("ftpDownload-Stored Procedure");
			list.Add("ftpDownloadAll-Stored Procedure");
			list.Add("ftpMoveFile-Stored Procedure");
			list.Add("ftpUpload-Stored Procedure");
			list.Add("ftpUploadAll-Stored Procedure");
			list.Add("sp_MaxFileNo-Stored Procedure");
			list.Add("sp_MaxFileNoForHO-Stored Procedure");
			list.Add("CompressFile-Stored Procedure");
			list.Add("CopyXmlToTable-Stored Procedure");
			list.Add("CreateFile-Stored Procedure");
			list.Add("DecryptFile-Stored Procedure");
			list.Add("EncryptFile-Stored Procedure");
			list.Add("MoveFile-Stored Procedure");
			list.Add("Writetofile-Stored Procedure");
			list.Add("SP_SSB_UpdateStatusAtHO-Stored Procedure");
			list.Add("SP_SSB_UpdateStatusAtShop-Stored Procedure");
			list.Add("CreateFile-Assembly");
			list.Add("FTPFunc-Assembly");
			list.Add("CLR Enabled-SQL Server Configuration");
			list.Add("xp_cmdshell-SQL Server Configuration");
			list.Add("Ole Automation Procedures-SQL Server Configuration");
			list.Add("Remote Linked Server-Linked Server");
			list.Add("Compatibility Level-Database Configuration");
			list.Add("Trustworthy-Database Configuration");
			list.Add("Authorization-Database Configuration");
			list.Add("Head Office IP-Hosts File Configuration");
			result = list.ToArray();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occured while creating list. " + ex2.Message, "Create List", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
		return result;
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
			MessageBox.Show("An error occured while closing Check List. " + ex2.Message, "Exit Check List", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
	}

	public object UpdateStatus(int counter, DataTable dtUpdate = null, string strUpdate = "")
	{
		try
		{
			if (dtUpdate != null)
			{
				if (Operators.ConditionalCompareObjectEqual(dtUpdate.Rows[0][0], "yes", TextCompare: false))
				{
					dgvChecklist.GetRow(counter).BeginEdit();
					dgvChecklist.GetRow(counter).Cells["Status"].Value = "Exist";
					dgvChecklist.GetRow(counter).EndEdit();
				}
				else if (Operators.ConditionalCompareObjectEqual(dtUpdate.Rows[0][0], "no", TextCompare: false))
				{
					dgvChecklist.GetRow(counter).BeginEdit();
					dgvChecklist.GetRow(counter).Cells["Status"].Value = "Not Exist";
					dgvChecklist.GetRow(counter).EndEdit();
				}
			}
			else if (Operators.CompareString(strUpdate, "", TextCompare: false) != 0)
			{
				dgvChecklist.GetRow(counter).BeginEdit();
				dgvChecklist.GetRow(counter).Cells["Status"].Value = strUpdate;
				dgvChecklist.GetRow(counter).EndEdit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occured while updating grid. " + ex2.Message, "Update Grid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	public object GetDirectorySecurity(string FileName, string Account)
	{
		object result = default(object);
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl();
			AuthorizationRuleCollection accessRules = accessControl.GetAccessRules(includeExplicit: true, includeInherited: true, Type.GetType("System.Security.Principal.NTAccount"));
			bool flag = default(bool);
			foreach (FileSystemAccessRule item in accessRules)
			{
				if ((item.FileSystemRights == FileSystemRights.FullControl) & (Operators.CompareString(item.IdentityReference.Value, Account, TextCompare: false) == 0) & (item.AccessControlType == AccessControlType.Allow))
				{
					flag = true;
				}
				else if ((item.FileSystemRights == FileSystemRights.FullControl) & (Operators.CompareString(item.IdentityReference.Value, Account, TextCompare: false) == 0) & (item.AccessControlType == AccessControlType.Deny))
				{
					flag = false;
				}
			}
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occured while checking permissions. " + ex2.Message, "Folders Permissions", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string GetSharedFolders()
	{
		string result = default(string);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select * from win32_share");
			string text = "";
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				string left = item["Type"].ToString();
				string left2 = item["Name"].ToString();
				if ((Operators.CompareString(left, "0", TextCompare: false) == 0) & (Operators.CompareString(left2, "DatalogFiles", TextCompare: false) == 0))
				{
					text = "Shared";
				}
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = "Unshared";
			}
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occured while checking folders sharing status. " + ex2.Message, "Folders Sharing", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void rdoShop_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void rdoHeadOffice_CheckedChanged(object sender, EventArgs e)
	{
	}

	public object MergeDataTableValues(DataTable dtTable)
	{
		string text = "";
		checked
		{
			if (dtTable.Rows.Count > 0)
			{
				int num = dtTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text = Conversions.ToString(Operators.ConcatenateObject(text, dtTable.Rows[num2]["name"]));
					if (num2 != dtTable.Rows.Count - 1)
					{
						text += ",    ";
					}
					num2++;
				}
			}
			return text;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			dgvChecklist.RootTable.Columns[0].Width = 130;
			dgvChecklist.RootTable.Columns[1].Width = 140;
			dgvChecklist.RootTable.Columns[2].Width = 140;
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

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnVerifydata_Click(object sender, EventArgs e)
	{
		btnVerifydata.Enabled = false;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		string text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		checked
		{
			string text3;
			try
			{
				string text2 = global::Utility.Utility.GetSystemConfigurationValue("HoSqlInstanceName").ToUpper();
				text3 = text2;
				text3 = ((Strings.InStr(1, text3, "\\SQLEXPRESS", CompareMethod.Text) <= 0) ? text3 : Strings.Mid(text3, 1, Strings.InStr(1, text3, "\\") - 1));
				text3 = "[" + Dns.GetHostByName(text3).AddressList[0].ToString() + "]." + sqlConnectionStringBuilder.InitialCatalog + ".dbo.";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowInformationMessage("Head office SQL Instance not found.");
				ProjectData.ClearProjectError();
				return;
			}
			SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
			sqlConnection.Open();
			SqlTransaction trans = sqlConnection.BeginTransaction();
			DataSet dataSet = new DataSet();
			DataTable dataTable = new DataTable();
			DataRow dataRow = dataTable.NewRow();
			dataTable.Columns.Add("Table");
			dataTable.Columns.Add("Shop");
			dataTable.Columns.Add("Server");
			dataTable.Columns.Add("Detail");
			PrgBar.Value = 0;
			PrgBar.Maximum = 200;
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			try
			{
				string text4 = "";
				try
				{
					string text5 = "SQLBrowser";
					ServiceController serviceController = new ServiceController(text5);
					string path = "Win32_Service.Name='" + text5 + "'";
					ManagementPath path2 = new ManagementPath(path);
					ManagementObject managementObject = new ManagementObject(path2);
					object[] array = new object[1];
					string text6 = "Automatic";
					array[0] = text6;
					managementObject.InvokeMethod("ChangeStartMode", array);
					if (serviceController.Status == ServiceControllerStatus.Stopped)
					{
						serviceController.Start();
					}
					else if (serviceController.Status == ServiceControllerStatus.Paused)
					{
						serviceController.Continue();
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				text4 = "select count(*) from  " + text3 + " tblAdvanceOrder where shop_id= " + Conversions.ToString(shopID);
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblAdvanceOrder where shop_id= " + Conversions.ToString(shopID);
				int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow[0] = "tblAdvanceOrder";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblAdvanceOrderDetail where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblAdvanceOrderDetail where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAdvanceOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblAlertMessages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblAdvanceOrderDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertMessages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblAlertsMaster ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblAlertsMaster ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertsMaster";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblAlertsDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblAlertsDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertsDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblComputerList ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblComputerList ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblComputerList";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDispatchOrder where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDispatchOrder where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDispatchOrder";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDispatchOrderDetail where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblDispatchOrderDetail where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDispatchOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblEmployeeAttendance where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblEmployeeAttendance where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblEmployeeAttendance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblExchangeRequests where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblExchangeRequests where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblExchangeRequests";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblExchangeRequestItems where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblExchangeRequestItems where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblExchangeRequestItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlCOAMain ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlCOAMain ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlCOAMainSub ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblGlCOAMainSub ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSub";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlCOAMainSubSub ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlCOAMainSubSub ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSubSub";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlCOAMainSubSubDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlCOAMainSubSubDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSubSubDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLComputerList ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblGLComputerList ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLComputerList";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLConfiguration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLConfiguration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLConfiguration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityControlRight ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLSecurityControlRight ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityControlRight";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityFormControl ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLSecurityFormControl ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityFormControl";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityForm ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblGLSecurityForm ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityForm";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityGroup ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLSecurityGroup ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityGroup";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityUser ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLSecurityUser ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityUser";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGLSecurityUserLocation ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGLSecurityUserLocation ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLSecurityUserLocation";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlVoucher where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlVoucher where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlVoucherDetail where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblGlVoucherDetail where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGRNPosting ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGRNPosting ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGRNPosting";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblLanguageBasedControls ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblLanguageBasedControls ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblLanguageBasedControls";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblMemberInfo where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblMemberInfo where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberInfo";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblMemberClosing where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblMemberClosing where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberClosing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblMemberReceipts where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblMemberReceipts where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberReceipts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblMushroomCommon ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblMushroomCommon ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMushroomCommon";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPaymentType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPaymentType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPaymentType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPhysicalInventoryChecks where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPhysicalInventoryChecks where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPhysicalInventoryChecks";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPhysicalInventoryItems where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblPhysicalInventoryItems where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPhysicalInventoryItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPosCashFlowReport where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPosCashFlowReport where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosCashFlowReport";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPosOpeningBalance where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPosOpeningBalance where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosOpeningBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblProductItem ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblProductItem ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductItem";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblProductsBlocked where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblProductsBlocked where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductsBlocked";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPurchaseOrders where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPurchaseOrders where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPurchaseOrders";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblPurchaseOrderDetail where shop_id =" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblPurchaseOrderDetail where shop_id =" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPurchaseOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblRCMSConfiguration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblRCMSConfiguration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportsSchedule";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblReportsSchedule ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblReportsSchedule ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportsSchedule";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblReportTemplateMain ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblReportTemplateMain ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportTemplateMain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblReportTemplateDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblReportTemplateDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportTemplateDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSales where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSales  where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSales";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSalesLineItems  where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSalesLineItems  where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSalesLineItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblAccountTransactions  where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblAccountTransactions  where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAccountTransactions";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSecurityControlRight ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSecurityControlRight ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityControlRight";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSecurityForm ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSecurityForm ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityForm";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSecurityFormControl ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSecurityFormControl ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityFormControl";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSecurityGroup where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSecurityGroup where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityGroup";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSecurityGroupShops where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSecurityGroupShops where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityGroupShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "TblSecurityUser where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  TblSecurityUser where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "TblSecurityUser";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopConfiguration where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopConfiguration where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopConfiguration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopDailyReport where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopDailyReport where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopDailyReport";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopMessages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblShopMessages ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopMessages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopOrderAlteration where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopOrderAlteration where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderAlteration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopOrderDetail where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopOrderDetail where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopOrderAttribute where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopOrderAttribute where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderAttribute";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopProductInventory where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblShopProductInventory where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopProductInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopStockAudit where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopStockAudit where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopStockAudit";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopStockAuditDetail where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopStockAuditDetail where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopStockAuditDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopWastage where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopWastage where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopWastage";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblShopWastageDetails where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblShopWastageDetails where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopWastageDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblStrMaster ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblStrMaster ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrMaster";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblStrs where (dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID) + ") and str_status <> 'Close'";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblStrs where (dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID) + ") and str_status <> 'Close'";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrs";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataRow[3] = 1;
				DataTable dataTable2 = new DataTable();
				text4 = "select convert(nvarchar(5),1) as Detail,str_id as [Str ID],str_number as [Str Number] from " + text3 + "tblstrs where (dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID) + ") and (str_id not in (select str_id from tblstrs where (dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID) + ") and str_status <> 'Close')) and str_status <> 'Close'";
				dataTable2 = new DAL.DALReports().GetDataTable(text4, trans);
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblStrItems where dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblStrItems where dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblStrItemAdjustment where dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblStrItemAdjustment where dispatch_shop_id= " + Conversions.ToString(shopID) + " or receive_shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrItemAdjustment";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblStrChain ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblStrChain ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrChain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSupplierClosingBalance ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSupplierClosingBalance ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierClosingBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSupplierInvoice where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSupplierInvoice where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierInvoice";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblProductionInventory where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblProductionInventory where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductionInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSupplierAccounts where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSupplierAccounts where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierAccounts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSupplierPayments where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblSupplierPayments where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierPayments";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSuppPaymentType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSuppPaymentType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSuppPaymentType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblSuppPurchaseReturn where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblSuppPurchaseReturn where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSuppPurchaseReturn";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblProductionInventory where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblProductionInventory where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductionInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblTemplateProductBarcode ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblTemplateProductBarcode ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblTemplateProductBarcode";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblWarehouseTransfer where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblWarehouseTransfer where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblWarehouseTransfer";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblWarehouseTransferDetail where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblWarehouseTransferDetail where shop_id = " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblWarehouseTransferDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefFinancialYear ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefFinancialYear ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefFinancialYear";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefFinancialYearStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefFinancialYearStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefFinancialYearStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefGLCostCenter ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefGLCostCenter ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefGLCostCenter";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefGLNotes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefGLNotes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefGLNotes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefLocation ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefLocation ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefLocation";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlDefVoucherType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlDefVoucherType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefVoucherType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlVoucherTemp where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlVoucherTemp  where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherTemp";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblGlVoucherTempDetail  where shop_id= " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblGlVoucherTempDetail  where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherTempDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefAccountHeads ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefAccountHeads ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefAccountHeads";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefAgeGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblDefAgeGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefAgeGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefCalendarSeasons ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefCalendarSeasons ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCalendarSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefCategory ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblDefCategory ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCategory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefCities ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefCities ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCities";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefCityAreas ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				PrgBar.Value++;
				text4 = "select count(*) from  tblDefCityAreas ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCityAreas";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefCombinitions ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefCombinitions ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCombinitions";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefCreditCards ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefCreditCards ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCreditCards";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefDefects ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefDefects ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDefects";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefDiscountProducts ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefDiscountProducts ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDiscountProducts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefDiscountShops where shop_id = " + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefDiscountShops where shop_id= " + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDiscountShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefEmployeeType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefEmployeeType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefEmployeeType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefLineItems ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefLineItems ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefLineItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefLocations ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefLocations ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefLocations";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefMembershipGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefMembershipGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefMembershipGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefMemberTypes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefMemberTypes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefMemberTypes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefOrderAttributes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefOrderAttributes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefOrderAttributes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefPackagingCodes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefPackagingCodes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefPackagingCodes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProdInvTemplateDetails ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProdInvTemplateDetails ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProdInvTemplateDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductAssembly ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductAssembly ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductAssembly";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductInvLevelNBlock ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductInvLevelNBlock ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductInvLevelNBlock";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductPrice ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductPrice ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPrice";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductPriceCustomerBased ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductPriceCustomerBased ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPriceCustomerBased";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductPriceShopBased ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductPriceShopBased ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPriceShopBased";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProducts ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProducts ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProducts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefProductsDefaultValues ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductsDefaultValues ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductsDefaultValues";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text4 = "select count(*) from  " + text3 + "tblDefProductValueAdditionBy ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefProductValueAdditionBy ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductValueAdditionBy";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefSeasons ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefSeasons ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopCommissionSharing ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopCommissionSharing ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopCommissionSharing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopCreditCards ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopCreditCards ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopCreditCards";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopEmployees ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopEmployees ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopEmployees";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopExpenseSharing ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopExpenseSharing ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopExpenseSharing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopOpenBalance ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopOpenBalance ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopOpenBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopPriorityTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopPriorityTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopPriorityTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopProductLocations ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopProductLocations ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopProductLocations";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShops ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShops ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefShopSeasons ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefShopSeasons ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefsizes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefsizes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefsizes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefStrTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefStrTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefStrTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefStrTemplateDetails ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefStrTemplateDetails ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefStrTemplateDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefSuppliers ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefSuppliers ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefSuppliers";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefTouchGroupProduct ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefTouchGroupProduct ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTouchGroupProduct";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefTouchGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefTouchGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTouchGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "tblDefWastages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblDefWastages ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefWastages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboBudgetPeriod ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboBudgetPeriod ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboBudgetPeriod";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboDeliveryMedia ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboDeliveryMedia ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDeliveryMedia";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboDiscountChargedTo ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboDiscountChargedTo ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountChargedTo";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboDiscountDuration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboDiscountDuration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountDuration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboDiscountTypes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboDiscountTypes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountTypes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboDispatchStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboDispatchStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDispatchStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboGlVoucherType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboGlVoucherType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboGlVoucherType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboMembershipStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboMembershipStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboMembershipStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboProductAcquireType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboProductAcquireType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductAcquireType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboProductGender ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboProductGender ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductGender";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboProductLifeType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboProductLifeType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductLifeType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboProductManufacturedBy ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboProductManufacturedBy ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductManufacturedBy";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboProductPurchaseType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboProductPurchaseType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductPurchaseType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboReceiveStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboReceiveStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboReceiveStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboShopPriority ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboShopPriority ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboShopPriority";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboShopType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboShopType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboShopType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value++;
				text4 = "select count(*) from  " + text3 + "cboSTRMode ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboSTRMode ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboSTRMode";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value = 170;
				text4 = "select count(*) from  " + text3 + "cboSTRStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboSTRStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboSTRStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value = 180;
				text4 = "select count(*) from  " + text3 + "cboTableCollection ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  cboTableCollection ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboTableCollection";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value = 190;
				text4 = "select count(*) from  " + text3 + "tblaccountshopbab where shop_id=" + Conversions.ToString(shopID);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblaccountshopbab where shop_id=" + Conversions.ToString(shopID);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblaccountshopbab";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				PrgBar.Value = 200;
				text4 = "select count(*) from  " + text3 + "tblListOfReplicatedTables ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				text4 = "select count(*) from  tblListOfReplicatedTables ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text4, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblListOfReplicatedTables";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] array2 = new DataColumn[1];
				DataColumn[] array3 = new DataColumn[1];
				array2[0] = dataTable.Columns["Detail"];
				array3[0] = dataTable2.Columns["Detail"];
				DataRelation relation = new DataRelation("STR", array2, array3, createConstraints: false);
				dataSet.Relations.Add(relation);
				dataSet.AcceptChanges();
				frmVarifiedDataPOPUP frmVarifiedDataPOPUP2 = new frmVarifiedDataPOPUP();
				frmVarifiedDataPOPUP2.datset = dataSet;
				frmVarifiedDataPOPUP2.ShowDialog();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
			}
			btnVerifydata.Enabled = true;
		}
	}

	public void WriteHoIPinHostsFile()
	{
		try
		{
			object obj = HoIPAddress + "    " + HoMachineName.ToLower();
			using (StreamWriter streamWriter = new StreamWriter("C:\\WINDOWS\\system32\\drivers\\etc\\hosts", append: true))
			{
				streamWriter.WriteLine(streamWriter.NewLine);
				streamWriter.WriteLine(RuntimeHelpers.GetObjectValue(obj));
			}
			UpdateResolveStatus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Hosts file cannot be updated. " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void UpdateResolveStatus()
	{
		try
		{
			dgvChecklist.GetRow().BeginEdit();
			dgvChecklist.GetRow().Cells["Status"].Value = "Resolved";
			dgvChecklist.GetRow().EndEdit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void CreateDirectories()
	{
		try
		{
			if (rdoHeadOffice.Checked)
			{
				if (!Directory.Exists(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Received\\Executed"))
				{
					Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Received\\Executed");
					if (!Directory.Exists(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Sent\\Transferred"))
					{
						Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Sent\\Transferred");
					}
				}
				else if (!Directory.Exists(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Sent\\Transferred"))
				{
					Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Sent\\Transferred");
					if (!Directory.Exists(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Received\\Executed"))
					{
						Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\" + strShopCode + "\\Received\\Executed");
					}
				}
			}
			else if (rdoShop.Checked)
			{
				if (!Directory.Exists(Application_Path + "\\DatalogFiles\\HO\\Sent\\Transferred"))
				{
					Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\HO\\Sent\\Transferred");
					if (!Directory.Exists(Application_Path + "\\DatalogFiles\\HO\\Received\\Executed"))
					{
						Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\HO\\Received\\Executed");
					}
				}
				else if (!Directory.Exists(Application_Path + "\\DatalogFiles\\HO\\Received\\Executed"))
				{
					Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\HO\\Received\\Executed");
					if (!Directory.Exists(Application_Path + "\\DatalogFiles\\HO\\Sent\\Transferred"))
					{
						Directory.CreateDirectory(Application_Path + "\\DatalogFiles\\HO\\Sent\\Transferred");
					}
				}
			}
			else
			{
				MessageBox.Show("Cannot resolve issue. Please contact Lumensoft.", "Replicattion Troubleshoot", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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

	public void ShareDirecotry()
	{
		try
		{
			List<SharePermissionEntry> list = new List<SharePermissionEntry>();
			SharePermissionEntry item = new SharePermissionEntry(string.Empty, "Everyone", SharedFolder.SharePermissions.FullControl, AlloworDenyPermission: true);
			SharePermissionEntry item2 = new SharePermissionEntry(Environment.UserDomainName, Environment.UserName, SharedFolder.SharePermissions.FullControl, AlloworDenyPermission: true);
			list.Add(item2);
			list.Add(item);
			switch (SharedFolder.ShareExistingFolder("DatalogFiles", "This folder contains the files related to Candela RMS.", Application_Path + "\\DatalogFiles", list))
			{
			case SharedFolder.NET_API_STATUS.NERR_DuplicateShare:
				UpdateResolveStatus();
				break;
			default:
				MessageBox.Show("Share was not created. It must be shared manually.", "Sharing Folder", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				break;
			case SharedFolder.NET_API_STATUS.NERR_Success:
				break;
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			DataRowView dataRowView = (DataRowView)lstShopInfo.ListItem.SelectedItem;
			strShopCode = dataRowView.Row.ItemArray[0].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void GetSpaceInDrive(string counter, string DriveLetter)
	{
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			DriveInfo[] array = drives;
			double num = default(double);
			foreach (DriveInfo driveInfo in array)
			{
				if ((Operators.CompareString(driveInfo.Name, DriveLetter, TextCompare: false) == 0 && driveInfo.IsReady) ? true : false)
				{
					num = Math.Round((double)driveInfo.AvailableFreeSpace / 1073741824.0, 2);
				}
			}
			if (num >= 1.0)
			{
				UpdateStatus(Conversions.ToInteger(counter), null, "True [" + Conversions.ToString(num) + "GB >= 1GB]");
			}
			else
			{
				UpdateStatus(Conversions.ToInteger(counter), null, "False [" + Conversions.ToString(num) + "GB < 1GB]");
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

	private void LoadDiagonisticEnvironmentData()
	{
		Service service = new Service();
		try
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(EnumGridDiagnoseEnvironment.DiagnosticEnvironment.ToString());
			dataTable.Columns.Add(EnumGridDiagnoseEnvironment.HO.ToString());
			dataTable.Columns.Add(EnumGridDiagnoseEnvironment.Shop.ToString());
			DataRow dataRow = dataTable.NewRow();
			DataRow dataRow2 = dataTable.NewRow();
			DataRow dataRow3 = dataTable.NewRow();
			DataRow dataRow4 = dataTable.NewRow();
			DataRow dataRow5 = dataTable.NewRow();
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			empty = service.GetCompanyInfo();
			string serviceVersionHO = service.GetServiceVersionHO();
			string value = global::Utility.Utility.GetSystemConfigurationValue("ServiceVer").ToString();
			string empty4 = string.Empty;
			empty4 = GetShopCompanyInfo();
			string[] array = empty4.Split(',');
			string value2 = array[0].ToString();
			string value3 = array[1].ToString();
			string[] array2 = empty.Split(',');
			string text = array2[0].ToString();
			string text2 = array2[1].ToString();
			string[] array3 = text.Split(':');
			empty2 = array3[1].ToString();
			string[] array4 = text2.Split(':');
			empty3 = array4[1].ToString();
			string shopLicenseKey = GetShopLicenseKey();
			long shopMaxTransferID = GetShopMaxTransferID();
			string licenseKey = service.GetLicenseKey();
			long maxTransferedID = service.GetMaxTransferedID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			dataRow[0] = "Company Name";
			dataRow[1] = empty3;
			dataRow[2] = value3;
			dataTable.Rows.InsertAt(dataRow, 0);
			dataRow2[0] = "Database Name";
			dataRow2[1] = empty2;
			dataRow2[2] = value2;
			dataTable.Rows.InsertAt(dataRow2, 1);
			dataRow3[0] = "Max Transfer ID";
			dataRow3[1] = maxTransferedID;
			dataRow3[2] = shopMaxTransferID;
			dataTable.Rows.InsertAt(dataRow3, 2);
			dataRow4[0] = "License Key";
			dataRow4[1] = licenseKey;
			dataRow4[2] = shopLicenseKey;
			dataTable.Rows.InsertAt(dataRow4, 3);
			dataRow5[0] = "Service Version";
			dataRow5[1] = serviceVersionHO;
			dataRow5[2] = value;
			dataTable.Rows.InsertAt(dataRow5, 4);
			dgvChecklist.DataSource = dataTable;
			dgvChecklist.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetShopLicenseKey()
	{
		try
		{
			string empty = string.Empty;
			if (Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey").ToString()))
			{
				return string.Empty;
			}
			return global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey").ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long GetShopMaxTransferID()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			SqlCommand sqlCommand = new SqlCommand("select isnull(max(pk_id),0) from tblDataLog", sqlConnection);
			sqlCommand.CommandTimeout = 9000;
			sqlConnection.Open();
			return Conversions.ToLong(sqlCommand.ExecuteScalar());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	private string GetShopCompanyInfo()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			string empty = string.Empty;
			empty = sqlConnection.Database;
			if (Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name").ToString()))
			{
				return empty + ", No Company Name Found";
			}
			return empty + ", " + global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name").ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}
}
