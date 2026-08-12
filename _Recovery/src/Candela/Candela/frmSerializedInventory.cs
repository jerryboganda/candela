using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
public class frmSerializedInventory : Form, IGeneral
{
	public enum EnumGrid
	{
		SerializedItemID,
		SerialNumber,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdSerialzedInventory")]
	private GridEX _grdSerialzedInventory;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private int _ShopID;

	private int _BatchNo;

	private int _ProductItemID;

	private string _MainProduct;

	private int _GRNQty;

	private List<SerializedInventory> objSerials;

	private string strDeletedRecords;

	internal virtual GridEX grdSerialzedInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSerialzedInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionCancelEventHandler value2 = grdSerialzedInventory_DeletingRecord;
			CancelEventHandler value3 = grdSerialzedInventory_AddingRecord;
			ColumnActionEventHandler value4 = grdSerialzedInventory_ColumnButtonClick;
			if (_grdSerialzedInventory != null)
			{
				_grdSerialzedInventory.DeletingRecord -= value2;
				_grdSerialzedInventory.AddingRecord -= value3;
				_grdSerialzedInventory.ColumnButtonClick -= value4;
			}
			_grdSerialzedInventory = value;
			if (_grdSerialzedInventory != null)
			{
				_grdSerialzedInventory.DeletingRecord += value2;
				_grdSerialzedInventory.AddingRecord += value3;
				_grdSerialzedInventory.ColumnButtonClick += value4;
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

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			if (value == 0)
			{
				throw new Exception("Shop ID can't be Zero");
			}
			_ShopID = value;
		}
	}

	public int BatchNo
	{
		get
		{
			return _BatchNo;
		}
		set
		{
			if (value == 0)
			{
				throw new Exception("Batch No can't be Zero");
			}
			_BatchNo = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			if (value == 0)
			{
				throw new Exception("Product Item ID can't be Zero");
			}
			_ProductItemID = value;
		}
	}

	public string MainProduct
	{
		get
		{
			return _MainProduct;
		}
		set
		{
			_MainProduct = value;
		}
	}

	public int GRNQty
	{
		get
		{
			return _GRNQty;
		}
		set
		{
			if (value == 0)
			{
				throw new Exception("GRN Qty can't be Zero");
			}
			_GRNQty = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSerializedInventory));
		this.grdSerialzedInventory = new Janus.Windows.GridEX.GridEX();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.grdSerialzedInventory).BeginInit();
		this.SuspendLayout();
		this.grdSerialzedInventory.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSerialzedInventory.AllowColumnDrag = false;
		this.grdSerialzedInventory.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSerialzedInventory.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSerialzedInventory.AlternatingColors = true;
		this.grdSerialzedInventory.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdSerialzedInventory_DesignTimeLayout.LayoutString");
		this.grdSerialzedInventory.DesignTimeLayout = gridEXLayout;
		this.grdSerialzedInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSerialzedInventory.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdSerialzedInventory;
		System.Drawing.Point location = new System.Drawing.Point(12, 80);
		gridEX.Location = location;
		this.grdSerialzedInventory.Name = "grdSerialzedInventory";
		this.grdSerialzedInventory.NewRowEnterKeyBehavior = Janus.Windows.GridEX.NewRowEnterKeyBehavior.AddRowAndStayInCurrentCell;
		this.grdSerialzedInventory.RecordNavigator = true;
		this.grdSerialzedInventory.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdSerialzedInventory;
		System.Drawing.Size size = new System.Drawing.Size(610, 233);
		gridEX2.Size = size;
		this.grdSerialzedInventory.TabIndex = 0;
		this.grdSerialzedInventory.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(573, 319);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 8;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(519, 319);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 7;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(133, 24);
		label2.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Main Product";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(12, 322);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(283, 40);
		label4.Size = size;
		this.Label2.TabIndex = 11;
		this.Label2.Text = "you have enetered more qty than \r\nmentioned in GRN against this product\r\n";
		this.Label2.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		size = new System.Drawing.Size(634, 365);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.grdSerialzedInventory);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		size = new System.Drawing.Size(650, 404);
		this.MaximumSize = size;
		size = new System.Drawing.Size(650, 404);
		this.MinimumSize = size;
		this.Name = "frmSerializedInventory";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Serialized Inventory";
		((System.ComponentModel.ISupportInitialize)this.grdSerialzedInventory).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmSerializedInventory()
	{
		base.Load += frmSerializedInventory_Load;
		base.KeyDown += frmSerializedInventory_KeyDown;
		__ENCAddToList(this);
		strDeletedRecords = string.Empty;
		InitializeComponent();
	}

	public frmSerializedInventory(int ShopID, int BatchNO, int ProductItemID, string MainProduct)
		: this()
	{
		_ShopID = ShopID;
		_BatchNo = BatchNO;
		_ProductItemID = ProductItemID;
		_MainProduct = MainProduct;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdSerialzedInventory.AutoSizeColumns();
			grdSerialzedInventory.TotalRow = InheritableBoolean.False;
			grdSerialzedInventory.RootTable.Columns[0].Visible = false;
			grdSerialzedInventory.RootTable.Columns[1].Width = 250;
			grdSerialzedInventory.RootTable.Columns[0].FormatString = string.Empty;
			grdSerialzedInventory.RootTable.Columns[2].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdSerialzedInventory.RootTable.Columns[2].ButtonStyle = ButtonStyle.ButtonCell;
			grdSerialzedInventory.RootTable.Columns[2].Width = 100;
			grdSerialzedInventory.RootTable.Columns[2].Visible = true;
			grdSerialzedInventory.RootTable.Columns[2].ButtonText = "Delete";
			grdSerialzedInventory.FilterMode = FilterMode.Automatic;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
		try
		{
			DataTable changes = ((DataTable)grdSerialzedInventory.DataSource).GetChanges(DataRowState.Added);
			objSerials = new List<SerializedInventory>();
			if (changes == null)
			{
				return;
			}
			foreach (DataRow row in changes.Rows)
			{
				SerializedInventory serializedInventory = new SerializedInventory();
				serializedInventory.ProductItemID = ProductItemID;
				serializedInventory.ShopID = ShopID;
				serializedInventory.BatchNo = Conversions.ToString(BatchNo);
				serializedInventory.SerialNumber = Conversions.ToString(row[1]);
				serializedInventory.Stock = 1;
				serializedInventory.ActivityLog = new ActivityLog();
				serializedInventory.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				serializedInventory.ActivityLog.LogGroup = "Purchase";
				serializedInventory.ActivityLog.ScreenTitle = Text;
				serializedInventory.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				objSerials.Add(serializedInventory);
			}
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
		try
		{
			grdSerialzedInventory.DataSource = new GRNDAL().GetSerializedInventory(ShopID, BatchNo, ProductItemID);
			grdSerialzedInventory.RetrieveStructure();
			ApplyGridSettings();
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			DataTable changes = ((DataTable)grdSerialzedInventory.DataSource).GetChanges(DataRowState.Added);
			if ((changes == null) & (strDeletedRecords.Length == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No changes found.");
				return false;
			}
			FillModel();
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
			strDeletedRecords = string.Empty;
			objSerials = null;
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					new GRNDAL().AddSerializedInventory(objSerials, strDeletedRecords, ShopID, BatchNo, ModUtlVariables.gObjUserInfo.UserID);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
					strDeletedRecords = string.Empty;
					GetAllRecords();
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
			objSerials = null;
		}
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

	private void grdSerialzedInventory_AddingRecord(object sender, CancelEventArgs e)
	{
		try
		{
			grdSerialzedInventory.RemoveFilters();
			if (grdSerialzedInventory.RecordCount >= GRNQty)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You have entered required serial numbers.");
				e.Cancel = true;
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
			if (grdSerialzedInventory.RecordCount >= GRNQty)
			{
				SendKeys.Send("{ESC}");
			}
		}
	}

	private void grdSerialzedInventory_DeletingRecord(object sender, RowActionCancelEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[0].Text, "", TextCompare: false) != 0)
			{
				if (strDeletedRecords.Length == 0)
				{
					strDeletedRecords = e.Row.Cells[0].Text;
				}
				else
				{
					strDeletedRecords = strDeletedRecords + "," + e.Row.Cells[0].Text;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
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
		try
		{
			DataTable changes = ((DataTable)grdSerialzedInventory.DataSource).GetChanges(DataRowState.Added);
			if ((strDeletedRecords.Length > 0) | (changes != null))
			{
				btnSave.PerformClick();
			}
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSerializedInventory_Load(object sender, EventArgs e)
	{
		try
		{
			Label1.Text = MainProduct;
			Label1.Font = new Font(FontFamily.GenericSansSerif, 75.25f, FontStyle.Bold, GraphicsUnit.Document);
			Label2.Font = new Font(FontFamily.GenericSansSerif, 40f, FontStyle.Bold, GraphicsUnit.Document);
			GetAllRecords();
			if (grdSerialzedInventory.RecordCount > GRNQty)
			{
				Label2.Visible = true;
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

	private void frmSerializedInventory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				btnExit.PerformClick();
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

	private void grdSerialzedInventory_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (grdSerialzedInventory.GetRow().RowType != RowType.Record)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSerialzedInventory.GetValue(0).ToString(), "", TextCompare: false) == 0)
			{
				grdSerialzedInventory.GetRow().Delete();
				grdSerialzedInventory.RemoveFilters();
				return;
			}
			if (strDeletedRecords.Length == 0)
			{
				strDeletedRecords = grdSerialzedInventory.GetValue(0).ToString();
			}
			else
			{
				strDeletedRecords = strDeletedRecords + "," + grdSerialzedInventory.GetValue(0).ToString();
			}
			grdSerialzedInventory.GetRow().Delete();
			grdSerialzedInventory.RemoveFilters();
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
