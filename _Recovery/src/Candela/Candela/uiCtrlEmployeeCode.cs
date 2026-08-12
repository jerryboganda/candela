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
public class uiCtrlEmployeeCode : UserControl
{
	public delegate void KeyDownEventHandler(object sender, KeyEventArgs e);

	public delegate void Employee(uiCtrlEmployeeCode sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("txtEmployeeCode")]
	private TextBox _txtEmployeeCode;

	private string _text;

	private string _Tag;

	private int _EmployeeID;

	private string _EmployeeName;

	private int _EmployeeShopID;

	private string _EmployeeType;

	private int _FilterByShopID;

	private int _SelectedEmployeeShopID;

	private bool _ShowSalesPersonOnly;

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

	internal virtual TextBox txtEmployeeCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerCode_Resize;
			KeyEventHandler value3 = txtCustomerCode_KeyDown;
			CancelEventHandler value4 = txtCustomerCode_Validating;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.Resize -= value2;
				_txtEmployeeCode.KeyDown -= value3;
				_txtEmployeeCode.Validating -= value4;
			}
			_txtEmployeeCode = value;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.Resize += value2;
				_txtEmployeeCode.KeyDown += value3;
				_txtEmployeeCode.Validating += value4;
			}
		}
	}

	public override string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			txtEmployeeCode.Text = value;
		}
	}

	public new string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
			txtEmployeeCode.Tag = value;
		}
	}

	public int EmployeeID
	{
		get
		{
			return _EmployeeID;
		}
		set
		{
			_EmployeeID = value;
		}
	}

	public string EmployeeName
	{
		get
		{
			return _EmployeeName;
		}
		set
		{
			_EmployeeName = value;
		}
	}

	public int EmployeeShopID
	{
		get
		{
			return _EmployeeShopID;
		}
		set
		{
			_EmployeeShopID = value;
		}
	}

	public string EmployeeType
	{
		get
		{
			return _EmployeeType;
		}
		set
		{
			_EmployeeType = value;
		}
	}

	public int FilterByShopID
	{
		get
		{
			return _FilterByShopID;
		}
		set
		{
			_FilterByShopID = value;
		}
	}

	public int SelectedCustomerShopID
	{
		get
		{
			return _SelectedEmployeeShopID;
		}
		set
		{
			_SelectedEmployeeShopID = value;
		}
	}

	public bool ShowSalesPersonOnly
	{
		get
		{
			return _ShowSalesPersonOnly;
		}
		set
		{
			_ShowSalesPersonOnly = value;
		}
	}

	[method: DebuggerNonUserCode]
	public new event KeyDownEventHandler KeyDown;

	[method: DebuggerNonUserCode]
	public event Employee GetEmployee;

	public uiCtrlEmployeeCode()
	{
		__ENCAddToList(this);
		_text = string.Empty;
		_ShowSalesPersonOnly = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlEmployeeCode));
		this.btnHelp = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.txtEmployeeCode = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		System.Drawing.Point location = new System.Drawing.Point(143, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		System.Drawing.Size size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 13;
		this.btnHelp.TabStop = false;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.txtEmployeeCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtEmployeeCode;
		location = new System.Drawing.Point(0, 0);
		textBox.Location = location;
		this.txtEmployeeCode.MaxLength = 50;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		System.Windows.Forms.TextBox textBox2 = this.txtEmployeeCode;
		size = new System.Drawing.Size(143, 20);
		textBox2.Size = size;
		this.txtEmployeeCode.TabIndex = 14;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.txtEmployeeCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlEmployeeCode";
		size = new System.Drawing.Size(163, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp()
	{
		frmEmployeeHelp frmEmployeeHelp2 = new frmEmployeeHelp();
		frmEmployeeHelp2.ShowInTaskbar = false;
		ModUtlGlobalFunctions.ApplyStyleSheet(frmEmployeeHelp2, frmEmployeeHelp2.Name);
		frmEmployeeHelp2.FilterByShopID = _FilterByShopID;
		frmEmployeeHelp2.ShowSalesPersonOnly = _ShowSalesPersonOnly;
		frmEmployeeHelp2.ShowDialog();
		if (frmEmployeeHelp2.Tag != null)
		{
			Text = Conversions.ToString(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee Code"].Value);
			EmployeeID = Conversions.ToInteger(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee ID"].Value);
			EmployeeName = Conversions.ToString(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee Name"].Value);
			EmployeeShopID = Conversions.ToInteger(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop ID"].Value);
			EmployeeType = Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectEqual(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Is Sales Person"].Value, "1", TextCompare: false), "Salesperson", "Non Sale Person"));
			GetEmployee?.Invoke(this);
			KeyEventArgs e = new KeyEventArgs(Keys.Return);
			KeyDown?.Invoke(txtEmployeeCode, e);
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			ShowHelp();
		}
		else if (e.KeyCode == Keys.Return)
		{
			KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}
	}

	private void txtCustomerCode_Resize(object sender, EventArgs e)
	{
		Height = txtEmployeeCode.Size.Height;
	}

	public void txtCustomerCode_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(Text.Trim(), txtEmployeeCode.Text.Trim(), TextCompare: false) == 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()];
		dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop Employee Code]='" + Strings.Trim(txtEmployeeCode.Text.Replace("'", "''")) + "'");
		dataView = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("[Shop Employee Code] = '" + txtEmployeeCode.Text.Trim().Replace("'", "''").ToString(), "'"), Interaction.IIf(_FilterByShopID > 0, " AND [Shop ID] =" + Conversions.ToString(_FilterByShopID) + "", ""))));
		if (dataView.Count <= 0)
		{
			if (txtEmployeeCode.Text.Length > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Invalid Salesperson Code");
			}
			EmployeeID = 0;
			Text = "";
			EmployeeName = "";
			EmployeeType = "";
			SelectedCustomerShopID = 0;
			txtEmployeeCode.Focus();
		}
		else
		{
			EmployeeID = Conversions.ToInteger(dataView[0]["Shop Employee ID"].ToString());
			Text = dataView[0]["Shop Employee Code"].ToString();
			EmployeeName = dataView[0]["Shop Employee Name"].ToString();
			SelectedCustomerShopID = Conversions.ToInteger(dataView[0]["Shop ID"].ToString());
			EmployeeShopID = Conversions.ToInteger(dataView[0]["Shop ID"].ToString());
			EmployeeType = Conversions.ToString(Interaction.IIf(Operators.CompareString(dataView[0]["Is Sales Person"].ToString(), "1", TextCompare: false) == 0, "Salesperson", "Non Sale Person"));
			if ((ShowSalesPersonOnly && Operators.CompareString(EmployeeType, "Salesperson", TextCompare: false) != 0) ? true : false)
			{
				if (txtEmployeeCode.Text.Length > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Invalid Salesperson Code");
				}
				EmployeeID = 0;
				Text = "";
				EmployeeName = "";
				EmployeeType = "";
				SelectedCustomerShopID = 0;
				txtEmployeeCode.Focus();
			}
		}
		GetEmployee?.Invoke(this);
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			txtCustomerCode_KeyDown(Keys.F1, new KeyEventArgs(Keys.F1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public new void Focus()
	{
		txtEmployeeCode.Focus();
	}
}
