using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class ProductLoaderMapper : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnImport")]
	private Button _btnImport;

	[AccessedThroughProperty("lblNoOfColumns")]
	private Label _lblNoOfColumns;

	[AccessedThroughProperty("PanelCustomer")]
	private Panel _PanelCustomer;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	public bool WithSizeAndColorLineitem;

	public DataTable dtProductFromFile;

	public DataTable dtProductToGrid;

	private List<ComboBox> ComboBoxes;

	public bool IsUpdateMode;

	public List<int> MappedColumns;

	internal virtual Button btnImport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImport_Click;
			if (_btnImport != null)
			{
				_btnImport.Click -= value2;
			}
			_btnImport = value;
			if (_btnImport != null)
			{
				_btnImport.Click += value2;
			}
		}
	}

	internal virtual Label lblNoOfColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoOfColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoOfColumns = value;
		}
	}

	internal virtual Panel PanelCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelCustomer = value;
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

	public ProductLoaderMapper()
	{
		base.Load += ProductLoaderMapper_Load;
		__ENCAddToList(this);
		WithSizeAndColorLineitem = false;
		ComboBoxes = new List<ComboBox>();
		IsUpdateMode = false;
		MappedColumns = new List<int>();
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
		this.btnImport = new System.Windows.Forms.Button();
		this.lblNoOfColumns = new System.Windows.Forms.Label();
		this.PanelCustomer = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.btnImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnImport.ForeColor = System.Drawing.SystemColors.ButtonFace;
		System.Windows.Forms.Button button = this.btnImport;
		System.Drawing.Point location = new System.Drawing.Point(720, 375);
		button.Location = location;
		this.btnImport.Name = "btnImport";
		System.Windows.Forms.Button button2 = this.btnImport;
		System.Drawing.Size size = new System.Drawing.Size(143, 34);
		button2.Size = size;
		this.btnImport.TabIndex = 7;
		this.btnImport.Text = "Start Import";
		this.btnImport.UseVisualStyleBackColor = true;
		this.lblNoOfColumns.AutoSize = true;
		this.lblNoOfColumns.BackColor = System.Drawing.Color.Transparent;
		this.lblNoOfColumns.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblNoOfColumns;
		location = new System.Drawing.Point(298, 60);
		label.Location = location;
		this.lblNoOfColumns.Name = "lblNoOfColumns";
		System.Windows.Forms.Label label2 = this.lblNoOfColumns;
		size = new System.Drawing.Size(276, 20);
		label2.Size = size;
		this.lblNoOfColumns.TabIndex = 6;
		this.lblNoOfColumns.Text = "There are n columns in selected file";
		this.PanelCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.PanelCustomer.AutoScroll = true;
		System.Windows.Forms.Panel panelCustomer = this.PanelCustomer;
		location = new System.Drawing.Point(12, 115);
		panelCustomer.Location = location;
		this.PanelCustomer.Name = "PanelCustomer";
		System.Windows.Forms.Panel panelCustomer2 = this.PanelCustomer;
		size = new System.Drawing.Size(851, 252);
		panelCustomer2.Size = size;
		this.PanelCustomer.TabIndex = 5;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(122, 15);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(602, 24);
		label4.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "All available columns in the file will be mapped to Candela product data";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ControlLightLight;
		size = new System.Drawing.Size(875, 424);
		this.ClientSize = size;
		this.Controls.Add(this.btnImport);
		this.Controls.Add(this.lblNoOfColumns);
		this.Controls.Add(this.PanelCustomer);
		this.Controls.Add(this.Label1);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "ProductLoaderMapper";
		this.ShowInTaskbar = false;
		this.Text = "Map Product Fields";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ProductLoaderMapper_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				btnImport.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
				btnImport.BackColor = ColorTranslator.FromHtml("#27ae60");
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
				List<string> list = new List<string>();
				if (!IsUpdateMode)
				{
					list.Add("Product Code*");
					list.Add("Product Name*");
					list.Add("Category");
					list.Add("Sub Category");
					list.Add("Product Group");
					list.Add("Product Variable-1");
					list.Add("Product Variable-4");
					list.Add("Product Variable-2");
					list.Add("Product Variable-3");
					list.Add("Product Variable-5");
					list.Add("Cal Season");
					list.Add("Acquire Type");
					list.Add("Purchase Type");
					list.Add("Supplier");
					list.Add("Supplier Opening");
					list.Add("Comments");
					list.Add("Price*");
					list.Add("Cost Price");
					list.Add("Alternate Barcode-1");
					list.Add("Purchase Conversoin Factor");
					list.Add("Creation Date");
					list.Add("Product ID (No. of Pieces)");
					list.Add("Manufacture Type");
					list.Add("Alternate Barcode-2");
					list.Add("Alternate Barcode-3");
					list.Add("Alternate Barcode-4");
					list.Add("Alternate Barcode-5");
					list.Add("Vendor Code");
					list.Add("HS Code");
					list.Add("Purchase Tax");
					list.Add("Sales Tax");
					list.Add("Tax At Retail Price");
					list.Add("VAT Type");
					list.Add("Technical Details");
					list.Add("Internal Comments");
					if (WithSizeAndColorLineitem)
					{
						list.Add("Size Name*");
						list.Add("Size Code*");
						list.Add("Color Name*");
						list.Add("Color Code*");
					}
				}
				else
				{
					list.Add("Product Code*");
					list.Add("Product Name");
					list.Add("Category");
					list.Add("Sub Category");
					list.Add("Product Group");
					list.Add("Product Variable-1");
					list.Add("Product Variable-2");
					list.Add("Product Variable-3");
					list.Add("Product Variable-4");
					list.Add("Product Variable-5");
					list.Add("Cal Season");
					list.Add("Acquire Type");
					list.Add("Purchase Type");
					list.Add("Additional Attribute");
					list.Add("Supplier");
					list.Add("Technical Details");
					list.Add("User Price");
					list.Add("Vendor Code");
					list.Add("Purchase Unit");
					list.Add("Purchase Conv. Factor");
					list.Add("Purchase Tax");
					list.Add("Tax At Retail Price");
					list.Add("Tax Code");
					list.Add("Sales Tax");
					list.Add("Sales Tax Type");
					list.Add("Floating Price");
					list.Add("Currency");
					list.Add("Below Cost Sale");
					list.Add("Allow Price Change");
					list.Add("Web Item");
					list.Add("RFID Product");
					list.Add("HS Code");
					list.Add("Internal Comments");
				}
				Label1.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);
				lblNoOfColumns.Font = new Font("Microsoft Sans Serif", 13f, FontStyle.Regular, GraphicsUnit.Point, 0);
				PanelCustomer.AutoScroll = true;
				int num = 5;
				int count = dtProductFromFile.Columns.Count;
				int num2 = 1;
				lblNoOfColumns.Text = "There are " + Conversions.ToString(count) + " columns in selected file";
				int count2 = dtProductFromFile.Rows.Count;
				foreach (DataColumn column in dtProductFromFile.Columns)
				{
					GroupBox groupBox = new GroupBox();
					groupBox.BackColor = ColorTranslator.FromHtml("#ECF0F1");
					Size size = new Size(245, 190);
					groupBox.Size = size;
					Point location;
					if (num2 > 4)
					{
						location = new Point(num, 10);
						groupBox.Location = location;
					}
					else
					{
						location = new Point(num, 20);
						groupBox.Location = location;
					}
					groupBox.Text = "";
					groupBox.Anchor = AnchorStyles.Left;
					Label label = new Label();
					location = new Point(15, 20);
					label.Location = location;
					size = new Size(220, 20);
					label.Size = size;
					label.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
					label.Text = "Import ''" + column.ColumnName + "'' as ";
					groupBox.Controls.Add(label);
					int num3 = 0;
					if (count2 > num3)
					{
						Label label2 = new Label();
						location = new Point(15, 100);
						label2.Location = location;
						size = new Size(220, 20);
						label2.Size = size;
						label2.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
						label2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductFromFile.Rows[num3][column.ColumnName])), "", dtProductFromFile.Rows[num3][column.ColumnName].ToString().Trim()));
						groupBox.Controls.Add(label2);
					}
					if (count2 > num3 + 1)
					{
						Label label3 = new Label();
						location = new Point(15, 130);
						label3.Location = location;
						size = new Size(220, 20);
						label3.Size = size;
						label3.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
						label3.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductFromFile.Rows[num3 + 1][column.ColumnName])), "", dtProductFromFile.Rows[num3 + 1][column.ColumnName].ToString().Trim()));
						groupBox.Controls.Add(label3);
					}
					if (count2 > num3 + 2)
					{
						Label label4 = new Label();
						location = new Point(15, 160);
						label4.Location = location;
						size = new Size(220, 20);
						label4.Size = size;
						label4.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
						label4.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtProductFromFile.Rows[num3 + 2][column.ColumnName])), "", dtProductFromFile.Rows[num3 + 2][column.ColumnName].ToString().Trim()));
						groupBox.Controls.Add(label4);
					}
					ComboBox comboBox = new ComboBox();
					location = new Point(15, 60);
					comboBox.Location = location;
					size = new Size(215, 80);
					comboBox.Size = size;
					comboBox.Name = column.ColumnName;
					comboBox.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
					comboBox.Text = "---Please select an option---";
					comboBox.DropDownHeight = 300;
					comboBox.Items.AddRange(list.ToArray());
					comboBox.Validating += cmbOrderType_Validating;
					groupBox.Controls.Add(comboBox);
					ComboBoxes.Add(comboBox);
					PanelCustomer.Controls.Add(groupBox);
					num += 275;
					num2++;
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

	private void cmbOrderType_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			ComboBox comboBox = (ComboBox)sender;
			foreach (ComboBox comboBox2 in ComboBoxes)
			{
				if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareString(comboBox.Name, comboBox2.Name, TextCompare: false) != 0, Operators.CompareObjectEqual(comboBox2.SelectedItem, comboBox.SelectedItem, TextCompare: false)), comboBox.SelectedIndex != -1)))
				{
					MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(comboBox2.SelectedItem, " is already mapped against column "), comboBox2.Name)));
					comboBox.Text = "---Please select an option---";
					break;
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

	private void btnImport_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			MappedColumns = new List<int>();
			foreach (ComboBox comboBox in ComboBoxes)
			{
				if (comboBox.SelectedIndex != -1)
				{
					list.Add(comboBox.Text);
					MappedColumns.Add(comboBox.SelectedIndex);
				}
			}
			string text = "";
			if (!list.Contains("Product Code*"))
			{
				text = "Product Code";
			}
			if ((!list.Contains("Product Name*") && !IsUpdateMode) ? true : false)
			{
				text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Product Name") : "Product Name");
			}
			if ((!list.Contains("Price*") && !IsUpdateMode) ? true : false)
			{
				text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Price") : "Price");
			}
			if (WithSizeAndColorLineitem)
			{
				if ((!list.Contains("Size Name*") && !IsUpdateMode) ? true : false)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Size Name") : "Size Name");
				}
				if ((!list.Contains("Size Code*") && !IsUpdateMode) ? true : false)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Size Code") : "Size Code");
				}
				if ((!list.Contains("Color Name*") && !IsUpdateMode) ? true : false)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Color Name") : "Color Name");
				}
				if ((!list.Contains("Color Code*") && !IsUpdateMode) ? true : false)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Color Code") : "Color Code");
				}
			}
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Mandatory columns are missing. (" + text + ")");
				return;
			}
			dtProductToGrid = new DataTable();
			if (!IsUpdateMode)
			{
				dtProductToGrid.Columns.Add("Product Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Name", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Category", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Sub Category", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Group", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-1", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-4", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-2", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-3", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-5", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Cal Season", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Acquire Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Supplier", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Supplier Opening", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Comments", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Price", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Cost Price", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Alternate Barcode-1", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Conversoin Factor", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Creation Date", Type.GetType("System.DateTime"));
				dtProductToGrid.Columns.Add("Product ID (No. of Pieces)", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Manufacture Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Alternate Barcode-2", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Alternate Barcode-3", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Alternate Barcode-4", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Alternate Barcode-5", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Vendor Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("HS Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Tax", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Sales Tax", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Tax At Retail Price", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("VAT Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Technical Details", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Internal Comments", Type.GetType("System.String"), "");
				if (WithSizeAndColorLineitem)
				{
					dtProductToGrid.Columns.Add("Size Name", Type.GetType("System.String"), "");
					dtProductToGrid.Columns.Add("Size Code", Type.GetType("System.String"), "");
					dtProductToGrid.Columns.Add("Color Name", Type.GetType("System.String"), "");
					dtProductToGrid.Columns.Add("Color Code", Type.GetType("System.String"), "");
				}
			}
			else
			{
				dtProductToGrid.Columns.Add("Product Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Name", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Category", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Sub Category", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Group", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-1", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-2", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-3", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-4", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Product Variable-5", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Cal Season", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Acquire Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Additional Attribute", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Supplier", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Technical Details", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("User Price", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Vendor Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Unit", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Purchase Conv. Factor", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Purchase Tax", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Tax at Retail Price", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Tax Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Sales Tax", Type.GetType("System.Double"), "");
				dtProductToGrid.Columns.Add("Sales Tax Type", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Floating Price", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Currency", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Below Cost Sale", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Allow Price Change", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Web Item", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("RFID Product", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("HS Code", Type.GetType("System.String"), "");
				dtProductToGrid.Columns.Add("Internal Comments", Type.GetType("System.String"), "");
			}
			foreach (DataRow row in dtProductFromFile.Rows)
			{
				DataRow dataRow2 = dtProductToGrid.NewRow();
				foreach (ComboBox comboBox2 in ComboBoxes)
				{
					if (comboBox2.SelectedIndex == -1)
					{
						continue;
					}
					string text2 = comboBox2.Text.Replace("*", "").Trim();
					if (Operators.CompareString(text2, "Price", TextCompare: false) == 0 || Operators.CompareString(text2, "Cost Price", TextCompare: false) == 0)
					{
						if (double.TryParse(row[comboBox2.Name].ToString(), out var result))
						{
							dataRow2[text2] = result;
						}
					}
					else
					{
						dataRow2[text2] = RuntimeHelpers.GetObjectValue(row[comboBox2.Name]);
					}
				}
				dtProductToGrid.Rows.Add(dataRow2);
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
}
