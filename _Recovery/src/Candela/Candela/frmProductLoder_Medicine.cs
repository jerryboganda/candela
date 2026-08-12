using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductLoder_Medicine : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductNumber,
		ProductName,
		Category,
		SubCategory,
		ProductGroup,
		AgeGroup,
		ProductGender,
		PackagingType,
		LifeType,
		ValueAddtionType,
		CalSeason,
		AcquireType,
		PurchaseType,
		Supplier,
		SupplierOpening,
		Comments,
		Price,
		CostPrice,
		BarCode,
		PurConFactor
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSaveProducts")]
	private Button _btnSaveProducts;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("cmbLineItem")]
	private ComboBox _cmbLineItem;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	private NameValueCollection mobjControlList;

	private bool blnWithSizeColor;

	private int purcasefactor;

	private int ErrorLOgCounter;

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

	internal virtual Button btnSaveProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveProducts_Click;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click -= value2;
			}
			_btnSaveProducts = value;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click += value2;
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

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItem_SelectedIndexChanged;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged -= value2;
			}
			_cmbLineItem = value;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged += value2;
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
			_OpenFileDialog1 = value;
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

	public frmProductLoder_Medicine()
	{
		base.Load += frmProductLoder_Medicine_Load;
		base.KeyDown += frmProductLoder_Medicine_KeyDown;
		__ENCAddToList(this);
		blnWithSizeColor = false;
		ErrorLOgCounter = 0;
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
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSaveProducts = new System.Windows.Forms.Button();
		this.btnHelp = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.cmbLineItem = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveProducts);
		System.Windows.Forms.Panel panel = this.Panel3;
		System.Drawing.Point location = new System.Drawing.Point(8, 560);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Drawing.Size size = new System.Drawing.Size(1008, 44);
		panel2.Size = size;
		this.Panel3.TabIndex = 23;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(953, 1);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 41);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSaveProducts;
		location = new System.Drawing.Point(807, 1);
		button3.Location = location;
		this.btnSaveProducts.Name = "btnSaveProducts";
		System.Windows.Forms.Button button4 = this.btnSaveProducts;
		size = new System.Drawing.Size(140, 40);
		button4.Size = size;
		this.btnSaveProducts.TabIndex = 3;
		this.btnSaveProducts.Text = "Save Product >>>";
		this.btnSaveProducts.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button5 = this.btnHelp;
		location = new System.Drawing.Point(416, 7);
		button5.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button6 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button6.Size = size;
		this.btnHelp.TabIndex = 3;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnLoadFile);
		this.Panel1.Controls.Add(this.cmbLineItem);
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(8, 29);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(1008, 39);
		panel4.Size = size;
		this.Panel1.TabIndex = 21;
		System.Windows.Forms.Button button7 = this.btnLoadFile;
		location = new System.Drawing.Point(333, 7);
		button7.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button8 = this.btnLoadFile;
		size = new System.Drawing.Size(80, 23);
		button8.Size = size;
		this.btnLoadFile.TabIndex = 2;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.cmbLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItem;
		location = new System.Drawing.Point(81, 9);
		comboBox.Location = location;
		this.cmbLineItem.Name = "cmbLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItem;
		size = new System.Drawing.Size(232, 21);
		comboBox2.Size = size;
		this.cmbLineItem.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 12);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Line Item";
		this.Label2.AccessibleDescription = "Title";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(4, 2);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(153, 24);
		label4.Size = size;
		this.Label2.TabIndex = 20;
		this.Label2.Tag = "";
		this.Label2.Text = "Product Loader";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		this.Panel2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.Panel panel5 = this.Panel2;
		location = new System.Drawing.Point(8, 74);
		panel5.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel6 = this.Panel2;
		size = new System.Drawing.Size(1008, 482);
		panel6.Size = size;
		this.Panel2.TabIndex = 22;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 31);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 442);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel2);
		this.Name = "frmProductLoder_Medicine";
		this.Text = "Product Loader For Medicine";
		this.Panel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.SortKeys.Clear();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnLoadFile.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnLoadFile.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) != 0)
			{
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Rows[0]["Product Code"] = string.Empty;
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			cmbLineItem.DisplayMember = "Name";
			cmbLineItem.ValueMember = "Line Item ID";
			cmbLineItem.DataSource = dataTable;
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
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		checked
		{
			try
			{
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					return false;
				}
				if (cmbLineItem.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
					cmbLineItem.Focus();
					return false;
				}
				if (grdAllRecords.RootTable.Columns.Count != Enum.GetValues(typeof(EnumGrid)).Length)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidFileFormat"));
					return false;
				}
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
				mdiProgressBar.Minimum = 0;
				mdiProgressBar.Maximum = grdAllRecords.RecordCount;
				int num2 = grdAllRecords.RecordCount - 1;
				int num3 = 1;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					mdiProgressBar.PerformStep();
					if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(num3).Cells[0].Text.Trim())))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + "[  " + grdAllRecords.GetRow(num3).Cells[0].Text.Trim() + " ]");
						return false;
					}
					if (Strings.Len(grdAllRecords.GetRow(num3).Cells[0].Text.Trim()) != num && !flag)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCodeLength") + " [  " + grdAllRecords.GetRow(num3).Cells[0].Text.Trim() + " ]");
						return false;
					}
					num3++;
				}
				mdiProgressBar.Value = 0;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				mdiProgressBar.Value = 0;
			}
		}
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
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						ActivityLog activityLog = new ActivityLog();
						grdAllRecords.RootTable.Groups.Clear();
						long num = 0L;
						string empty = string.Empty;
						mdiProgressBar.Minimum = 0;
						mdiProgressBar.Maximum = grdAllRecords.RecordCount + 1;
						int num2 = Conversions.ToInteger(cmbLineItem.SelectedValue);
						string commandText = " INSERT INTO tblDefProducts (line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor ) VALUES     (@LineItemID, @ProductNumber, @ProductCode, @ProductName,  @CategoryID, @ProductGroupID, @AgeGroupID, @GenderID, @PackagingCodeID , @ProductLifeID, @ValueAdditionID, @CalendarSeasonID, @AcquireTypeID, @PurchaseTypeID, @SupplierID, @TechnicalDetails, 1, 1 , GetDate(), 1 , @AverageCost, @SubCategoryID, 0 , @Pur_Con_factor) select ident_current('tblDefProducts')";
						SqlParameter[] array = new SqlParameter[19]
						{
							SQLHelper.CreateParameter("@LineItemID", SqlDbType.Int, RuntimeHelpers.GetObjectValue(cmbLineItem.SelectedValue)),
							SQLHelper.CreateParameter("@ProductNumber", SqlDbType.VarChar, null),
							SQLHelper.CreateParameter("@ProductCode", SqlDbType.VarChar, null),
							SQLHelper.CreateParameter("@ProductName", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@CategoryID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ProductGroupID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@AgeGroupID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@GenderID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@PackagingCodeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ProductLifeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ValueAdditionID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@CalendarSeasonID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@AcquireTypeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@PurchaseTypeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@SupplierID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@TechnicalDetails", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@AverageCost", SqlDbType.Float, null),
							SQLHelper.CreateParameter("@SubCategoryID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@Pur_Con_factor", SqlDbType.Decimal, null)
						};
						DataRow dataRow = null;
						StringBuilder stringBuilder = new StringBuilder();
						int num3 = 0;
						stringBuilder.AppendLine("Record Number        Product Code");
						int num4 = grdAllRecords.RecordCount - 1;
						int num5 = 1;
						int num9 = default(int);
						int num10 = default(int);
						while (true)
						{
							int num6 = num5;
							int num7 = num4;
							if (num6 > num7)
							{
								break;
							}
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							mdiProgressBar.Increment(1);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[1].Text.Trim(), string.Empty, TextCompare: false) == 0)
							{
								num3++;
								stringBuilder.Append(num5 + 2);
								stringBuilder.Append("\t");
								stringBuilder.Append("\t");
								stringBuilder.Append(grdAllRecords.GetRow(num5).Cells[0].Text + "   Product Name not Given");
								stringBuilder.AppendLine();
							}
							else
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[0].Text, "", TextCompare: false) != 0)
								{
									empty = "Select Product_Code From tblDefProducts Where Product_Code ='" + grdAllRecords.GetRow(num5).Cells[0].Text + "'";
									dataRow = ReturnDataRow(empty, sqlTransaction);
									if (dataRow != null)
									{
										num3++;
										stringBuilder.Append(num5 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num5).Cells[0].Text);
										stringBuilder.AppendLine();
										goto IL_3490;
									}
								}
								empty = " SELECT     tblDefProducts.item_name, tblDefAgeGroups.field_name  FROM         tblDefAgeGroups INNER JOIN  tblDefProducts ON tblDefAgeGroups.age_group_id = tblDefProducts.Age_groups_id Where  tblDefProducts.item_name = '" + grdAllRecords.GetRow(num5).Cells[1].Text.Trim().Replace("'", "''") + "' and tblDefAgeGroups.field_name = '" + grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''") + "'";
								dataRow = ReturnDataRow(empty, sqlTransaction);
								if (dataRow != null)
								{
									num3++;
									stringBuilder.Append(num5 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num5).Cells[1].Text);
									stringBuilder.AppendLine();
								}
								else
								{
									try
									{
										string commandText2 = "select max(convert(int,isnull(Product_code,0))) from tblDefProducts where line_item_id= " + cmbLineItem.SelectedValue.ToString() + "";
										int num8 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null)));
										array[1].Value = num8 + 1;
										array[2].Value = num8 + 1;
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										ProjectData.ClearProjectError();
									}
									string[] array2 = grdAllRecords.GetRow(num5).Cells[1].Text.Split(' ');
									string text = string.Empty;
									if (array2.Length > 1)
									{
										string[] array3 = array2;
										foreach (string text2 in array3)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
											{
												text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + " " + text2.Trim()) : text2.Trim());
											}
										}
										array[3].Value = text;
									}
									else
									{
										array[3].Value = grdAllRecords.GetRow(num5).Cells[1].Text.Trim();
									}
									string text3 = "None";
									if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Inj"))
									{
										text3 = "inj";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Tab"))
									{
										text3 = "Tab";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Cap"))
									{
										text3 = "Cap";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Drop"))
									{
										text3 = "Drop";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Susp"))
									{
										text3 = "Susp";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Syp"))
									{
										text3 = "Syp";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Soln"))
									{
										text3 = "Soln";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Cream"))
									{
										text3 = "Cream";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Lotion"))
									{
										text3 = "Lotion";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Oint"))
									{
										text3 = "Oint";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Powd"))
									{
										text3 = "Powd";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Spray"))
									{
										text3 = "Spray";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Inf"))
									{
										text3 = "Inf";
									}
									else if (grdAllRecords.GetRow(num5).Cells[1].Text.Contains("Suppos"))
									{
										text3 = "Suppos";
									}
									empty = "Select category_id From tblDefCategory Where field_name = N'" + text3 + "'  and line_item_id =" + Conversions.ToString(num2) + "";
									dataRow = ReturnDataRow(empty, sqlTransaction);
									if (dataRow != null)
									{
										array[4].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[4].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[4].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[5].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num5).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[5].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num5).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[5].Value = DBNull.Value;
									}
									string text4 = grdAllRecords.GetRow(num5).Cells[5].Text;
									if ((!grdAllRecords.GetRow(num5).Cells[5].Text.Contains("X") && !grdAllRecords.GetRow(num5).Cells[5].Text.Contains("x")) ? true : false)
									{
										try
										{
											if (text4.Contains("Vial"))
											{
												purcasefactor = Convert.ToInt32(Strings.Replace(text4, "Vial", ""));
											}
											else if (text4.Contains("Amp"))
											{
												purcasefactor = Convert.ToInt32(Strings.Replace(text4, "Amp", ""));
											}
											else if (text4.Contains("'s"))
											{
												purcasefactor = Convert.ToInt32(Strings.Replace(text4, "'s", ""));
											}
											else if (text4.Contains("inj"))
											{
												purcasefactor = Convert.ToInt32(Strings.Replace(text4, "inj", ""));
											}
											else if (text4.Contains("Pre filled Pen"))
											{
												purcasefactor = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(Strings.Replace(text4, "Pre filled Pen", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(text4, "Pre filled Pen", "")))));
											}
											else if (text4.Contains("gm") | text4.Contains("mg") | text4.Contains("Doses") | text4.Contains("oz") | text4.Contains("Liter"))
											{
												purcasefactor = Convert.ToInt32(text4.Replace(text4, "1"));
											}
										}
										catch (Exception ex3)
										{
											ProjectData.SetProjectError(ex3);
											Exception ex4 = ex3;
											WriteError(num5, " Pack Size ", ex4.Message);
											throw ex4;
										}
									}
									if (grdAllRecords.GetRow(num5).Cells[5].Text.Contains("X") | grdAllRecords.GetRow(num5).Cells[5].Text.Contains("ml") | grdAllRecords.GetRow(num5).Cells[5].Text.Contains("x"))
									{
										try
										{
											string[] array4 = text4.Split('x');
											if (array4.Length > 1)
											{
												if (array4[0].Contains("Jar") & array4[1].Contains("'s"))
												{
													num9 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[0], "Jar", Conversions.ToString(1))));
													num10 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[1], "'s", "")));
												}
												else if (array4[0].Contains("Jar") & array4[1].Contains("gm"))
												{
													num9 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[0], "Jar", Conversions.ToString(1))));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], "1")));
												}
												else if (array4[0].Contains("Jar") & array4[1].Contains("mg"))
												{
													num9 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[0], "Jar", Conversions.ToString(1))));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], "1")));
												}
												else if (array4[1].Contains("'s"))
												{
													num9 = Convert.ToInt32(Strings.Trim(array4[0]));
													num10 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[1], "'s", "")));
												}
												else if (array4[0].Contains("ml"))
												{
													num9 = Convert.ToInt32(Strings.Trim(array4[0].Replace(array4[0], Conversions.ToString(1))));
													num10 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[1], "Amp", "")));
												}
												else if (array4[0].Contains("Amp"))
												{
													num9 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[0], "Amp", "")));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[0].Contains("ml"))
												{
													num9 = Convert.ToInt32(Strings.Trim(array4[0].Replace(array4[0], Conversions.ToString(1))));
													num10 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[1], "Vial", "")));
												}
												else if (array4[0].Contains("Vial"))
												{
													num9 = Convert.ToInt32(Strings.Trim(Strings.Replace(array4[0], "Vial", "")));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[0].Contains("Pre filled Pen"))
												{
													num9 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(Strings.Replace(array4[0], "Pre filled Pen", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(array4[0], "Pre filled Pen", "")))));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[0].Contains("Cartridges"))
												{
													num9 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(Strings.Replace(array4[0], "Cartridges", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(array4[0], "Cartridges", "")))));
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[1].Contains("cm"))
												{
													num9 = Convert.ToInt32(array4[0].Trim());
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[1].Contains("gm"))
												{
													num9 = Convert.ToInt32(array4[0].Trim());
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												else if (array4[1].Contains("ml"))
												{
													num9 = Convert.ToInt32(array4[0].Trim());
													num10 = Convert.ToInt32(Strings.Trim(array4[1].Replace(array4[1], Conversions.ToString(1))));
												}
												purcasefactor = num9 * num10;
											}
											else
											{
												purcasefactor = Convert.ToInt32(text4.Replace(text4, Conversions.ToString(1)));
											}
										}
										catch (Exception ex5)
										{
											ProjectData.SetProjectError(ex5);
											Exception ex6 = ex5;
											WriteError(num5, " Pack Size ", ex6.Message);
											throw ex6;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[5].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[6].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[6].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[6].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[6].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[7].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num5).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[7].Value), ", N'"), grdAllRecords.GetRow(num5).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[5].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[7].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[7].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[7].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[8].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num5).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[8].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num5).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[8].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[8].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[8].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[9].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num5).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[8].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num5).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[8].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[9].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[9].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[9].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[10].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num5).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[10].Value), ",  N'"), grdAllRecords.GetRow(num5).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
										array[10].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[10].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[10].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[11].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num5).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[11].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[11].Value), ", N'"), grdAllRecords.GetRow(num5).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[11].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[11].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num5).Cells[11].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[12].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[12].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[12].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num5).Cells[12].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[13].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[13].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[13].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + grdAllRecords.GetRow(num5).Cells[13].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[14].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num5).Cells[13].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num5).Cells[13].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num5).Cells[13].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num5).Cells[13].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[14].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												double num11 = 0.0;
												try
												{
													num11 = double.Parse(grdAllRecords.GetRow(num5).Cells[14].Text.Trim());
												}
												catch (Exception ex7)
												{
													ProjectData.SetProjectError(ex7);
													Exception ex8 = ex7;
													num11 = 0.0;
													ProjectData.ClearProjectError();
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id ) values ('", array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num11), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "), " Select Ident_current('tblSupplierClosingBalance')"));
												long num12 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblSupplierClosingBalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(num12), " , '"), array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num11), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "));
												activityLog.TableName = "tblSupplierClosingBalance";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '", array[14].Value), "')"));
												if (new DAL.DALReports().GetDataTable(empty, sqlTransaction).Rows.Count == 1)
												{
													empty = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID);
													dataRow = new DAL.DALReports().ReturnDataRow(empty, sqlTransaction);
													int num13 = 0;
													num13 = ((dataRow == null) ? 1 : ((int)Math.Round(Conversion.Val(dataRow[0].ToString()) + 1.0)));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblSupplierInvoice (invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values ('ClosingInv','" + CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd"), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num11), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), num13), "','0') "), " Select Ident_current('tblSupplierInvoice')"));
													num12 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierInvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values (" + Conversions.ToString(num12), ", 'ClosingInv','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num11), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), num13), "','0') "));
													activityLog.TableName = "tblSupplierInvoice";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												}
											}
										}
									}
									else
									{
										array[14].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num5).Cells[15].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[15].Value = grdAllRecords.GetRow(num5).Cells[15].Text.Trim();
									}
									else
									{
										array[15].Value = DBNull.Value;
									}
									if (Conversion.Val(grdAllRecords.GetRow(num5).Cells[17].Text.Trim()) != 0.0)
									{
										array[16].Value = Conversion.Val(grdAllRecords.GetRow(num5).Cells[17].Text.Trim()) / (double)purcasefactor;
									}
									else
									{
										array[16].Value = 0.0;
									}
									try
									{
										array[18].Value = purcasefactor;
									}
									catch (Exception ex9)
									{
										ProjectData.SetProjectError(ex9);
										Exception ex10 = ex9;
										array[18].Value = 0;
										ProjectData.ClearProjectError();
									}
									int num14 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, array)));
									string sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO tblDefProducts (Product_id, line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor ) VALUES     (" + Conversions.ToString(num14), " ,"), array[0].Value), " ,'"), array[1].Value), "','"), array[2].Value), "',"), " N'"), array[3].Value.ToString().Replace("'", "''")), "',"), Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","), Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","), Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), " , "), Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), " ,"), Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","), Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ", "), Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), " ,"), Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), " ,"), Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ", "), Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), " ,"), Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","), Interaction.IIf(array[15].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" N'", array[15].Value), "'"))), ", "), " 1, 1 , GetDate(), 1 ,"), Interaction.IIf(array[16].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[16].Value))), ","), Interaction.IIf(array[17].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[17].Value))), " , "), " 0 , "), Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ")"));
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = sQL;
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									proDefineDefaultSizeColor(num14, sqlTransaction, Conversion.Val(grdAllRecords.GetRow(num5).Cells[16].Text) / (double)purcasefactor, grdAllRecords.GetRow(num5).Cells[18].Text);
								}
							}
							goto IL_3490;
							IL_3490:
							num5++;
						}
						sqlTransaction.Commit();
						ModUtlGlobalFunctions.AddSupplierListToHashTable();
						ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
						ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
						ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
						ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
						ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
						ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
						ModUtlGlobalFunctions.AddCategoryListToHashTable();
						ModUtlGlobalFunctions.AddProductGroupListToHashTable();
						ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
						ModUtlGlobalFunctions.AddProductListToHashTable();
						ModUtlGlobalFunctions.AddSKUListToHashTable();
						mdiProgressBar.Value = 0;
						ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
						StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../Medicine Loader Log File.txt");
						try
						{
							streamWriter.Write(stringBuilder.ToString());
							streamWriter.Flush();
							streamWriter.Close();
							if (num3 > 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num3) + " products not saved\r\nyou can check log file '" + Application.StartupPath + "\\Medicine Loader Log File.txt' in candela installation folder");
							}
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							streamWriter.Close();
							ProjectData.ClearProjectError();
						}
					}
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				sqlTransaction.Rollback();
				if (!ex14.Message.Equals("Input string was not in a correct format."))
				{
					throw ex14;
				}
				Console.WriteLine(ex14.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				mdiProgressBar.Value = 0;
				sqlConnection.Close();
				Cursor = Cursors.Default;
				if (ErrorLOgCounter > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("There is error in file, you can check Error log file '" + Application.StartupPath + "\\Medicine Loader Error Log File.txt'");
				}
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void WriteError(int RecordNo, string ErrorReason, string ExceptionText = "")
	{
		StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../Medicine Loader Error Log File.txt");
		checked
		{
			try
			{
				streamWriter.Write("Record Number : " + Conversions.ToString(RecordNo + 1) + "\r\nError in : " + ErrorReason + "\r\nError Reason  : Wrong data input. ");
				ErrorLOgCounter++;
				streamWriter.Flush();
				streamWriter.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				streamWriter.Close();
				ProjectData.ClearProjectError();
			}
		}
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

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"";
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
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

	public bool funIsSpecialcharacter(string strProduct)
	{
		int num = Strings.Len(strProduct);
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string left = Strings.Mid(strProduct, num2, 1);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "!", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "@", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "#", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "$", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "+", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "-", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "%", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "^", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "&", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "(", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ";", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ",", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "`", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "{", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "}", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ")", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "_", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "=", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "[", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "~", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "]", TextCompare: false) == 0))
			{
				return true;
			}
			num2 = checked(num2 + 1);
		}
		bool result = default(bool);
		return result;
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void proDefineDefaultSizeColor(int id, SqlTransaction trans, double Price, string BarCode)
	{
		try
		{
			long num = id;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT combinition_id, readonly, field_name, line_item_id From tblDefCombinitions WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = ", cmbLineItem.SelectedValue), ")"));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num2 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num2 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, readonly, field_name From tblDefSizes WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = ", cmbLineItem.SelectedValue), ")"));
			dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num3 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num3 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = "SELECT isnull(Average_cost,0) as CostPrice  FROM tblDefProducts Where Product_id = " + Conversions.ToString(num) + "";
			dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			double num4 = default(double);
			if (dataTable.Rows.Count != 0)
			{
				num4 = Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			strSql = "INSERT INTO tblProductItem (product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode) VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num4) + ", '" + BarCode + "') select ident_current('tblProductItem')";
			long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
			strSql = "INSERT INTO tblProductItem (Product_Item_ID, product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode)  VALUES (" + Conversions.ToString(num5) + ",  " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num4) + ", '" + BarCode + "') select ident_current('tblProductItem') ";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblProductItem";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = strSql;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			int num6 = funDefineDefaultPrice(checked((int)num5), Price, trans);
			strSql = " if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductCombinitions'))  begin  ALTER TABLE tblConflictPrevention    DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductCombinitions  End  if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductSizes'))   begin  ALTER TABLE tblConflictPrevention   DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductSizes  End ";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			strSql = "INSERT INTO [tblConflictPrevention]  ([product_size_id],[Product_combinition_id] ,[product_price_id] ,[product_item_id])  VALUES (" + Conversions.ToString(num3) + "," + Conversions.ToString(num2) + "," + Conversions.ToString(num6) + "," + Conversions.ToString(num5) + ") ";
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				strSql = "INSERT INTO tblDefProductInvLevelNBlock(shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num5) + ") select ident_current('tblDefProductInvLevelNBlock')";
				long num7 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				strSql = "INSERT INTO tblDefProductInvLevelNBlock(product_inventory_id, shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(num7) + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num5) + ") ";
				activityLog.TableName = "tblDefProductInvLevelNBlock";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				UtilityDAL.BuildSQLLog(activityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private int funDefineDefaultPrice(int itemID, double dblPrice, SqlTransaction trans)
	{
		try
		{
			string commandText = "Insert into tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate()) Select Ident_Current('tblDefProductPrice')";
			long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "Insert into tblDefProductPrice (product_price_id, Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate())";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblDefProductPrice";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			return checked((int)num);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		blnWithSizeColor = false;
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
		{
			proReadExcelFile();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Columns sequence for product loader file");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("1.  Product Number       2.   Product Name            3.  Category");
		stringBuilder.AppendLine("4.  Sub Category            5.  Product Group(Therapeutic Group) 6.  Product Variable 1(Pack Size)");
		stringBuilder.AppendLine("7.  Product Variable 4(Company)    8.   Product Variable 2(Contents)     9.  Product Variable 3");
		stringBuilder.AppendLine("10. Product Variable 5   11. Cal Season                12. Acquire Type");
		stringBuilder.AppendLine("13. Purchase Type        14. Supplier                     15. Supplier Opening");
		stringBuilder.AppendLine("16. Comments                17. Price                         18. Cost Price");
		stringBuilder.AppendLine("19. Barcode                   20. Purchase Conversoin Factor");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("Note: There should be 1 empty row after columns header");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnSaveProducts_Click(object sender, EventArgs e)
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

	private void frmProductLoder_Medicine_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductLoder_Medicine_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
