using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRetailTourismInformation : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtBarcode")]
	private TextBox _txtBarcode;

	[AccessedThroughProperty("txtCity")]
	private TextBox _txtCity;

	[AccessedThroughProperty("cmbNationality")]
	private ComboBox _cmbNationality;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("lblTourId")]
	private Label _lblTourId;

	[AccessedThroughProperty("touristId")]
	private Label _touristId;

	[AccessedThroughProperty("btnByPass")]
	private Button _btnByPass;

	[AccessedThroughProperty("lblByPass")]
	private Label _lblByPass;

	public string SaleAndReturnBarcde;

	public string SaleAndReturnNationality;

	public object IsUpdateMode;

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

	internal virtual TextBox txtBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtBarcode_Leave;
			if (_txtBarcode != null)
			{
				_txtBarcode.Leave -= value2;
			}
			_txtBarcode = value;
			if (_txtBarcode != null)
			{
				_txtBarcode.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCity = value;
		}
	}

	internal virtual ComboBox cmbNationality
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNationality = value;
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
		}
	}

	internal virtual Label lblTourId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTourId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTourId = value;
		}
	}

	internal virtual Label touristId
	{
		[DebuggerNonUserCode]
		get
		{
			return _touristId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_touristId = value;
		}
	}

	internal virtual Button btnByPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnByPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnByPass_Click;
			if (_btnByPass != null)
			{
				_btnByPass.Click -= value2;
			}
			_btnByPass = value;
			if (_btnByPass != null)
			{
				_btnByPass.Click += value2;
			}
		}
	}

	internal virtual Label lblByPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblByPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblByPass = value;
		}
	}

	public frmRetailTourismInformation()
	{
		base.Load += frmRetailTourismInformation_Load;
		base.KeyDown += frmRetailTourismInformation_KeyDown;
		__ENCAddToList(this);
		SaleAndReturnBarcde = "";
		SaleAndReturnNationality = "";
		IsUpdateMode = false;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtBarcode = new System.Windows.Forms.TextBox();
		this.txtCity = new System.Windows.Forms.TextBox();
		this.cmbNationality = new System.Windows.Forms.ComboBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.lblTourId = new System.Windows.Forms.Label();
		this.touristId = new System.Windows.Forms.Label();
		this.btnByPass = new System.Windows.Forms.Button();
		this.lblByPass = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(46, 19);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(47, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Barcode";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(46, 84);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(27, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "City ";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(46, 51);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Nationality";
		System.Windows.Forms.TextBox textBox = this.txtBarcode;
		location = new System.Drawing.Point(150, 16);
		textBox.Location = location;
		this.txtBarcode.Name = "txtBarcode";
		System.Windows.Forms.TextBox textBox2 = this.txtBarcode;
		size = new System.Drawing.Size(121, 20);
		textBox2.Size = size;
		this.txtBarcode.TabIndex = 3;
		System.Windows.Forms.TextBox textBox3 = this.txtCity;
		location = new System.Drawing.Point(150, 81);
		textBox3.Location = location;
		this.txtCity.Name = "txtCity";
		System.Windows.Forms.TextBox textBox4 = this.txtCity;
		size = new System.Drawing.Size(121, 20);
		textBox4.Size = size;
		this.txtCity.TabIndex = 5;
		this.cmbNationality.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbNationality;
		location = new System.Drawing.Point(150, 48);
		comboBox.Location = location;
		this.cmbNationality.Name = "cmbNationality";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNationality;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbNationality.TabIndex = 4;
		this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnOk.BackColor = System.Drawing.Color.LightGreen;
		this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(278, 158);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(62, 37);
		button2.Size = size;
		this.btnOk.TabIndex = 6;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = false;
		this.lblTourId.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblTourId;
		location = new System.Drawing.Point(46, 119);
		label7.Location = location;
		this.lblTourId.Name = "lblTourId";
		System.Windows.Forms.Label label8 = this.lblTourId;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.lblTourId.TabIndex = 10;
		this.lblTourId.Text = "0";
		this.lblTourId.Visible = false;
		this.touristId.AutoSize = true;
		System.Windows.Forms.Label label9 = this.touristId;
		location = new System.Drawing.Point(47, 142);
		label9.Location = location;
		this.touristId.Name = "touristId";
		System.Windows.Forms.Label label10 = this.touristId;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.touristId.TabIndex = 11;
		this.touristId.Text = "0";
		this.touristId.Visible = false;
		this.btnByPass.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnByPass.BackColor = System.Drawing.Color.IndianRed;
		this.btnByPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnByPass.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button3 = this.btnByPass;
		location = new System.Drawing.Point(194, 158);
		button3.Location = location;
		this.btnByPass.Name = "btnByPass";
		System.Windows.Forms.Button button4 = this.btnByPass;
		size = new System.Drawing.Size(77, 37);
		button4.Size = size;
		this.btnByPass.TabIndex = 7;
		this.btnByPass.Text = "Bypass";
		this.btnByPass.UseVisualStyleBackColor = false;
		this.lblByPass.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblByPass;
		location = new System.Drawing.Point(46, 170);
		label11.Location = location;
		this.lblByPass.Name = "lblByPass";
		System.Windows.Forms.Label label12 = this.lblByPass;
		size = new System.Drawing.Size(13, 13);
		label12.Size = size;
		this.lblByPass.TabIndex = 11;
		this.lblByPass.Text = "0";
		this.lblByPass.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(352, 207);
		this.ClientSize = size;
		this.Controls.Add(this.lblByPass);
		this.Controls.Add(this.touristId);
		this.Controls.Add(this.lblTourId);
		this.Controls.Add(this.btnByPass);
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.cmbNationality);
		this.Controls.Add(this.txtCity);
		this.Controls.Add(this.txtBarcode);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.KeyPreview = true;
		size = new System.Drawing.Size(368, 246);
		this.MaximumSize = size;
		size = new System.Drawing.Size(368, 246);
		this.MinimumSize = size;
		this.Name = "frmRetailTourismInformation";
		this.Text = "Retail tourism Information";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Country");
			dataTable.Columns.Add("Code");
			dataTable.Columns.Add("NameCode").Expression = "Code + ' - ' + Country";
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
			CultureInfo[] array = cultures;
			foreach (CultureInfo cultureInfo in array)
			{
				RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
				DataRow dataRow = dataTable.NewRow();
				dataRow["Country"] = regionInfo.DisplayName;
				dataRow["Code"] = regionInfo.Name;
				dataTable.Rows.Add(dataRow);
			}
			cmbNationality.DisplayMember = "NameCode";
			cmbNationality.ValueMember = "Code";
			cmbNationality.DataSource = dataTable;
			cmbNationality.SelectedIndex = -1;
			if (Operators.CompareString(SaleAndReturnNationality, string.Empty, TextCompare: false) != 0)
			{
				cmbNationality.Text = SaleAndReturnNationality;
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
		if (Operators.ConditionalCompareObjectEqual(IsUpdateMode, true, TextCompare: false))
		{
			txtBarcode.Enabled = false;
			txtCity.Enabled = false;
			cmbNationality.Enabled = false;
		}
		else
		{
			txtBarcode.Enabled = true;
			txtCity.Enabled = true;
			cmbNationality.Enabled = true;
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

	private void frmRetailTourismInformation_Load(object sender, EventArgs e)
	{
		try
		{
			string text = Conversions.ToString(Interaction.IIf(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "RetailTourism") != null, ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsMandatoryRetailTourRestriction").ToString(), "true"));
			if (Operators.CompareString(text.ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				btnByPass.Visible = false;
			}
			else if (Conversions.ToBoolean(IsUpdateMode))
			{
				btnByPass.Visible = false;
			}
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			FillCombos();
			if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(IsUpdateMode, true, TextCompare: false), Operators.CompareString(txtBarcode.Text.Trim(), string.Empty, TextCompare: false) == 0)))
			{
				getDataAgaistBarcode(txtBarcode.Text.Trim());
				ReSetControls();
			}
			else
			{
				ReSetControls();
			}
			btnByPass.BackColor = Color.IndianRed;
			btnOk.BackColor = Color.LightGreen;
			Font font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold);
			btnOk.Font = font;
			btnByPass.Font = font;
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
		Close();
	}

	private void getDataAgaistBarcode(string barcode)
	{
		if (Operators.ConditionalCompareObjectEqual(IsUpdateMode, false, TextCompare: false))
		{
			string strSql = "Select ID As TouristID,TourID As TourID,Nation,city from tblTourDetail where Barcode = '" + txtBarcode.Text + "' And ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Tourist not found");
				txtBarcode.Text = "";
				txtBarcode.Focus();
			}
			else
			{
				SaleAndReturnBarcde = txtBarcode.Text;
				cmbNationality.Text = Conversions.ToString(dataTable.Rows[0]["Nation"]);
				txtCity.Text = Conversions.ToString(dataTable.Rows[0]["city"]);
				lblTourId.Text = Conversions.ToString(dataTable.Rows[0]["TourID"]);
				touristId.Text = Conversions.ToString(dataTable.Rows[0]["TouristID"]);
			}
		}
		else
		{
			string strSql2 = "Select Barcode from tblTourDetail where ID = " + touristId.Text + " and TourID = " + lblTourId.Text + " And ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
			if (dataTable2.Rows.Count != 0)
			{
				txtBarcode.Text = Conversions.ToString(dataTable2.Rows[0]["Barcode"]);
			}
		}
	}

	private void txtBarcode_Leave(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtBarcode.Text.Trim(), string.Empty, TextCompare: false) != 0) & (Operators.CompareString(SaleAndReturnBarcde, txtBarcode.Text.Trim(), TextCompare: false) != 0))
		{
			getDataAgaistBarcode(txtBarcode.Text.Trim());
		}
	}

	private void frmRetailTourismInformation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return && ((Operators.CompareString(txtBarcode.Text.Trim(), string.Empty, TextCompare: false) != 0) & (Operators.CompareString(SaleAndReturnBarcde, txtBarcode.Text.Trim(), TextCompare: false) != 0)))
		{
			getDataAgaistBarcode(txtBarcode.Text.Trim());
		}
	}

	private void btnByPass_Click(object sender, EventArgs e)
	{
		try
		{
			lblByPass.Text = Conversions.ToString(1);
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
