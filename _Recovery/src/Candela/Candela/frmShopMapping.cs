using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopMapping : Form
{
	public enum EnumGridHelp
	{
		ShopName,
		ShopId,
		SAPShopCode,
		SAPWarehouse,
		SAPCostCenter
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("txtAcName")]
	private TextBox _txtAcName;

	[AccessedThroughProperty("txtAcCode")]
	private TextBox _txtAcCode;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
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
			EventHandler value2 = grdHelp_SelectionChanged;
			KeyEventHandler value3 = grdHelp_KeyUp;
			EventHandler value4 = grdHelp_DoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged -= value2;
				_grdHelp.KeyUp -= value3;
				_grdHelp.DoubleClick -= value4;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged += value2;
				_grdHelp.KeyUp += value3;
				_grdHelp.DoubleClick += value4;
			}
		}
	}

	internal virtual TextBox txtAcName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAcName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProductName_KeyDown;
			KeyEventHandler value3 = txtAcName_KeyUp;
			if (_txtAcName != null)
			{
				_txtAcName.KeyDown -= value2;
				_txtAcName.KeyUp -= value3;
			}
			_txtAcName = value;
			if (_txtAcName != null)
			{
				_txtAcName.KeyDown += value2;
				_txtAcName.KeyUp += value3;
			}
		}
	}

	internal virtual TextBox txtAcCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAcCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAcCode_KeyUp;
			KeyEventHandler value3 = txtProductCode_KeyDown;
			if (_txtAcCode != null)
			{
				_txtAcCode.KeyUp -= value2;
				_txtAcCode.KeyDown -= value3;
			}
			_txtAcCode = value;
			if (_txtAcCode != null)
			{
				_txtAcCode.KeyUp += value2;
				_txtAcCode.KeyDown += value3;
			}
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.txtAcName = new System.Windows.Forms.TextBox();
		this.txtAcCode = new System.Windows.Forms.TextBox();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(830, 501);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.btnCancel);
		this.TabPage1.Controls.Add(this.btnSave);
		this.TabPage1.Controls.Add(this.txtAcName);
		this.TabPage1.Controls.Add(this.txtAcCode);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(822, 475);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Shop Mapping";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(692, 421);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancel.TabIndex = 9;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(626, 421);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 6;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtAcName;
		location = new System.Drawing.Point(161, 11);
		textBox.Location = location;
		this.txtAcName.MaxLength = 50;
		this.txtAcName.Name = "txtAcName";
		System.Windows.Forms.TextBox textBox2 = this.txtAcName;
		size = new System.Drawing.Size(246, 20);
		textBox2.Size = size;
		this.txtAcName.TabIndex = 1;
		this.txtAcName.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtAcCode;
		location = new System.Drawing.Point(4, 11);
		textBox3.Location = location;
		this.txtAcCode.MaxLength = 20;
		this.txtAcCode.Name = "txtAcCode";
		System.Windows.Forms.TextBox textBox4 = this.txtAcCode;
		size = new System.Drawing.Size(148, 20);
		textBox4.Size = size;
		this.txtAcCode.TabIndex = 0;
		this.txtAcCode.Visible = false;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EmptyRows = true;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 37);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(799, 378);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(830, 501);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopMapping";
		this.Text = "Shop Mapping";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdHelp.AutomaticSort = false;
			grdHelp.AllowEdit = InheritableBoolean.True;
			GridEXTable rootTable = grdHelp.RootTable;
			rootTable.Columns[0].Visible = true;
			rootTable.Columns[1].Visible = false;
			rootTable.Columns[2].Visible = true;
			rootTable.Columns[3].Visible = true;
			rootTable.Columns[4].Visible = true;
			rootTable.Columns[0].EditType = EditType.NoEdit;
			rootTable.Columns[2].EditType = EditType.TextBox;
			rootTable.Columns[3].EditType = EditType.TextBox;
			rootTable.Columns[4].EditType = EditType.TextBox;
			rootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[0].Width = 170;
			rootTable.Columns[2].Width = 170;
			rootTable.Columns[3].Width = 170;
			rootTable.Columns[4].Width = 170;
			rootTable.Columns[0].FormatString = "";
			rootTable.Columns[2].FormatString = "";
			rootTable.Columns[3].FormatString = "";
			rootTable.Columns[4].FormatString = "";
			rootTable.RowHeight = 20;
			rootTable = null;
			grdHelp.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public frmShopMapping()
	{
		base.KeyDown += frmShopMapping_KeyDown;
		base.Load += frmProductCodeHelp_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	private void frmShopMapping_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductCodeHelp_Load(object sender, EventArgs e)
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
		grdHelp.TotalRow = InheritableBoolean.False;
		txtAcCode.Text = "";
		txtAcName.Text = "";
		grdHelp.DataSource = null;
		grdHelp.ClearStructure();
		grdHelp.Refresh();
		DataTable dataTable = new DataTable();
		dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		DataView dataView = new DataView(filterDataFromDataTable.ToTable(false, "Shop Name", "Shop Id"));
		dataView.Table.Rows.RemoveAt(0);
		dataView.Table.Columns.Add("SAP Shop Code", typeof(string));
		dataView.Table.Columns.Add("SAP Warehouse", typeof(string));
		dataView.Table.Columns.Add("SAP Cost Center", typeof(string));
		foreach (DataRowView item in dataView)
		{
			int num = Conversions.ToInteger(item["Shop Id"]);
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(num, "SAPShopCode");
			string shopConfigurationValue2 = ShopDAL.GetShopConfigurationValue(num, "SAPWarehouse");
			string shopConfigurationValue3 = ShopDAL.GetShopConfigurationValue(num, "SAPCostCenter");
			item["SAP Shop Code"] = shopConfigurationValue;
			item["SAP Warehouse"] = shopConfigurationValue2;
			item["SAP Cost Center"] = shopConfigurationValue3;
		}
		grdHelp.DataSource = dataView.ToTable();
		grdHelp.RetrieveStructure();
		ApplyGridSettings();
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void txtProductName_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void txtAcCode_KeyUp(object sender, KeyEventArgs e)
	{
	}

	private void txtAcName_KeyUp(object sender, KeyEventArgs e)
	{
	}

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.RowCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		GridEXRow[] rows = grdHelp.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			int shopID = Conversions.ToInteger(gridEXRow.Cells["Shop Id"].Value);
			object objectValue = RuntimeHelpers.GetObjectValue(gridEXRow.Cells["SAP Shop Code"].Value);
			string text = ((objectValue != DBNull.Value) ? Conversions.ToString(objectValue) : string.Empty);
			object objectValue2 = RuntimeHelpers.GetObjectValue(gridEXRow.Cells["SAP Warehouse"].Value);
			string text2 = ((objectValue2 != DBNull.Value) ? Conversions.ToString(objectValue2) : string.Empty);
			object objectValue3 = RuntimeHelpers.GetObjectValue(gridEXRow.Cells["SAP Cost Center"].Value);
			string text3 = ((objectValue3 != DBNull.Value) ? Conversions.ToString(objectValue3) : string.Empty);
			if (CheckConfigExists(sqlConnection, shopID, "SAPShopCode"))
			{
				UpdateConfig(sqlConnection, shopID, "SAPShopCode", text);
			}
			else if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text))
			{
				int configNo = 77;
				InsertConfig(sqlConnection, shopID, "SAPShopCode", text, configNo);
			}
			if (CheckConfigExists(sqlConnection, shopID, "SAPWarehouse"))
			{
				UpdateConfig(sqlConnection, shopID, "SAPWarehouse", text2);
			}
			else if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text2))
			{
				int configNo = 78;
				InsertConfig(sqlConnection, shopID, "SAPWarehouse", text2, configNo);
			}
			if (CheckConfigExists(sqlConnection, shopID, "SAPCostCenter"))
			{
				UpdateConfig(sqlConnection, shopID, "SAPCostCenter", text3);
			}
			else if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text3))
			{
				int configNo = 79;
				InsertConfig(sqlConnection, shopID, "SAPCostCenter", text3, configNo);
			}
		}
		sqlConnection.Close();
		ModUtlGlobalFunctions.ShowInformationMessage("Shop configuration saved successfully.");
		Close();
	}

	private bool CheckConfigExists(SqlConnection connection, int shopID, string configName)
	{
		string cmdText = "SELECT COUNT(*) FROM tblShopConfiguration WHERE Shop_ID = @ShopID AND Config_Name = @ConfigName";
		using SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
		sqlCommand.Parameters.AddWithValue("@ShopID", shopID);
		sqlCommand.Parameters.AddWithValue("@ConfigName", configName);
		return Conversions.ToInteger(sqlCommand.ExecuteScalar()) > 0;
	}

	private void UpdateConfig(SqlConnection connection, int shopID, string configName, string configValue)
	{
		SqlTransaction sqlTransaction = connection.BeginTransaction();
		ActivityLog activityLog = new ActivityLog();
		string text = "UPDATE tblShopConfiguration SET Config_Value = '" + configValue + "' WHERE Shop_ID = " + Conversions.ToString(shopID) + " AND Config_Name = '" + configName + "'";
		using (SqlCommand sqlCommand = new SqlCommand(text, connection, sqlTransaction))
		{
			sqlCommand.Parameters.AddWithValue("@ShopID", shopID);
			sqlCommand.Parameters.AddWithValue("@ConfigName", configName);
			sqlCommand.Parameters.AddWithValue("@ConfigValue", configValue);
			sqlCommand.ExecuteNonQuery();
		}
		activityLog.SQLType = "Update";
		activityLog.TableName = "tblShopConfiguration";
		activityLog.SQL = text;
		activityLog.ShopID = shopID;
		UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
		sqlTransaction.Commit();
	}

	private void InsertConfig(SqlConnection connection, int shopID, string configName, string configValue, int configNo)
	{
		ActivityLog activityLog = new ActivityLog();
		SqlTransaction sqlTransaction = connection.BeginTransaction();
		string text = "INSERT INTO tblShopConfiguration (config_no, shop_id, Config_Name, Config_Value) VALUES (" + Conversions.ToString(configNo) + ", " + Conversions.ToString(shopID) + ", '" + configName + "', '" + configValue + "' )";
		using (SqlCommand sqlCommand = new SqlCommand(text, connection, sqlTransaction))
		{
			sqlCommand.Parameters.AddWithValue("@ShopID", shopID);
			sqlCommand.Parameters.AddWithValue("@ConfigName", configName);
			sqlCommand.Parameters.AddWithValue("@ConfigValue", configValue);
			sqlCommand.Parameters.AddWithValue("@ConfigNo", configNo);
			sqlCommand.ExecuteNonQuery();
		}
		activityLog.SQLType = "INSERT";
		activityLog.TableName = "tblShopConfiguration";
		activityLog.SQL = text;
		activityLog.ShopID = shopID;
		UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
		sqlTransaction.Commit();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}
}
