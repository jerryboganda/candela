using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductCombosHelp : Form
{
	private enum EnumGridHelp_ForCategory
	{
		CategoryID,
		LineItemID,
		CategoryName,
		CategoryCode,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForSubCategory
	{
		SubCategoryID,
		CategoryID,
		SubCategoryName,
		SubCategoryCode,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForCalSeason
	{
		CalendarSeasonID,
		CalendarSeasonName,
		CalendarSeasonCode,
		StartSeason,
		EndSeason,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForGroup
	{
		ProductGroupID,
		LineItemID,
		ProductGroupName,
		ProductGroupCode,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForProdVariable1
	{
		ProductVariable1ID,
		LineItemID,
		Name,
		Code,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForProdVariable2
	{
		ProductVariable2ID,
		LineItemID,
		Name,
		Code,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForProdVariable3_4_5
	{
		ProductVariable3ID,
		Name,
		Code,
		SortOrder,
		Comments,
		Read_Only
	}

	private enum EnumGridHelp_ForSupplier
	{
		SupplierID,
		SupplierName,
		SupplierCode,
		Phone1,
		Phone2,
		Mobile,
		EMail,
		Fax,
		Address,
		Read_Only,
		SortOrder,
		Comments,
		ContactPerson,
		SupplierNTN,
		SupplierGLAccountID,
		SupplierCity,
		SupplierGLAccountCode,
		ThirdPrtyIntg,
		supplierGLAccCode,
		EnteredBy,
		EnteredDate,
		EditedBy,
		EditedDate
	}

	private enum EnumProdCombos
	{
		Category,
		SubCategory,
		ProductGroup,
		ProductVariable1,
		ProductVariable2,
		CalSeason,
		ProductVariable4,
		ProductVariable5,
		ProductVariable3,
		Suppliers,
		AcquireType,
		PurchaseType,
		ManufacturedBy
	}

	private enum EnumGridHelp_AcquireType
	{
		AcquireTypeID,
		AcquireTypeName,
		SortOrder,
		Comments
	}

	private enum EnumGridHelp_PurchaseType
	{
		PurchaseTypeID,
		PurchaseTypeName,
		SortOrder,
		Comments
	}

	private enum EnumGridHelp_ManufacturedBy
	{
		ManufacturerID,
		ManufacturerName,
		SortOrder,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	private string strTotalRecords;

	private int _ProdCombo;

	private int _FilterByID;

	private int _CategoryID;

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

	internal virtual TextBox txtTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAcName_KeyUp;
			KeyEventHandler value3 = txtTitle_KeyDown;
			if (_txtTitle != null)
			{
				_txtTitle.KeyUp -= value2;
				_txtTitle.KeyDown -= value3;
			}
			_txtTitle = value;
			if (_txtTitle != null)
			{
				_txtTitle.KeyUp += value2;
				_txtTitle.KeyDown += value3;
			}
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

	public int ProdCombo
	{
		get
		{
			return _ProdCombo;
		}
		set
		{
			_ProdCombo = value;
		}
	}

	public int FilterByID
	{
		get
		{
			return _FilterByID;
		}
		set
		{
			_FilterByID = value;
		}
	}

	public int CategoryID
	{
		get
		{
			return _CategoryID;
		}
		set
		{
			_CategoryID = value;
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.txtTitle = new System.Windows.Forms.TextBox();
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
		System.Drawing.Size size = new System.Drawing.Size(420, 290);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 2;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.txtTitle);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(412, 264);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Category Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtTitle;
		location = new System.Drawing.Point(4, 11);
		textBox.Location = location;
		this.txtTitle.MaxLength = 9;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox2 = this.txtTitle;
		size = new System.Drawing.Size(403, 20);
		textBox2.Size = size;
		this.txtTitle.TabIndex = 1;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GridLineStyle>Solid</GridLineStyle><GroupCondition ID=\"\" /></RootTable></GridEXLayoutData>";
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EmptyRows = true;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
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
		size = new System.Drawing.Size(408, 228);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(420, 290);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductCombosHelp";
		this.Text = "Product Combos Help";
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
			if (_ProdCombo == 0)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[2].Width = 400;
			}
			else if (_ProdCombo == 1)
			{
				grdHelp.RootTable.Columns[1].FormatString = "";
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[2].Width = 400;
			}
			else if (_ProdCombo == 2)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Width = 400;
			}
			else if (_ProdCombo == 5)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[7].Visible = false;
				grdHelp.RootTable.Columns[1].Width = 400;
			}
			else if (_ProdCombo == 3)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[2].Width = 400;
			}
			else if (_ProdCombo == 4)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[2].Width = 400;
			}
			else if ((_ProdCombo == 8) | (_ProdCombo == 6) | (_ProdCombo == 7))
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[1].Width = 400;
			}
			else if (_ProdCombo == 9)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[4].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[6].Visible = false;
				grdHelp.RootTable.Columns[7].Visible = false;
				grdHelp.RootTable.Columns[8].Visible = false;
				grdHelp.RootTable.Columns[9].Visible = false;
				grdHelp.RootTable.Columns[10].Visible = false;
				grdHelp.RootTable.Columns[11].Visible = false;
				grdHelp.RootTable.Columns[12].Visible = false;
				grdHelp.RootTable.Columns[13].Visible = false;
				grdHelp.RootTable.Columns[14].Visible = false;
				grdHelp.RootTable.Columns[15].Visible = false;
				grdHelp.RootTable.Columns[17].Visible = false;
				grdHelp.RootTable.Columns[19].Visible = false;
				grdHelp.RootTable.Columns[20].Visible = false;
				grdHelp.RootTable.Columns[21].Visible = false;
				grdHelp.RootTable.Columns[22].Visible = false;
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
				{
					grdHelp.RootTable.Columns[16].Visible = false;
					grdHelp.RootTable.Columns[1].AutoSize();
				}
				else
				{
					grdHelp.RootTable.Columns[16].Visible = false;
					grdHelp.RootTable.Columns[18].Visible = false;
					grdHelp.RootTable.Columns[1].Width = 400;
				}
				grdHelp.RootTable.Columns[18].AutoSize();
			}
			else if (_ProdCombo == 10)
			{
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[1].Width = 400;
			}
			else if (_ProdCombo == 11)
			{
				grdHelp.RootTable.Columns[1].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[1].Width = 400;
			}
			else if (_ProdCombo == 12)
			{
				grdHelp.RootTable.Columns[1].FormatString = "";
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[3].Visible = false;
				grdHelp.RootTable.Columns[1].Width = 400;
				grdHelp.RootTable.Columns[1].Caption = "Additional Attribute";
			}
			grdHelp.TotalRow = InheritableBoolean.True;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public frmProductCombosHelp()
	{
		base.KeyDown += frmProductCombosHelp_KeyDown;
		base.Leave += frmProductCombosHelp_Leave;
		base.Load += frmProductCombosHelp_Load;
		__ENCAddToList(this);
		strTotalRecords = string.Empty;
		InitializeComponent();
	}

	private void frmProductCombosHelp_KeyDown(object sender, KeyEventArgs e)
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

	private void frmProductCombosHelp_Leave(object sender, EventArgs e)
	{
	}

	private void frmProductCombosHelp_Load(object sender, EventArgs e)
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
		txtTitle.Text = "";
		grdHelp.DataSource = null;
		grdHelp.ClearStructure();
		grdHelp.Refresh();
		DataView filterDataFromDataTable = default(DataView);
		DataTable dataTable;
		if (_ProdCombo == 0)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Category Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Category ID] <> 0 and [Line Item ID] = " + Conversions.ToString(_FilterByID));
		}
		else if (_ProdCombo == 5)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Calendar Season Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 2)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Product Group Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product Group ID] <> 0  AND [Line Item ID] = " + Conversions.ToString(_FilterByID));
		}
		else if (_ProdCombo == 3)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[ProductVariable1 ID] <> 0  and [Line Item ID] = " + Conversions.ToString(_FilterByID));
		}
		else if (_ProdCombo == 4)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[ProductVariable2 ID] <> 0 and [Line Item ID] = " + Conversions.ToString(_FilterByID));
		}
		else if (_ProdCombo == 8)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 6)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 7)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 1)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["SubCategory Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Category ID] = " + Conversions.ToString(_CategoryID) + " and [SubCategory ID] <>  0");
		}
		else if (_ProdCombo == 9)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Supplier Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 10)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Acquire Type Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 11)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Purchase Type Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		else if (_ProdCombo == 12)
		{
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Manufacturer Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
		}
		grdHelp.DataSource = filterDataFromDataTable;
		grdHelp.RetrieveStructure();
		ApplyGridSettings();
		dataTable = null;
	}

	private void txtTitle_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount <= 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
				Close();
			}
			else if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				Close();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
				if (_ProdCombo == 0)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 5)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 2)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 3)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 4)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 8)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 6)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 7)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 1)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 9)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 10)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 11)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 12)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				if (_ProdCombo == 0)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 5)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 2)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 3)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 4)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 8)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 6)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 7)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 1)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				}
				else if (_ProdCombo == 9)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 10)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 11)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
				else if (_ProdCombo == 12)
				{
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(1).ToString()), "", grdHelp.GetValue(1).ToString()));
				}
			}
		}
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
		if (grdHelp.RecordCount != 0 && grdHelp.GetRow().RowType == RowType.Record)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Tag = null;
			Close();
		}
		else if (e.KeyCode == Keys.Return)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void txtAcName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (!((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up)))
			{
				string text = ((txtTitle.Text.Trim().Length <= 1) ? txtTitle.Text.Trim().Replace("'", "''") : (txtTitle.Text.Trim().Substring(0, 1) + txtTitle.Text.Trim().Substring(1).Replace("%", "[%]")).ToString().Replace("'", "''"));
				text = text.Replace("*", "[*]");
				DataView filterDataFromDataTable = default(DataView);
				if (_ProdCombo == 0)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()], "([Category ID] <> 0 and [Line Item ID] = " + Conversions.ToString(_FilterByID) + " ) And [Category Name] like '" + text + "%'");
				}
				else if (_ProdCombo == 5)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()], "[Calendar Season ID]<>0 and [Calendar Season Name] like '" + text + "%'");
				}
				else if (_ProdCombo == 2)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()], "[Product Group ID] <> 0 AND  [Line Item ID] = " + Conversions.ToString(_FilterByID) + " AND [Product Group Name] like '" + text + "%'");
				}
				else if (_ProdCombo == 3)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()], "[" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name] like '" + text + "%' AND [ProductVariable1 ID] <> 0  and [Line Item ID] = " + Conversions.ToString(_FilterByID));
				}
				else if (_ProdCombo == 4)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()], "[" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name] like '" + text + "%' and [ProductVariable2 ID] <> 0 and [Line Item ID] = " + Conversions.ToString(_FilterByID));
				}
				else if (_ProdCombo == 8)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()], "[" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name] like '" + text + "%' And [ProductVariable3 ID]<>0");
				}
				else if (_ProdCombo == 6)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()], "[" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name] like '" + text + "%' And [ProductVariable4 ID]<>0");
				}
				else if (_ProdCombo == 7)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()], "[" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name] like '" + text + "%' and [ProductVariable5 ID]<>0");
				}
				else if (_ProdCombo == 1)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()], "[SubCategory Name] like '" + text + "%' and [Category ID] = " + Conversions.ToString(_CategoryID) + " and [SubCategory ID] <>  0");
				}
				else if (_ProdCombo == 9)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()], "[Supplier Name] like '" + text + "%' and [Supplier ID] <>  0");
				}
				else if (_ProdCombo == 10)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()], "[Acquire Type Name] like '" + text + "%' and [Acquire Type ID] <>  0");
				}
				else if (_ProdCombo == 11)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()], "[Purchase Type Name] like '" + text + "%' and [Purchase Type ID] <>  0");
				}
				else if (_ProdCombo == 12)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()], "[Manufacturer Name] like '" + text + "%' and [Manufacturer ID] <>  0");
				}
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.GetRow().RowType == RowType.TotalRow && grdHelp.RowCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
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
}
