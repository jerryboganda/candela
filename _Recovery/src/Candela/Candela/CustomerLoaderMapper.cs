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
public class CustomerLoaderMapper : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PanelCustomer")]
	private Panel _PanelCustomer;

	[AccessedThroughProperty("lblNoOfColumns")]
	private Label _lblNoOfColumns;

	[AccessedThroughProperty("btnImport")]
	private Button _btnImport;

	public DataTable dtCustomer;

	private List<ComboBox> ComboBoxes;

	public DataTable dtCustomerToReturn;

	public bool IsUpdateMode;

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

	public CustomerLoaderMapper()
	{
		base.Load += CustomerLoaderMapper_Load;
		__ENCAddToList(this);
		ComboBoxes = new List<ComboBox>();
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
		this.PanelCustomer = new System.Windows.Forms.Panel();
		this.lblNoOfColumns = new System.Windows.Forms.Label();
		this.btnImport = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(122, 20);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(616, 24);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "All available columns in the file will be mapped to Candela customer data";
		this.PanelCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.PanelCustomer.AutoScroll = true;
		System.Windows.Forms.Panel panelCustomer = this.PanelCustomer;
		location = new System.Drawing.Point(12, 120);
		panelCustomer.Location = location;
		this.PanelCustomer.Name = "PanelCustomer";
		System.Windows.Forms.Panel panelCustomer2 = this.PanelCustomer;
		size = new System.Drawing.Size(851, 252);
		panelCustomer2.Size = size;
		this.PanelCustomer.TabIndex = 1;
		this.lblNoOfColumns.AutoSize = true;
		this.lblNoOfColumns.BackColor = System.Drawing.Color.Transparent;
		this.lblNoOfColumns.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblNoOfColumns;
		location = new System.Drawing.Point(298, 65);
		label3.Location = location;
		this.lblNoOfColumns.Name = "lblNoOfColumns";
		System.Windows.Forms.Label label4 = this.lblNoOfColumns;
		size = new System.Drawing.Size(276, 20);
		label4.Size = size;
		this.lblNoOfColumns.TabIndex = 2;
		this.lblNoOfColumns.Text = "There are n columns in selected file";
		this.btnImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnImport.ForeColor = System.Drawing.SystemColors.ButtonFace;
		System.Windows.Forms.Button button = this.btnImport;
		location = new System.Drawing.Point(720, 380);
		button.Location = location;
		this.btnImport.Name = "btnImport";
		System.Windows.Forms.Button button2 = this.btnImport;
		size = new System.Drawing.Size(143, 34);
		button2.Size = size;
		this.btnImport.TabIndex = 3;
		this.btnImport.Text = "Start Import";
		this.btnImport.UseVisualStyleBackColor = true;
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
		this.Name = "CustomerLoaderMapper";
		this.ShowInTaskbar = false;
		this.Text = "Map Customer Fields";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void CustomerLoaderMapper_Load(object sender, EventArgs e)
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
					list.Add("Customer Name*");
					list.Add("Customer Type*");
					list.Add("Customer Group Type*");
					list.Add("Gender");
					list.Add("Credit Limit");
					list.Add("Opening Balance");
					list.Add("City");
					list.Add("Area");
					list.Add("Phone Residence");
					list.Add("Phone Office");
					list.Add("Cell Phone");
					list.Add("Email");
					list.Add("Occupation");
					list.Add("Existing Card No.");
					list.Add("Address");
					list.Add("CNIC #");
					list.Add("Customer Title");
					list.Add("Mobile Network");
					list.Add("Date Of Birth");
					list.Add("Comments");
				}
				else
				{
					list.Add("Customer Name*");
					list.Add("Customer Type*");
					list.Add("Customer Group*");
					list.Add("Customer No.*");
					list.Add("Gender");
					list.Add("Credit Limit");
					list.Add("Mobile No.");
					list.Add("Alternate Card No.");
					list.Add("Address");
					list.Add("CNIC #");
					list.Add("Expiry Date");
					list.Add("Date Of Birth");
					list.Add("City");
					list.Add("Area");
					list.Add("Phone Residence");
					list.Add("Phone Office");
					list.Add("Email");
					list.Add("Occupation");
					list.Add("Mobile Network");
					list.Add("Comments");
				}
				Label1.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);
				lblNoOfColumns.Font = new Font("Microsoft Sans Serif", 13f, FontStyle.Regular, GraphicsUnit.Point, 0);
				PanelCustomer.AutoScroll = true;
				int num = 5;
				int count = dtCustomer.Columns.Count;
				int num2 = 1;
				lblNoOfColumns.Text = "There are " + Conversions.ToString(count) + " columns in selected file";
				int count2 = dtCustomer.Rows.Count;
				foreach (DataColumn column in dtCustomer.Columns)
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
						label2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtCustomer.Rows[num3][column.ColumnName])), "", dtCustomer.Rows[num3][column.ColumnName].ToString().Trim()));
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
						label3.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtCustomer.Rows[num3 + 1][column.ColumnName])), "", dtCustomer.Rows[num3 + 1][column.ColumnName].ToString().Trim()));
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
						label4.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtCustomer.Rows[num3 + 2][column.ColumnName])), "", dtCustomer.Rows[num3 + 2][column.ColumnName].ToString().Trim()));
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
			foreach (ComboBox comboBox in ComboBoxes)
			{
				if (comboBox.SelectedIndex != -1)
				{
					list.Add(comboBox.Text);
				}
			}
			string text = "";
			if (!IsUpdateMode)
			{
				if (!list.Contains("Customer Name*"))
				{
					text = "Customer Name";
				}
				if (!list.Contains("Customer Type*"))
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Customer Type") : "Customer Type");
				}
				if (!list.Contains("Customer Group Type*"))
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Customer Group Type") : "Customer Group Type");
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Mandatory columns are missing. (" + text + ")");
					return;
				}
			}
			else
			{
				if (!list.Contains("Customer Name*"))
				{
					text = "Customer Name";
				}
				if (!list.Contains("Customer Type*"))
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Customer Type") : "Customer Type");
				}
				if (!list.Contains("Customer Group*"))
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Customer Group Type") : "Customer Group");
				}
				if (!list.Contains("Customer No.*"))
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + ", Customer No.") : "Customer No.");
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Mandatory columns are missing. (" + text + ")");
					return;
				}
			}
			dtCustomerToReturn = new DataTable();
			if (!IsUpdateMode)
			{
				dtCustomerToReturn.Columns.Add("Customer Name", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer Type", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Gender", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Credit Limit", Type.GetType("System.Double"), "");
				dtCustomerToReturn.Columns.Add("Opening Balance", Type.GetType("System.Double"), "");
				dtCustomerToReturn.Columns.Add("City", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Area", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Phone Residence", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Phone Office", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Cell Phone", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Email", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Occupation", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Existing Card No.", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Address", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("CNIC #", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer Title", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Mobile Network", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer Group Type", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Date Of Birth", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Comments", Type.GetType("System.String"), "");
			}
			else
			{
				dtCustomerToReturn.Columns.Add("Customer Name", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer Type", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Credit Limit", Type.GetType("System.Double"), "");
				dtCustomerToReturn.Columns.Add("Mobile No.", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Alternate Card No.", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Address", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("CNIC #", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer Group", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Expiry Date", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Customer No.", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Gender", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Date Of Birth", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("City", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Area", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Phone Residence", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Phone Office", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Email", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Occupation", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Mobile Network", Type.GetType("System.String"), "");
				dtCustomerToReturn.Columns.Add("Comments", Type.GetType("System.String"), "");
			}
			foreach (DataRow row in dtCustomer.Rows)
			{
				DataRow dataRow2 = dtCustomerToReturn.NewRow();
				foreach (ComboBox comboBox2 in ComboBoxes)
				{
					if (comboBox2.SelectedIndex != -1)
					{
						dataRow2[comboBox2.Text.Replace("*", "").Trim()] = RuntimeHelpers.GetObjectValue(row[comboBox2.Name]);
					}
				}
				dtCustomerToReturn.Rows.Add(dataRow2);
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
