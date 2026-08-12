using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlReportTemplate : UserControl
{
	public delegate void SelectIndexChangeEventHandler(DataTable tbl);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnManageTemplate")]
	private Button _btnManageTemplate;

	[AccessedThroughProperty("cmbTemplate")]
	private ComboBox _cmbTemplate;

	[AccessedThroughProperty("lblReportTemplate")]
	private Label _lblReportTemplate;

	private DateTime? _FromDate;

	private DateTime? _ToDate;

	private int _TempateID;

	private string _ReportReference;

	private bool _IsBasicReport;

	private string _AdvanceQuery;

	private string _AdvanceComments;

	private string _LineItemIDs;

	private string _CategoryIDs;

	private string _GroupIDs;

	private string _ShopIDs;

	private string _ProductBaseAttribute1;

	private string _ProductBaseAttribute2;

	private string _ReportHeader;

	private string _TemplateName;

	private Hashtable _HashTable;

	private string _SalePersonIDs;

	private Form _Form;

	private uiCtrlReportCriteria _Control;

	private uiListControl _ShopList;

	private DateTimePicker _StartDateTimePicker;

	private DateTimePicker _EndDateTimePicker;

	private uiListControl _SalePersonList;

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Button btnManageTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnManageTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnManageTemplate_Click;
			if (_btnManageTemplate != null)
			{
				_btnManageTemplate.Click -= value2;
			}
			_btnManageTemplate = value;
			if (_btnManageTemplate != null)
			{
				_btnManageTemplate.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTemplate_SelectedIndexChanged;
			if (_cmbTemplate != null)
			{
				_cmbTemplate.SelectedIndexChanged -= value2;
			}
			_cmbTemplate = value;
			if (_cmbTemplate != null)
			{
				_cmbTemplate.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblReportTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReportTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReportTemplate = value;
		}
	}

	public uiListControl SalePersonList
	{
		get
		{
			return _SalePersonList;
		}
		set
		{
			_SalePersonList = value;
		}
	}

	public DateTimePicker EndDateTimePicker
	{
		get
		{
			return _EndDateTimePicker;
		}
		set
		{
			_EndDateTimePicker = value;
		}
	}

	public DateTimePicker StartDateTimePicker
	{
		get
		{
			return _StartDateTimePicker;
		}
		set
		{
			_StartDateTimePicker = value;
		}
	}

	public uiListControl ShopList
	{
		get
		{
			return _ShopList;
		}
		set
		{
			_ShopList = value;
		}
	}

	public uiCtrlReportCriteria Control
	{
		get
		{
			return _Control;
		}
		set
		{
			_Control = value;
		}
	}

	public Form Form
	{
		get
		{
			return _Form;
		}
		set
		{
			_Form = value;
		}
	}

	public string SalePersonIDs
	{
		get
		{
			return _SalePersonIDs;
		}
		set
		{
			_SalePersonIDs = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _TemplateName;
		}
		set
		{
			_TemplateName = value;
		}
	}

	public Hashtable HashTable
	{
		get
		{
			return _HashTable;
		}
		set
		{
			_HashTable = value;
		}
	}

	public string ReportHeader
	{
		get
		{
			return _ReportHeader;
		}
		set
		{
			_ReportHeader = value;
		}
	}

	public string ProductBaseAttribute2
	{
		get
		{
			return _ProductBaseAttribute2;
		}
		set
		{
			_ProductBaseAttribute2 = value;
		}
	}

	public string ProductBaseAttribute1
	{
		get
		{
			return _ProductBaseAttribute1;
		}
		set
		{
			_ProductBaseAttribute1 = value;
		}
	}

	public string ShopIDs
	{
		get
		{
			return _ShopIDs;
		}
		set
		{
			_ShopIDs = value;
		}
	}

	public string GroupIDs
	{
		get
		{
			return _GroupIDs;
		}
		set
		{
			_GroupIDs = value;
		}
	}

	public string CategoryIDs
	{
		get
		{
			return _CategoryIDs;
		}
		set
		{
			_CategoryIDs = value;
		}
	}

	public string LineItemIDs
	{
		get
		{
			return _LineItemIDs;
		}
		set
		{
			_LineItemIDs = value;
		}
	}

	public string AdvanceComments
	{
		get
		{
			return _AdvanceComments;
		}
		set
		{
			_AdvanceComments = value;
		}
	}

	public string AdvanceQuery
	{
		get
		{
			return _AdvanceQuery;
		}
		set
		{
			_AdvanceQuery = value;
		}
	}

	public bool IsBasicReport
	{
		get
		{
			return _IsBasicReport;
		}
		set
		{
			_IsBasicReport = false;
		}
	}

	public string ReportReference
	{
		get
		{
			return _ReportReference;
		}
		set
		{
			_ReportReference = value;
		}
	}

	public int TemplateID
	{
		get
		{
			return _TempateID;
		}
		set
		{
			_TempateID = value;
		}
	}

	public DateTime? ToDate
	{
		get
		{
			return _ToDate;
		}
		set
		{
			_ToDate = value;
		}
	}

	public DateTime? FromDate
	{
		get
		{
			return _FromDate;
		}
		set
		{
			_FromDate = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event EventHandler TemplateClick;

	[method: DebuggerNonUserCode]
	public event SelectIndexChangeEventHandler SelectIndexChange;

	public uiCtrlReportTemplate()
	{
		__ENCAddToList(this);
		_TempateID = 0;
		_ReportReference = string.Empty;
		_IsBasicReport = false;
		_AdvanceQuery = string.Empty;
		_AdvanceComments = string.Empty;
		_LineItemIDs = string.Empty;
		_CategoryIDs = string.Empty;
		_GroupIDs = string.Empty;
		_ShopIDs = string.Empty;
		_ProductBaseAttribute1 = string.Empty;
		_ProductBaseAttribute2 = string.Empty;
		_ReportHeader = string.Empty;
		_TemplateName = string.Empty;
		_HashTable = null;
		_SalePersonIDs = string.Empty;
		_ShopList = null;
		_StartDateTimePicker = null;
		_EndDateTimePicker = null;
		_SalePersonList = null;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlReportTemplate));
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnManageTemplate = new System.Windows.Forms.Button();
		this.cmbTemplate = new System.Windows.Forms.ComboBox();
		this.lblReportTemplate = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.btnManageTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnManageTemplate.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnManageTemplate.ImageKey = "Help.ico";
		this.btnManageTemplate.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnManageTemplate;
		System.Drawing.Point location = new System.Drawing.Point(283, 0);
		button.Location = location;
		this.btnManageTemplate.Name = "btnManageTemplate";
		System.Windows.Forms.Button button2 = this.btnManageTemplate;
		System.Drawing.Size size = new System.Drawing.Size(20, 22);
		button2.Size = size;
		this.btnManageTemplate.TabIndex = 17;
		this.btnManageTemplate.TabStop = false;
		this.btnManageTemplate.Tag = "HideText";
		this.btnManageTemplate.Text = " Manage Template";
		this.btnManageTemplate.UseVisualStyleBackColor = true;
		this.cmbTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTemplate.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbTemplate;
		location = new System.Drawing.Point(95, 0);
		comboBox.Location = location;
		this.cmbTemplate.Name = "cmbTemplate";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbTemplate;
		size = new System.Drawing.Size(188, 21);
		comboBox2.Size = size;
		this.cmbTemplate.TabIndex = 18;
		this.lblReportTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblReportTemplate.AutoSize = true;
		System.Windows.Forms.Label label = this.lblReportTemplate;
		location = new System.Drawing.Point(3, 4);
		label.Location = location;
		this.lblReportTemplate.Name = "lblReportTemplate";
		System.Windows.Forms.Label label2 = this.lblReportTemplate;
		size = new System.Drawing.Size(91, 13);
		label2.Size = size;
		this.lblReportTemplate.TabIndex = 19;
		this.lblReportTemplate.Text = "Report Templates";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.lblReportTemplate);
		this.Controls.Add(this.cmbTemplate);
		this.Controls.Add(this.btnManageTemplate);
		this.Name = "uiCtrlReportTemplate";
		size = new System.Drawing.Size(303, 22);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void loadTemplateCombo(Form FormName)
	{
		try
		{
			int num = 0;
			string strSql = "SELECT TEMPLATE_NAME, TEMPLATE_MAIN_ID, DEFAULT_FLAG From tblReportTemplateMain WHERE (REPORT_REFERENCE = '" + FormName.Name + "') ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[1] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbTemplate.DisplayMember = "TEMPLATE_NAME";
			cmbTemplate.ValueMember = "TEMPLATE_MAIN_ID";
			cmbTemplate.DataSource = dataTable;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Operators.CompareString(row["DEFAULT_FLAG"].ToString(), "True", TextCompare: false) == 0)
				{
					cmbTemplate.SelectedValue = RuntimeHelpers.GetObjectValue(row["TEMPLATE_MAIN_ID"]);
					num = 1;
				}
			}
			if (num == 0)
			{
				cmbTemplate.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void btnManageTemplate_Click(object sender, EventArgs e)
	{
		try
		{
			TemplateClick?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
			_TempateID = Conversions.ToInteger(cmbTemplate.SelectedValue);
			_ReportReference = _Form.Name;
			_TemplateName = cmbTemplate.Text;
			if (_StartDateTimePicker != null)
			{
				_FromDate = _StartDateTimePicker.Value;
			}
			if (_EndDateTimePicker != null)
			{
				_ToDate = _EndDateTimePicker.Value;
			}
			_HashTable = new Hashtable();
			ManageTemplate(_Form);
			frmReportTemplate frmReportTemplate2 = new frmReportTemplate();
			frmReportTemplate2.Control = this;
			frmReportTemplate2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmReportTemplate2, frmReportTemplate2.Name);
			if (frmReportTemplate2.ShowDialog() == DialogResult.OK)
			{
				loadTemplateCombo(_Form);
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

	private void cmbTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (_Control != null)
			{
				_Control.lstLineItems.DeSelect();
				_Control.lstCategory.DeSelect();
				_Control.lstProductGroup.DeSelect();
				_Control.lstProductVar1.DeSelect();
				_Control.lstProductVar4.DeSelect();
			}
			if (_ShopList != null && ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) | ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop))
			{
				ShopList.DeSelect();
				if (ShopList.ListItem.Items.Count > 0)
				{
					ShopList.ListItem.SelectedIndex = 0;
				}
			}
			if (_SalePersonList != null)
			{
				_SalePersonList.DeSelect();
			}
			if (cmbTemplate.SelectedIndex != 0)
			{
				LoadTemplate();
				return;
			}
			if (_Control != null)
			{
				_Control.lstLineItems.ListItem.SelectedIndex = 0;
				_Control.tbProductAttributes.SelectedTab = _Control.TabPgBasic;
			}
			SelectIndexChange?.Invoke(null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadTemplate()
	{
		checked
		{
			try
			{
				if (cmbTemplate.SelectedIndex == 0)
				{
					return;
				}
				string empty = string.Empty;
				empty = Conversions.ToString(Operators.ConcatenateObject("Select * From tblReportTemplateMain Where TEMPLATE_MAIN_ID = ", cmbTemplate.SelectedValue));
				DataTable dataTable = new DALReports().GetDataTable(empty);
				try
				{
					int result = 0;
					int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
					if (result > 0)
					{
						NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
						if (formSecurityControls["DataViewLimitation"] != null)
						{
							_StartDateTimePicker.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
							_EndDateTimePicker.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (_StartDateTimePicker != null)
				{
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["DATE_TYPE_RANGE_FLAG_FROM"], true, TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectGreaterEqual(dataTable.Rows[0]["RELATIVE_DAYS_FROM"], 0, TextCompare: false))
						{
							_StartDateTimePicker.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(Conversions.ToDouble(dataTable.Rows[0]["RELATIVE_DAYS_FROM"]));
						}
						else if (Operators.ConditionalCompareObjectLess(dataTable.Rows[0]["RELATIVE_DAYS_FROM"], 0, TextCompare: false) && !ModUtlGlobalFunctions.ApplyDataViewLimitation(_StartDateTimePicker, Conversions.ToInteger(Operators.MultiplyObject(dataTable.Rows[0]["RELATIVE_DAYS_FROM"], -1))))
						{
							_StartDateTimePicker.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(Conversions.ToDouble(dataTable.Rows[0]["RELATIVE_DAYS_FROM"]));
						}
					}
					else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["FROM_DATE"])))
					{
						if (Operators.ConditionalCompareObjectLess(dataTable.Rows[0]["FROM_DATE"], _StartDateTimePicker.MinDate, TextCompare: false))
						{
							_StartDateTimePicker.Value = _StartDateTimePicker.MinDate;
						}
						else
						{
							_StartDateTimePicker.Value = Conversions.ToDate(dataTable.Rows[0]["FROM_DATE"]);
						}
					}
				}
				if (_EndDateTimePicker != null)
				{
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["DATE_TYPE_RANGE_FLAG_TO"], true, TextCompare: false))
					{
						if (Operators.ConditionalCompareObjectGreaterEqual(dataTable.Rows[0]["RELATIVE_DAYS_TO"], 0, TextCompare: false))
						{
							_EndDateTimePicker.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(Conversions.ToDouble(dataTable.Rows[0]["RELATIVE_DAYS_TO"]));
						}
						else if (Operators.ConditionalCompareObjectLess(dataTable.Rows[0]["RELATIVE_DAYS_TO"], 0, TextCompare: false) && !ModUtlGlobalFunctions.ApplyDataViewLimitation(_EndDateTimePicker, Conversions.ToInteger(Operators.MultiplyObject(dataTable.Rows[0]["RELATIVE_DAYS_TO"], -1))))
						{
							_EndDateTimePicker.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(Conversions.ToDouble(dataTable.Rows[0]["RELATIVE_DAYS_TO"]));
						}
					}
					else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["TO_DATE"])))
					{
						if (Operators.ConditionalCompareObjectLess(dataTable.Rows[0]["TO_DATE"], _EndDateTimePicker.MinDate, TextCompare: false))
						{
							_EndDateTimePicker.Value = _EndDateTimePicker.MinDate;
						}
						else
						{
							_EndDateTimePicker.Value = Conversions.ToDate(dataTable.Rows[0]["TO_DATE"]);
						}
					}
				}
				if (_ShopList != null)
				{
					_ShopIDs = Conversions.ToString(dataTable.Rows[0]["SHOPS"]);
					_ShopList.SelectItemsByIDs(_ShopIDs);
				}
				if (_SalePersonList != null)
				{
					_SalePersonIDs = Conversions.ToString(dataTable.Rows[0]["SALESPERSON"]);
					_SalePersonList.SelectItemsByIDs(_SalePersonIDs);
				}
				if (_Control != null)
				{
					_LineItemIDs = Conversions.ToString(dataTable.Rows[0]["LINE_ITEM"]);
					_Control.lstLineItems.SelectItemsByIDs(_LineItemIDs);
					_Control.txtProductFrom.txtProductCode.Text = dataTable.Rows[0]["From_Product_Code"].ToString();
					_Control.txtProductTo.txtProductCode.Text = dataTable.Rows[0]["To_Product_Code"].ToString();
					if (Operators.CompareString(_Control.txtProductFrom.txtProductCode.Text, "", TextCompare: false) != 0)
					{
						_Control.BuildWhereString();
					}
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 1, TextCompare: false))
					{
						_Control.tbProductAttributes.SelectedTab = _Control.TabPgAdvance;
						_Control.txtComments.Text = Conversions.ToString(dataTable.Rows[0]["ADVANCE_COMMENTS"]);
						_Control.WhereString = Conversions.ToString(dataTable.Rows[0]["ADVANCE_QUERY"]);
					}
					else if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 2, TextCompare: false))
					{
						_Control.tbProductAttributes.SelectedTab = _Control.tabpgSelectedProducts;
						_Control.txtComments.Text = Conversions.ToString(dataTable.Rows[0]["ADVANCE_COMMENTS"]);
						_Control.WhereString = Conversions.ToString(dataTable.Rows[0]["ADVANCE_QUERY"]);
						try
						{
							string text = _Control.txtComments.Text;
							string[] array = text.Split(',');
							foreach (string expression in array)
							{
								_Control.lstProductList.ListItem.Items.Add(Strings.Replace(expression, "'", ""));
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
					}
					else
					{
						_CategoryIDs = Conversions.ToString(dataTable.Rows[0]["CATEGORY"]);
						_GroupIDs = Conversions.ToString(dataTable.Rows[0]["GROUPS"]);
						_ProductBaseAttribute1 = Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_1"]);
						_ProductBaseAttribute2 = Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_2"]);
						_ReportHeader = Conversions.ToString(dataTable.Rows[0]["REPORT_TITLE_NAME"]);
						_Control.lstCategory.SelectItemsByIDs(_CategoryIDs);
						_Control.lstProductGroup.SelectItemsByIDs(_GroupIDs);
						_Control.lstProductVar4.SelectItemsByIDs(_ProductBaseAttribute1);
						_Control.lstProductVar1.SelectItemsByIDs(_ProductBaseAttribute2);
						_Control.tbProductAttributes.SelectedTab = _Control.TabPgBasic;
					}
				}
				LoadTemplateDetail(_Form);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	private void LoadTemplateDetail(Form FormName)
	{
		try
		{
			if (cmbTemplate.SelectedIndex != 0)
			{
				string strSql = Conversions.ToString(Operators.ConcatenateObject("Select * From tblReportTemplateDetail Where TEMPLATE_MAIN_ID = ", cmbTemplate.SelectedValue));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count >= 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("abc", dataTable.Columns["Key_Name"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
				}
				SelectIndexChange?.Invoke(dataTable);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object ConfigureControl()
	{
		try
		{
			loadTemplateCombo(_Form);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ManageTemplate(Control FormName)
	{
		try
		{
			foreach (Control control in FormName.Controls)
			{
				if (control is uiCtrlReportCriteria || control is uiCtrlReportTemplate || control is uiCtrlGridBar || 1 == 0)
				{
					continue;
				}
				if (control.HasChildren)
				{
					ManageTemplate(control);
				}
				if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					if (!_HashTable.Contains(radioButton.Name))
					{
						_HashTable.Add(radioButton.Name, radioButton.Checked);
					}
				}
				if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					if (!_HashTable.ContainsKey(checkBox.Name))
					{
						_HashTable.Add(checkBox.Name, checkBox.Checked);
					}
				}
				if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					if (!_HashTable.Contains(comboBox.Name))
					{
						_HashTable.Add(control.Name, RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(comboBox.AccessibleDescription, "Text", TextCompare: false) == 0, comboBox.Text, RuntimeHelpers.GetObjectValue(comboBox.SelectedValue))));
					}
				}
				if (((control is TextBox) | (control is MaskedTextBox)) && !_HashTable.Contains(control.Name))
				{
					_HashTable.Add(control.Name, control.Text.Trim());
				}
				if (control is uiListControl)
				{
					uiListControl uiListControl2 = (uiListControl)control;
					if (!_HashTable.Contains(uiListControl2.Name))
					{
						_HashTable.Add(control.Name, uiListControl2.SelectedIDs);
					}
				}
				if (control is uiCtrlProductCode)
				{
					uiCtrlProductCode uiCtrlProductCode2 = (uiCtrlProductCode)control;
					if (!_HashTable.ContainsKey(uiCtrlProductCode2.Name))
					{
						_HashTable.Add(control.Name, uiCtrlProductCode2.ProductCode);
					}
				}
				if (control is uiCtrlCustomerCode)
				{
					uiCtrlCustomerCode uiCtrlCustomerCode2 = (uiCtrlCustomerCode)control;
					if (!_HashTable.ContainsKey(uiCtrlCustomerCode2.Name))
					{
						_HashTable.Add(control.Name, uiCtrlCustomerCode2.txtCustomerCode.Text);
					}
				}
				if (control is uiCtrlInvoiceCode)
				{
					uiCtrlInvoiceCode uiCtrlInvoiceCode2 = (uiCtrlInvoiceCode)control;
					if (!_HashTable.ContainsKey(uiCtrlInvoiceCode2.Name))
					{
						_HashTable.Add(control.Name, uiCtrlInvoiceCode2.txtInvoiceCode.Text);
					}
				}
				if (control is uiCtrlEmployeeCode)
				{
					uiCtrlEmployeeCode uiCtrlEmployeeCode2 = (uiCtrlEmployeeCode)control;
					if (!_HashTable.ContainsKey(uiCtrlEmployeeCode2.Name))
					{
						_HashTable.Add(control.Name, uiCtrlEmployeeCode2.txtEmployeeCode.Text);
					}
				}
				if (control is uiCtrlGLAccount)
				{
					uiCtrlGLAccount uiCtrlGLAccount2 = (uiCtrlGLAccount)control;
					if (!_HashTable.ContainsKey(uiCtrlGLAccount2.Name))
					{
						_HashTable.Add(control.Name, uiCtrlGLAccount2.txtACCode.Text);
					}
				}
				if (control is DateTimePicker)
				{
					DateTimePicker dateTimePicker = (DateTimePicker)control;
					if (!_HashTable.Contains(dateTimePicker.Name))
					{
						_HashTable.Add(dateTimePicker.Name, dateTimePicker.Value);
					}
				}
				if (control is ListBox)
				{
					ListBox listBox = (ListBox)control;
					if (!_HashTable.Contains(listBox.Name))
					{
						_HashTable.Add(listBox.Name, GetSelectedIDs(listBox));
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
	}

	private string GetSelectedIDs(ListBox lst)
	{
		try
		{
			string text = string.Empty;
			foreach (object selectedItem in lst.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), dataRowView.Row[dataRowView.Row.Table.Columns[lst.ValueMember].ColumnName]));
				}
				else if (objectValue is string)
				{
					string right = Conversions.ToString(objectValue);
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), right));
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillListBoxItemsByIDs(string IDs, ListBox lst)
	{
		try
		{
			if (IDs.Length != 0)
			{
				string[] array = IDs.Split(',');
				foreach (string selectedValue in array)
				{
					lst.SelectedValue = selectedValue;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
