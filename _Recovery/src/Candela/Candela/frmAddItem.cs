using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAddItem : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblProducts")]
	private Label _lblProducts;

	[AccessedThroughProperty("ProductDetailPanel")]
	private FlowLayoutPanel _ProductDetailPanel;

	[AccessedThroughProperty("btn_additem")]
	private Button _btn_additem;

	[AccessedThroughProperty("Btn_Cancel")]
	private Button _Btn_Cancel;

	[AccessedThroughProperty("cmb_groups")]
	private ComboBox _cmb_groups;

	[AccessedThroughProperty("lbl_Group")]
	private Label _lbl_Group;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	private DataTable groupTable;

	private List<Dictionary<string, object>> selectedProducts;

	internal virtual Label lblProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProducts = value;
		}
	}

	internal virtual FlowLayoutPanel ProductDetailPanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductDetailPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductDetailPanel = value;
		}
	}

	internal virtual Button btn_additem
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_additem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_additem_Click;
			if (_btn_additem != null)
			{
				_btn_additem.Click -= value2;
			}
			_btn_additem = value;
			if (_btn_additem != null)
			{
				_btn_additem.Click += value2;
			}
		}
	}

	internal virtual Button Btn_Cancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _Btn_Cancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Btn_Cancel_Click;
			if (_Btn_Cancel != null)
			{
				_Btn_Cancel.Click -= value2;
			}
			_Btn_Cancel = value;
			if (_Btn_Cancel != null)
			{
				_Btn_Cancel.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmb_groups
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmb_groups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupComboBox_SelectedIndexChanged;
			if (_cmb_groups != null)
			{
				_cmb_groups.SelectedIndexChanged -= value2;
			}
			_cmb_groups = value;
			if (_cmb_groups != null)
			{
				_cmb_groups.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lbl_Group
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_Group;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_Group = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	public frmAddItem()
	{
		base.Load += frmAddItem_Load;
		base.KeyDown += Form1_KeyDown;
		__ENCAddToList(this);
		groupTable = new DataTable();
		selectedProducts = new List<Dictionary<string, object>>();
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
		this.lblProducts = new System.Windows.Forms.Label();
		this.ProductDetailPanel = new System.Windows.Forms.FlowLayoutPanel();
		this.btn_additem = new System.Windows.Forms.Button();
		this.Btn_Cancel = new System.Windows.Forms.Button();
		this.cmb_groups = new System.Windows.Forms.ComboBox();
		this.lbl_Group = new System.Windows.Forms.Label();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.SuspendLayout();
		this.lblProducts.AutoSize = true;
		this.lblProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblProducts;
		System.Drawing.Point location = new System.Drawing.Point(12, 60);
		label.Location = location;
		this.lblProducts.Name = "lblProducts";
		System.Windows.Forms.Label label2 = this.lblProducts;
		System.Drawing.Size size = new System.Drawing.Size(58, 15);
		label2.Size = size;
		this.lblProducts.TabIndex = 15;
		this.lblProducts.Text = "Products:";
		System.Windows.Forms.FlowLayoutPanel productDetailPanel = this.ProductDetailPanel;
		location = new System.Drawing.Point(8, 91);
		productDetailPanel.Location = location;
		this.ProductDetailPanel.Name = "ProductDetailPanel";
		System.Windows.Forms.FlowLayoutPanel productDetailPanel2 = this.ProductDetailPanel;
		size = new System.Drawing.Size(807, 319);
		productDetailPanel2.Size = size;
		this.ProductDetailPanel.TabIndex = 2;
		this.btn_additem.BackColor = System.Drawing.Color.DodgerBlue;
		this.btn_additem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btn_additem;
		location = new System.Drawing.Point(715, 428);
		button.Location = location;
		this.btn_additem.Name = "btn_additem";
		System.Windows.Forms.Button button2 = this.btn_additem;
		size = new System.Drawing.Size(101, 32);
		button2.Size = size;
		this.btn_additem.TabIndex = 3;
		this.btn_additem.Text = "Add Products";
		this.btn_additem.UseVisualStyleBackColor = false;
		this.Btn_Cancel.BackColor = System.Drawing.SystemColors.ButtonShadow;
		System.Windows.Forms.Button btn_Cancel = this.Btn_Cancel;
		location = new System.Drawing.Point(601, 428);
		btn_Cancel.Location = location;
		this.Btn_Cancel.Name = "Btn_Cancel";
		System.Windows.Forms.Button btn_Cancel2 = this.Btn_Cancel;
		size = new System.Drawing.Size(101, 32);
		btn_Cancel2.Size = size;
		this.Btn_Cancel.TabIndex = 4;
		this.Btn_Cancel.Text = "Cancel";
		this.Btn_Cancel.UseVisualStyleBackColor = false;
		this.cmb_groups.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmb_groups;
		location = new System.Drawing.Point(87, 26);
		comboBox.Location = location;
		this.cmb_groups.Name = "cmb_groups";
		System.Windows.Forms.ComboBox comboBox2 = this.cmb_groups;
		size = new System.Drawing.Size(142, 21);
		comboBox2.Size = size;
		this.cmb_groups.TabIndex = 0;
		this.lbl_Group.AutoSize = true;
		this.lbl_Group.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lbl_Group;
		location = new System.Drawing.Point(1, 27);
		label3.Location = location;
		this.lbl_Group.Name = "lbl_Group";
		System.Windows.Forms.Label label4 = this.lbl_Group;
		size = new System.Drawing.Size(69, 15);
		label4.Size = size;
		this.lbl_Group.TabIndex = 22;
		this.lbl_Group.Text = "Sub Group:";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.HSCode = "";
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(87, 60);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.NotForDiscount = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(204, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(827, 463);
		this.ClientSize = size;
		this.Controls.Add(this.uiCtrlProductCode);
		this.Controls.Add(this.lbl_Group);
		this.Controls.Add(this.cmb_groups);
		this.Controls.Add(this.Btn_Cancel);
		this.Controls.Add(this.btn_additem);
		this.Controls.Add(this.ProductDetailPanel);
		this.Controls.Add(this.lblProducts);
		this.Name = "frmAddItem";
		this.ShowInTaskbar = false;
		this.Text = "frmAddItem";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmAddItem_Load(object sender, EventArgs e)
	{
		Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		BackColor = Color.FromArgb(168, 226, 238);
		KeyPreview = true;
		MaximizeBox = false;
		MinimizeBox = false;
		Text = "Add Products";
		Point location = new Point(330, 125);
		Location = location;
		SetupProductDetailHeadings();
		FillCombos();
	}

	private void Form1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private DataTable GetGroupsFromDatabase()
	{
		return TouchScreenDAL.GetGroupsByDisplayGroupName(global::Utility.Utility.CurrentDisplayGroupName);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			cmb_groups.SelectedIndexChanged -= GroupComboBox_SelectedIndexChanged;
			DataTable groupsFromDatabase = GetGroupsFromDatabase();
			groupTable.Columns.Add("DisplayName", typeof(string));
			groupTable.Columns.Add("GroupID", typeof(int));
			groupTable.Columns.Add("SubGroupID", typeof(int));
			groupTable.Columns.Add("SubGroupName", typeof(string));
			groupTable.Rows.Add("---Select---", DBNull.Value, DBNull.Value, "---Select---");
			foreach (DataRow row in groupsFromDatabase.Rows)
			{
				string text = row["GroupName"].ToString() + " - " + row["SubGroupName"].ToString();
				groupTable.Rows.Add(text, RuntimeHelpers.GetObjectValue(row["GroupID"]), RuntimeHelpers.GetObjectValue(row["SubGroupID"]), RuntimeHelpers.GetObjectValue(row["SubGroupName"]));
			}
			if (groupTable.Rows.Count == 1)
			{
				cmb_groups.Visible = false;
				lbl_Group.Visible = false;
				uiCtrlProductCode.Focus();
			}
			else
			{
				cmb_groups.Visible = true;
				lbl_Group.Visible = true;
				cmb_groups.Focus();
			}
			cmb_groups.DataSource = groupTable;
			cmb_groups.DisplayMember = "SubGroupName";
			cmb_groups.ValueMember = "SubGroupID";
			cmb_groups.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cmb_groups.AutoCompleteSource = AutoCompleteSource.CustomSource;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row2 in groupTable.Rows)
			{
				autoCompleteStringCollection.Add(row2["DisplayName"].ToString());
			}
			cmb_groups.AutoCompleteCustomSource = autoCompleteStringCollection;
			cmb_groups.SelectedIndexChanged += GroupComboBox_SelectedIndexChanged;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Error filling ComboBox" + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	private void GroupComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		if (comboBox.SelectedIndex >= 0)
		{
			DataRowView dataRowView = (DataRowView)cmb_groups.SelectedItem;
		}
		ProductDetailPanel.AutoScroll = true;
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("product_code", uiCtrlProductCode.ProductCode);
			dictionary.Add("item_name", uiCtrlProductCode.ProductName);
			dictionary.Add("Average_cost", uiCtrlProductCode.Price);
			dictionary.Add("product_id", uiCtrlProductCode.ProductItemID);
			Dictionary<string, object> item = dictionary;
			if (selectedProducts.Any([SpecialName] (Dictionary<string, object> p) => Microsoft.VisualBasic.CompilerServices.Operators.CompareString(p["product_code"].ToString(), uiCtrlProductCode.ProductCode, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This product is already added.");
				return;
			}
			selectedProducts.Add(item);
			ProductDetailPanel.AutoScroll = true;
			AddProductDetailToPanel(Conversions.ToString(uiCtrlProductCode.ProductItemID), uiCtrlProductCode.ProductCode, uiCtrlProductCode.ProductName, new decimal(uiCtrlProductCode.Price));
			uiCtrlProductCode.Focus();
			uiCtrlProductCode.AllowHold = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while adding the product: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void AddProductDetailToPanel(string productitemid, string productcode, string productName, decimal retailPrice)
	{
		foreach (Control control3 in ProductDetailPanel.Controls)
		{
			if (!(control3 is Panel))
			{
				continue;
			}
			Panel panel = (Panel)control3;
			foreach (Control control4 in panel.Controls)
			{
				if (control4 is Label)
				{
					Label label = (Label)control4;
				}
			}
		}
		Panel panel2 = new Panel();
		panel2.Width = checked(ProductDetailPanel.Width - 40);
		panel2.Height = 60;
		panel2.BorderStyle = BorderStyle.FixedSingle;
		Padding margin = new Padding(5);
		panel2.Margin = margin;
		Panel panel3 = panel2;
		Label label2 = new Label();
		label2.Text = productcode;
		label2.AutoSize = true;
		label2.Height = 30;
		label2.Tag = productcode;
		Label label3 = label2;
		label2 = new Label();
		label2.Text = productName;
		label2.AutoSize = true;
		label2.Height = 30;
		Label label4 = label2;
		label2 = new Label();
		label2.Text = retailPrice.ToString("0.0000");
		label2.AutoSize = true;
		label2.Height = 30;
		Label label5 = label2;
		TextBox textBox = new TextBox();
		textBox.Width = 80;
		textBox.MaxLength = 5;
		textBox.Height = 30;
		textBox.TextAlign = HorizontalAlignment.Right;
		TextBox textBox2 = textBox;
		Button button = new Button();
		button.Text = "Delete";
		button.BackColor = Color.FromArgb(209, 38, 38);
		button.ForeColor = Color.White;
		button.FlatStyle = FlatStyle.Flat;
		button.Height = 25;
		button.Width = 80;
		Button button2 = button;
		button2.Click += [SpecialName] (object sender, EventArgs e) =>
		{
			RemoveProductDetailPanel(panel3, productitemid);
		};
		textBox2.KeyPress += NumericTextBox_KeyPress;
		Point location = new Point(10, 15);
		label3.Location = location;
		location = new Point(200, 15);
		label4.Location = location;
		location = new Point(420, 15);
		label5.Location = location;
		location = new Point(520, 15);
		textBox2.Location = location;
		location = new Point(650, 15);
		button2.Location = location;
		panel3.Controls.Add(label3);
		panel3.Controls.Add(label4);
		panel3.Controls.Add(label5);
		panel3.Controls.Add(textBox2);
		panel3.Controls.Add(button2);
		ProductDetailPanel.Controls.Add(panel3);
	}

	private void RemoveProductDetailPanel(Panel productPanel, string productitemid)
	{
		ProductDetailPanel.Controls.Remove(productPanel);
		productPanel.Dispose();
		selectedProducts.RemoveAll([SpecialName] (Dictionary<string, object> p) => Microsoft.VisualBasic.CompilerServices.Operators.CompareString(p["product_id"].ToString(), productitemid, TextCompare: false) == 0);
	}

	private void SetupProductDetailHeadings()
	{
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel();
		flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
		flowLayoutPanel.AutoSize = true;
		flowLayoutPanel.BorderStyle = BorderStyle.None;
		FlowLayoutPanel flowLayoutPanel2 = flowLayoutPanel;
		flowLayoutPanel2.AutoScroll = false;
		Label label = new Label();
		label.Text = "Code";
		label.Width = 200;
		label.Font = new Font("Arial", 10f, FontStyle.Bold);
		Label value = label;
		label = new Label();
		label.Text = "Name";
		label.Width = 200;
		label.Font = new Font("Arial", 10f, FontStyle.Bold);
		Label value2 = label;
		label = new Label();
		label.Text = "Retail Price";
		label.Width = 100;
		label.Font = new Font("Arial", 10f, FontStyle.Bold);
		Label value3 = label;
		label = new Label();
		label.Text = "Sort Order";
		label.Width = 80;
		label.Font = new Font("Arial", 10f, FontStyle.Bold);
		Label label2 = label;
		Padding margin = new Padding(30, 0, 0, 0);
		label2.Margin = margin;
		Label value4 = label;
		label = new Label();
		label.Text = "Delete";
		label.Width = 80;
		label.Font = new Font("Arial", 10f, FontStyle.Bold);
		Label label3 = label;
		margin = new Padding(30, 0, 0, 0);
		label3.Margin = margin;
		Label value5 = label;
		flowLayoutPanel2.Controls.Add(value);
		flowLayoutPanel2.Controls.Add(value2);
		flowLayoutPanel2.Controls.Add(value3);
		flowLayoutPanel2.Controls.Add(value4);
		flowLayoutPanel2.Controls.Add(value5);
		ProductDetailPanel.Controls.Add(flowLayoutPanel2);
	}

	private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) ? true : false)
		{
			e.Handled = true;
		}
	}

	private void Btn_Cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btn_additem_Click(object sender, EventArgs e)
	{
		if (ProductDetailPanel.Controls.OfType<Panel>().Count() == 1)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("No items have been added. Please add items before proceeding.");
			return;
		}
		if (cmb_groups.Visible && (Information.IsDBNull(RuntimeHelpers.GetObjectValue(cmb_groups.SelectedValue)) || cmb_groups.SelectedValue == null))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid sub group");
			return;
		}
		List<int> list = new List<int>();
		foreach (Panel item in ProductDetailPanel.Controls.OfType<Panel>())
		{
			TextBox textBox = item.Controls.OfType<TextBox>().FirstOrDefault();
			if (textBox != null)
			{
				if (int.TryParse(textBox.Text, out var result))
				{
					list.Add(result);
				}
				else
				{
					list.Add(0);
				}
			}
		}
		if (selectedProducts.Count > list.Count)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Not enough Sort Order values for the selected products.");
			return;
		}
		string text = global::Utility.Utility.CurrentDisplayGroupName;
		int num = text.IndexOf('(');
		if (num > 0)
		{
			text = text.Substring(0, num).Trim();
		}
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		int touch_SubGroup_IDPRO = ((cmb_groups.SelectedValue != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmb_groups.SelectedValue.ToString(), string.Empty, TextCompare: false) != 0) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(cmb_groups.SelectedValue)) : 0);
		List<string> list2 = new List<string>();
		foreach (Dictionary<string, object> selectedProduct in selectedProducts)
		{
			int productId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(selectedProduct["product_id"]));
			if (touchScreenDAL.DoesProductExistInGroup(productId))
			{
				list2.Add(selectedProduct["item_name"].ToString());
			}
		}
		if (list2.Any())
		{
			string text2 = string.Join(", ", list2);
			ModUtlGlobalFunctions.ShowInformationMessage("The following products already exist in the display group: " + text2);
			return;
		}
		List<TouchScreen> list3 = new List<TouchScreen>();
		checked
		{
			int num2 = selectedProducts.Count - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				TouchScreen touchScreen = new TouchScreen();
				touchScreen.Touch_Group_ID = (int)TouchScreenDAL.GetGroupIdByDisplayGroupName(text);
				touchScreen.TouchProduct_Name = selectedProducts[num3]["item_name"].ToString();
				touchScreen.Touch_Product_order = list[num3];
				touchScreen.TouchProduct_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(selectedProducts[num3]["product_id"]));
				touchScreen.Touch_SubGroup_IDPRO = touch_SubGroup_IDPRO;
				list3.Add(touchScreen);
				num3++;
			}
			try
			{
				touchScreenDAL.Add1(list3);
				Close();
				ModUtlGlobalFunctions.ShowInformationMessage("Products Added Successfully");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage("Error inserting items: " + ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void SetButtonImages()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void GetAllRecords(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		throw new NotImplementedException();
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

	public void ReSetControls(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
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

	public bool Save(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}
}
