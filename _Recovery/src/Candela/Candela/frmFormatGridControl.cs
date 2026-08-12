using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmFormatGridControl : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lstFonts")]
	private ListBox _lstFonts;

	[AccessedThroughProperty("lstSizes")]
	private ComboBox _lstSizes;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbFontStyles")]
	private ComboBox _cmbFontStyles;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lstColors")]
	private ComboBox _lstColors;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("lstForeColor")]
	private ComboBox _lstForeColor;

	[AccessedThroughProperty("chkAlternateRows")]
	private CheckBox _chkAlternateRows;

	private GridEX _MyGrid;

	private string _FormName;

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

	internal virtual ListBox lstFonts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstFonts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstFonts = value;
		}
	}

	internal virtual ComboBox lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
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

	internal virtual ComboBox cmbFontStyles
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFontStyles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbFontStyles = value;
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

	internal virtual ComboBox lstColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstColors = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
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

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual ComboBox lstForeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstForeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstForeColor = value;
		}
	}

	internal virtual CheckBox chkAlternateRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAlternateRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAlternateRows = value;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkAlternateRows = new System.Windows.Forms.CheckBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.lstForeColor = new System.Windows.Forms.ComboBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.lstColors = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbFontStyles = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lstFonts = new System.Windows.Forms.ListBox();
		this.lstSizes = new System.Windows.Forms.ComboBox();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.chkAlternateRows);
		this.Panel1.Controls.Add(this.Label5);
		this.Panel1.Controls.Add(this.lstForeColor);
		this.Panel1.Controls.Add(this.Button1);
		this.Panel1.Controls.Add(this.Label4);
		this.Panel1.Controls.Add(this.lstColors);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.cmbFontStyles);
		this.Panel1.Controls.Add(this.Label2);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.lstFonts);
		this.Panel1.Controls.Add(this.lstSizes);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(5, 6);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(437, 159);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.chkAlternateRows.AutoSize = true;
		this.chkAlternateRows.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkAlternateRows;
		location = new System.Drawing.Point(286, 115);
		checkBox.Location = location;
		this.chkAlternateRows.Name = "chkAlternateRows";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAlternateRows;
		size = new System.Drawing.Size(141, 17);
		checkBox2.Size = size;
		this.chkAlternateRows.TabIndex = 13;
		this.chkAlternateRows.Tag = "";
		this.chkAlternateRows.Text = "Alternate Row Color";
		this.chkAlternateRows.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(198, 87);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(75, 13);
		label2.Size = size;
		this.Label5.TabIndex = 12;
		this.Label5.Text = "Fore Color";
		this.lstForeColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.lstForeColor.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstForeColor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.lstForeColor;
		location = new System.Drawing.Point(286, 87);
		comboBox.Location = location;
		this.lstForeColor.Name = "lstForeColor";
		System.Windows.Forms.ComboBox comboBox2 = this.lstForeColor;
		size = new System.Drawing.Size(107, 21);
		comboBox2.Size = size;
		this.lstForeColor.TabIndex = 11;
		this.Button1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(286, 132);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(107, 23);
		button2.Size = size;
		this.Button1.TabIndex = 10;
		this.Button1.Text = "Ok";
		this.Button1.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(198, 60);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(76, 13);
		label4.Size = size;
		this.Label4.TabIndex = 9;
		this.Label4.Text = "Back Color";
		this.lstColors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.lstColors.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstColors.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.lstColors;
		location = new System.Drawing.Point(286, 60);
		comboBox3.Location = location;
		this.lstColors.Name = "lstColors";
		System.Windows.Forms.ComboBox comboBox4 = this.lstColors;
		size = new System.Drawing.Size(107, 21);
		comboBox4.Size = size;
		this.lstColors.TabIndex = 8;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(198, 33);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(40, 13);
		label6.Size = size;
		this.Label3.TabIndex = 7;
		this.Label3.Text = "Style";
		this.cmbFontStyles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFontStyles.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbFontStyles.FormattingEnabled = true;
		this.cmbFontStyles.Items.AddRange(new object[5] { "Regular", "Bold", "Italic", "Underline", "Strikeout" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbFontStyles;
		location = new System.Drawing.Point(286, 33);
		comboBox5.Location = location;
		this.cmbFontStyles.Name = "cmbFontStyles";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbFontStyles;
		size = new System.Drawing.Size(107, 21);
		comboBox6.Size = size;
		this.cmbFontStyles.TabIndex = 6;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(198, 6);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(34, 13);
		label8.Size = size;
		this.Label2.TabIndex = 5;
		this.Label2.Text = "Size";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(5, 6);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "Fonts";
		this.lstFonts.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstFonts.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstFonts;
		location = new System.Drawing.Point(66, 6);
		listBox.Location = location;
		this.lstFonts.Name = "lstFonts";
		System.Windows.Forms.ListBox listBox2 = this.lstFonts;
		size = new System.Drawing.Size(120, 147);
		listBox2.Size = size;
		this.lstFonts.TabIndex = 3;
		this.lstSizes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.lstSizes.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lstSizes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.lstSizes;
		location = new System.Drawing.Point(286, 6);
		comboBox7.Location = location;
		this.lstSizes.Name = "lstSizes";
		System.Windows.Forms.ComboBox comboBox8 = this.lstSizes;
		size = new System.Drawing.Size(107, 21);
		comboBox8.Size = size;
		this.lstSizes.TabIndex = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(448, 172);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmFormatGridControl";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Format Grid Control";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public frmFormatGridControl()
	{
		base.KeyDown += frmFormatGridControl_KeyDown;
		base.KeyPress += frmFormatGridControl_KeyPress;
		base.KeyUp += frmFormatGridControl_KeyUp;
		base.Load += frmFormatGridControl_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	public frmFormatGridControl(GridEX grd, string frmName)
		: this()
	{
		_MyGrid = grd;
		_FormName = frmName;
	}

	private void frmFormatGridControl_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void frmFormatGridControl_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void frmFormatGridControl_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmFormatGridControl_Load(object sender, EventArgs e)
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
		lstFonts.Items.Clear();
		InstalledFontCollection installedFontCollection = new InstalledFontCollection();
		FontFamily[] families = installedFontCollection.Families;
		foreach (FontFamily fontFamily in families)
		{
			lstFonts.Items.Add(fontFamily.Name);
		}
		lstSizes.Items.Clear();
		int num = 8;
		int num2;
		int num3;
		do
		{
			lstSizes.Items.Add(num);
			num = checked(num + 1);
			num2 = num;
			num3 = 16;
		}
		while (num2 <= num3);
		lstColors.Items.Clear();
		lstForeColor.Items.Clear();
		string[] names = Enum.GetNames(typeof(KnownColor));
		foreach (string name in names)
		{
			Color color = Color.FromName(name);
			if (!color.IsSystemColor)
			{
				lstColors.Items.Add(color);
				lstForeColor.Items.Add(color);
			}
		}
		lstSizes.SelectedIndex = 0;
		cmbFontStyles.SelectedItem = "Regular";
		lstColors.SelectedItem = Color.Transparent;
		lstForeColor.SelectedItem = Color.Black;
		lstFonts.SelectedItem = "Verdana";
		if (_MyGrid.Col <= 0)
		{
			chkAlternateRows.Enabled = true;
		}
		else
		{
			chkAlternateRows.Enabled = false;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			FontStyle style = default(FontStyle);
			if (Operators.CompareString(cmbFontStyles.SelectedItem.ToString(), "Bold", TextCompare: false) == 0)
			{
				style = FontStyle.Bold;
			}
			else if (Operators.CompareString(cmbFontStyles.SelectedItem.ToString(), "Italic", TextCompare: false) == 0)
			{
				style = FontStyle.Italic;
			}
			else if (Operators.CompareString(cmbFontStyles.SelectedItem.ToString(), "Regular", TextCompare: false) == 0)
			{
				style = FontStyle.Regular;
			}
			else if (Operators.CompareString(cmbFontStyles.SelectedItem.ToString(), "Strikeout", TextCompare: false) == 0)
			{
				style = FontStyle.Strikeout;
			}
			else if (Operators.CompareString(cmbFontStyles.SelectedItem.ToString(), "Underline", TextCompare: false) == 0)
			{
				style = FontStyle.Underline;
			}
			FontFamily family = new FontFamily(lstFonts.SelectedItem.ToString());
			Font font = new Font(family, Conversions.ToSingle(lstSizes.SelectedItem.ToString()), style);
			Color color = default(Color);
			Color.FromName(lstColors.SelectedItem.ToString());
			Color color2 = default(Color);
			if (_MyGrid.Col <= 0)
			{
				if (_MyGrid.RootTable != null)
				{
					foreach (GridEXColumn column in _MyGrid.RootTable.Columns)
					{
						column.CellStyle.Reset();
						if (chkAlternateRows.Checked)
						{
							GridEXFormatStyle alternatingRowFormatStyle = _MyGrid.AlternatingRowFormatStyle;
							object selectedItem = lstColors.SelectedItem;
							alternatingRowFormatStyle.BackColor = ((selectedItem != null) ? ((Color)selectedItem) : color2);
						}
						else
						{
							GridEXFormatStyle cellStyle = column.CellStyle;
							object selectedItem2 = lstColors.SelectedItem;
							cellStyle.BackColor = ((selectedItem2 != null) ? ((Color)selectedItem2) : color2);
						}
						column.CellStyle.Font = font;
						GridEXFormatStyle cellStyle2 = column.CellStyle;
						object selectedItem3 = lstForeColor.SelectedItem;
						cellStyle2.ForeColor = ((selectedItem3 != null) ? ((Color)selectedItem3) : color2);
					}
				}
			}
			else
			{
				_MyGrid.RootTable.Columns[_MyGrid.Col].CellStyle.Font = font;
				GridEXFormatStyle cellStyle3 = _MyGrid.RootTable.Columns[_MyGrid.Col].CellStyle;
				object selectedItem4 = lstColors.SelectedItem;
				cellStyle3.BackColor = ((selectedItem4 != null) ? ((Color)selectedItem4) : color2);
				GridEXFormatStyle cellStyle4 = _MyGrid.RootTable.Columns[_MyGrid.Col].CellStyle;
				object selectedItem5 = lstForeColor.SelectedItem;
				cellStyle4.ForeColor = ((selectedItem5 != null) ? ((Color)selectedItem5) : color2);
				_MyGrid.AlternatingColors = true;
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
