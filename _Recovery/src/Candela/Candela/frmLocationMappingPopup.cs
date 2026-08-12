using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLocationMappingPopup : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("ddRacks")]
	private ComboBox _ddRacks;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private DataTable dtRacks;

	public int ChangeFlag;

	public string updatedLocations;

	public string HChanges;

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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual ComboBox ddRacks
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddRacks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddRacks = value;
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

	public string ShopID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string ProductID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string RackID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string ItemName
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string ProductCode
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public frmLocationMappingPopup()
	{
		base.Load += frmLocationMappingPopup_Load;
		base.KeyDown += frmLocationMappingPopup_KeyDown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmLocationMappingPopup));
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.ddRacks = new System.Windows.Forms.ComboBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(4, 89);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(425, 297);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 23;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.ddRacks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddRacks.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddRacks;
		location = new System.Drawing.Point(12, 45);
		comboBox.Location = location;
		this.ddRacks.Name = "ddRacks";
		System.Windows.Forms.ComboBox comboBox2 = this.ddRacks;
		size = new System.Drawing.Size(341, 21);
		comboBox2.Size = size;
		this.ddRacks.TabIndex = 24;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(359, 45);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(40, 23);
		button2.Size = size;
		this.Button1.TabIndex = 25;
		this.Button1.Text = "+";
		this.ToolTip1.SetToolTip(this.Button1, "Add Location");
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(169, 398);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(94, 33);
		button4.Size = size;
		this.Button2.TabIndex = 26;
		this.Button2.Text = "Update";
		this.ToolTip1.SetToolTip(this.Button2, "Update Location(s)");
		this.Button2.UseVisualStyleBackColor = true;
		this.AcceptButton = this.Button1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(430, 443);
		this.ClientSize = size;
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.ddRacks);
		this.Controls.Add(this.grdAllRecords);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmLocationMappingPopup";
		this.Text = "frmLocationMappingPopup";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns["LocationID"].Visible = false;
		grdAllRecords.RootTable.Columns["Rack_name"].Width = 300;
		grdAllRecords.RootTable.Columns["Delete"].Selectable = true;
		grdAllRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdAllRecords.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		grdAllRecords.RootTable.Columns["Delete"].ButtonText = "Delete";
		grdAllRecords.EmptyRows = false;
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
			DataTable all = new LocationMappingDal().GetAll(ShopID);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "");
			ddRacks.DataSource = filterDataFromDataTable;
			ddRacks.DisplayMember = "Rack_name";
			ddRacks.ValueMember = "LocationID";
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

	private void frmLocationMappingPopup_Load(object sender, EventArgs e)
	{
		try
		{
			Text = ItemName + " - " + ProductCode;
			dtRacks = new LocationMappingDal().GetProductLocations(ShopID, ProductID, RackID);
			grdAllRecords.UpdateData();
			DataColumn column = new DataColumn("Delete", typeof(string));
			dtRacks.Columns.Add(column);
			int count = dtRacks.Rows.Count;
			double num = Math.Round(0.0, global::Utility.Utility.gintQtyRound);
			dtRacks.Columns[1].Caption = "Location Name";
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dtRacks;
			grdAllRecords.RetrieveStructure();
			FillCombos();
			ddRacks.Select();
			if (ddRacks.Items.Count < 1)
			{
				Button1.Enabled = false;
				Button2.Enabled = false;
			}
			ApplyGridSettings();
			ChangeFlag = 0;
			MyProject.Forms.frmLocationMapping.ChangeFlag = ChangeFlag;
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
		DataRow[] array = dtRacks.Select("Rack_name='" + ddRacks.Text + "'");
		checked
		{
			if (array.Length == 0)
			{
				dtRacks.Rows.Add();
				dtRacks.Rows[dtRacks.Rows.Count - 1]["Rack_name"] = ddRacks.Text;
				dtRacks.Rows[dtRacks.Rows.Count - 1]["LocationID"] = ddRacks.SelectedValue.ToString();
				grdAllRecords.Update();
				grdAllRecords.Refetch();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dtRacks;
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateLocation"));
			}
			ChangeFlag = 0;
			MyProject.Forms.frmLocationMapping.ChangeFlag = ChangeFlag;
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		grdAllRecords.AllowDelete = InheritableBoolean.True;
		if (grdAllRecords.RecordCount == 1)
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.Rows.Clear();
			grdAllRecords.DataSource = dataTable;
			return;
		}
		grdAllRecords.Delete();
		grdAllRecords.Update();
		grdAllRecords.Refetch();
		DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
		dataTable2.AcceptChanges();
		grdAllRecords.DataSource = dataTable2;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		string text = null;
		string text2 = null;
		checked
		{
			int num = dtRacks.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (num2 == dtRacks.Rows.Count - 1)
				{
					text += dtRacks.Rows[num2]["LocationID"].ToString();
					text2 += dtRacks.Rows[num2]["Rack_name"].ToString();
				}
				else
				{
					text += dtRacks.Rows[num2]["LocationID"].ToString();
					text2 += dtRacks.Rows[num2]["Rack_name"].ToString();
					text += ",";
					text2 += ",";
				}
				num2++;
			}
			if (Operators.CompareString(text, null, TextCompare: false) == 0)
			{
				text = "D";
				text2 = "Empty";
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (Operators.CompareString(openForm.Name, "frmLocationMapping", TextCompare: false) == 0)
				{
					MyProject.Forms.frmLocationMapping.updatedLocations = text;
					MyProject.Forms.frmLocationMapping.DisplayUpdates = text2;
				}
				else if (Operators.CompareString(openForm.Name, "frmPhysicalAuditSession", TextCompare: false) == 0)
				{
					updatedLocations = text2;
					HChanges = text;
					ChangeFlag = 1;
				}
			}
			ChangeFlag = 1;
			MyProject.Forms.frmLocationMapping.ChangeFlag = ChangeFlag;
			Close();
		}
	}

	private void frmLocationMappingPopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.Return))
			{
				if (Button1.Enabled)
				{
					Button1.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
}
