using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAttributeSelection : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnReset")]
	private Button _btnReset;

	[AccessedThroughProperty("chkGender")]
	private CheckBox _chkGender;

	[AccessedThroughProperty("chkLifeType")]
	private CheckBox _chkLifeType;

	[AccessedThroughProperty("chkCalSeason")]
	private CheckBox _chkCalSeason;

	[AccessedThroughProperty("chkValueAddition")]
	private CheckBox _chkValueAddition;

	[AccessedThroughProperty("chkSubCategory")]
	private CheckBox _chkSubCategory;

	[AccessedThroughProperty("chkCategory")]
	private CheckBox _chkCategory;

	[AccessedThroughProperty("chkProdGroup")]
	private CheckBox _chkProdGroup;

	[AccessedThroughProperty("chkAgeGroup")]
	private CheckBox _chkAgeGroup;

	[AccessedThroughProperty("chkPackagingCode")]
	private CheckBox _chkPackagingCode;

	[AccessedThroughProperty("chkPurchaseType")]
	private CheckBox _chkPurchaseType;

	[AccessedThroughProperty("chkManufactureType")]
	private CheckBox _chkManufactureType;

	[AccessedThroughProperty("chkAcquireType")]
	private CheckBox _chkAcquireType;

	[AccessedThroughProperty("chkCostType")]
	private CheckBox _chkCostType;

	[AccessedThroughProperty("chkLineItem")]
	private CheckBox _chkLineItem;

	[AccessedThroughProperty("chkSupplier")]
	private CheckBox _chkSupplier;

	[AccessedThroughProperty("chkConversionFactor")]
	private CheckBox _chkConversionFactor;

	[AccessedThroughProperty("chkHSCode")]
	private CheckBox _chkHSCode;

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual Button btnReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnReset != null)
			{
				_btnReset.Click -= value2;
			}
			_btnReset = value;
			if (_btnReset != null)
			{
				_btnReset.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGender = value;
		}
	}

	internal virtual CheckBox chkLifeType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLifeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkLifeType = value;
		}
	}

	internal virtual CheckBox chkCalSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCalSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCalSeason = value;
		}
	}

	internal virtual CheckBox chkValueAddition
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkValueAddition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkValueAddition = value;
		}
	}

	internal virtual CheckBox chkSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubCategory = value;
		}
	}

	internal virtual CheckBox chkCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCategory = value;
		}
	}

	internal virtual CheckBox chkProdGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProdGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProdGroup = value;
		}
	}

	internal virtual CheckBox chkAgeGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAgeGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAgeGroup = value;
		}
	}

	internal virtual CheckBox chkPackagingCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPackagingCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPackagingCode = value;
		}
	}

	internal virtual CheckBox chkPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseType = value;
		}
	}

	internal virtual CheckBox chkManufactureType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkManufactureType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkManufactureType = value;
		}
	}

	internal virtual CheckBox chkAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAcquireType = value;
		}
	}

	internal virtual CheckBox chkCostType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCostType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCostType = value;
		}
	}

	internal virtual CheckBox chkLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkLineItem = value;
		}
	}

	internal virtual CheckBox chkSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSupplier = value;
		}
	}

	internal virtual CheckBox chkConversionFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkConversionFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkConversionFactor = value;
		}
	}

	internal virtual CheckBox chkHSCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHSCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHSCode = value;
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
		this.btnClose = new System.Windows.Forms.Button();
		this.btnReset = new System.Windows.Forms.Button();
		this.chkGender = new System.Windows.Forms.CheckBox();
		this.chkLifeType = new System.Windows.Forms.CheckBox();
		this.chkCalSeason = new System.Windows.Forms.CheckBox();
		this.chkValueAddition = new System.Windows.Forms.CheckBox();
		this.chkSubCategory = new System.Windows.Forms.CheckBox();
		this.chkCategory = new System.Windows.Forms.CheckBox();
		this.chkProdGroup = new System.Windows.Forms.CheckBox();
		this.chkAgeGroup = new System.Windows.Forms.CheckBox();
		this.chkPackagingCode = new System.Windows.Forms.CheckBox();
		this.chkPurchaseType = new System.Windows.Forms.CheckBox();
		this.chkManufactureType = new System.Windows.Forms.CheckBox();
		this.chkAcquireType = new System.Windows.Forms.CheckBox();
		this.chkCostType = new System.Windows.Forms.CheckBox();
		this.chkLineItem = new System.Windows.Forms.CheckBox();
		this.chkSupplier = new System.Windows.Forms.CheckBox();
		this.chkConversionFactor = new System.Windows.Forms.CheckBox();
		this.chkHSCode = new System.Windows.Forms.CheckBox();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnClose;
		System.Drawing.Point location = new System.Drawing.Point(231, 225);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		System.Drawing.Size size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnClose.TabIndex = 0;
		this.btnClose.Text = "Ok";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnReset;
		location = new System.Drawing.Point(135, 225);
		button3.Location = location;
		this.btnReset.Name = "btnReset";
		System.Windows.Forms.Button button4 = this.btnReset;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnReset.TabIndex = 1;
		this.btnReset.Text = "Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.chkGender.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox = this.chkGender;
		location = new System.Drawing.Point(196, 99);
		checkBox.Location = location;
		this.chkGender.Name = "chkGender";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGender;
		size = new System.Drawing.Size(103, 17);
		checkBox2.Size = size;
		this.chkGender.TabIndex = 2;
		this.chkGender.Tag = "Product Gender";
		this.chkGender.Text = "Gender";
		this.chkGender.UseVisualStyleBackColor = false;
		this.chkLifeType.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox3 = this.chkLifeType;
		location = new System.Drawing.Point(29, 135);
		checkBox3.Location = location;
		this.chkLifeType.Name = "chkLifeType";
		System.Windows.Forms.CheckBox checkBox4 = this.chkLifeType;
		size = new System.Drawing.Size(160, 17);
		checkBox4.Size = size;
		this.chkLifeType.TabIndex = 3;
		this.chkLifeType.Tag = "Life Type";
		this.chkLifeType.Text = "Life Type";
		this.chkLifeType.UseVisualStyleBackColor = false;
		this.chkCalSeason.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCalSeason;
		location = new System.Drawing.Point(28, 99);
		checkBox5.Location = location;
		this.chkCalSeason.Name = "chkCalSeason";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCalSeason;
		size = new System.Drawing.Size(160, 17);
		checkBox6.Size = size;
		this.chkCalSeason.TabIndex = 4;
		this.chkCalSeason.Tag = "Calender Season";
		this.chkCalSeason.Text = "Calender Season";
		this.chkCalSeason.UseVisualStyleBackColor = false;
		this.chkValueAddition.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox7 = this.chkValueAddition;
		location = new System.Drawing.Point(329, 99);
		checkBox7.Location = location;
		this.chkValueAddition.Name = "chkValueAddition";
		System.Windows.Forms.CheckBox checkBox8 = this.chkValueAddition;
		size = new System.Drawing.Size(114, 17);
		checkBox8.Size = size;
		this.chkValueAddition.TabIndex = 7;
		this.chkValueAddition.Tag = "Value Addition";
		this.chkValueAddition.Text = "Value Addition";
		this.chkValueAddition.UseVisualStyleBackColor = false;
		this.chkSubCategory.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox9 = this.chkSubCategory;
		location = new System.Drawing.Point(329, 25);
		checkBox9.Location = location;
		this.chkSubCategory.Name = "chkSubCategory";
		System.Windows.Forms.CheckBox checkBox10 = this.chkSubCategory;
		size = new System.Drawing.Size(110, 17);
		checkBox10.Size = size;
		this.chkSubCategory.TabIndex = 6;
		this.chkSubCategory.Tag = "Sub Category";
		this.chkSubCategory.Text = "Sub Category";
		this.chkSubCategory.UseVisualStyleBackColor = false;
		this.chkCategory.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCategory;
		location = new System.Drawing.Point(196, 25);
		checkBox11.Location = location;
		this.chkCategory.Name = "chkCategory";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCategory;
		size = new System.Drawing.Size(110, 17);
		checkBox12.Size = size;
		this.chkCategory.TabIndex = 5;
		this.chkCategory.Tag = "Category";
		this.chkCategory.Text = "Category";
		this.chkCategory.UseVisualStyleBackColor = false;
		this.chkProdGroup.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox13 = this.chkProdGroup;
		location = new System.Drawing.Point(28, 61);
		checkBox13.Location = location;
		this.chkProdGroup.Name = "chkProdGroup";
		System.Windows.Forms.CheckBox checkBox14 = this.chkProdGroup;
		size = new System.Drawing.Size(148, 17);
		checkBox14.Size = size;
		this.chkProdGroup.TabIndex = 10;
		this.chkProdGroup.Tag = "Product Group";
		this.chkProdGroup.Text = "Product Group";
		this.chkProdGroup.UseVisualStyleBackColor = false;
		this.chkAgeGroup.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox15 = this.chkAgeGroup;
		location = new System.Drawing.Point(196, 61);
		checkBox15.Location = location;
		this.chkAgeGroup.Name = "chkAgeGroup";
		System.Windows.Forms.CheckBox checkBox16 = this.chkAgeGroup;
		size = new System.Drawing.Size(119, 17);
		checkBox16.Size = size;
		this.chkAgeGroup.TabIndex = 9;
		this.chkAgeGroup.Tag = "Age Group";
		this.chkAgeGroup.Text = "Age Group";
		this.chkAgeGroup.UseVisualStyleBackColor = false;
		this.chkPackagingCode.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox17 = this.chkPackagingCode;
		location = new System.Drawing.Point(329, 61);
		checkBox17.Location = location;
		this.chkPackagingCode.Name = "chkPackagingCode";
		System.Windows.Forms.CheckBox checkBox18 = this.chkPackagingCode;
		size = new System.Drawing.Size(125, 17);
		checkBox18.Size = size;
		this.chkPackagingCode.TabIndex = 8;
		this.chkPackagingCode.Tag = "Packaging Code";
		this.chkPackagingCode.Text = "Packaging Code";
		this.chkPackagingCode.UseVisualStyleBackColor = false;
		this.chkPurchaseType.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox19 = this.chkPurchaseType;
		location = new System.Drawing.Point(330, 137);
		checkBox19.Location = location;
		this.chkPurchaseType.Name = "chkPurchaseType";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPurchaseType;
		size = new System.Drawing.Size(118, 17);
		checkBox20.Size = size;
		this.chkPurchaseType.TabIndex = 13;
		this.chkPurchaseType.Tag = "Purchase Type";
		this.chkPurchaseType.Text = "Purchase Type";
		this.chkPurchaseType.UseVisualStyleBackColor = false;
		this.chkManufactureType.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox21 = this.chkManufactureType;
		location = new System.Drawing.Point(29, 169);
		checkBox21.Location = location;
		this.chkManufactureType.Name = "chkManufactureType";
		System.Windows.Forms.CheckBox checkBox22 = this.chkManufactureType;
		size = new System.Drawing.Size(148, 17);
		checkBox22.Size = size;
		this.chkManufactureType.TabIndex = 12;
		this.chkManufactureType.Tag = "Manufacture Type";
		this.chkManufactureType.Text = "Manufacture Type";
		this.chkManufactureType.UseVisualStyleBackColor = false;
		this.chkAcquireType.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox23 = this.chkAcquireType;
		location = new System.Drawing.Point(196, 135);
		checkBox23.Location = location;
		this.chkAcquireType.Name = "chkAcquireType";
		System.Windows.Forms.CheckBox checkBox24 = this.chkAcquireType;
		size = new System.Drawing.Size(131, 17);
		checkBox24.Size = size;
		this.chkAcquireType.TabIndex = 11;
		this.chkAcquireType.Tag = "Acquire Type";
		this.chkAcquireType.Text = "Acquire Type";
		this.chkAcquireType.UseVisualStyleBackColor = false;
		this.chkCostType.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox25 = this.chkCostType;
		location = new System.Drawing.Point(197, 170);
		checkBox25.Location = location;
		this.chkCostType.Name = "chkCostType";
		System.Windows.Forms.CheckBox checkBox26 = this.chkCostType;
		size = new System.Drawing.Size(116, 17);
		checkBox26.Size = size;
		this.chkCostType.TabIndex = 14;
		this.chkCostType.Tag = "Cost Type";
		this.chkCostType.Text = "Cost Type";
		this.chkCostType.UseVisualStyleBackColor = false;
		this.chkLineItem.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox27 = this.chkLineItem;
		location = new System.Drawing.Point(28, 25);
		checkBox27.Location = location;
		this.chkLineItem.Name = "chkLineItem";
		System.Windows.Forms.CheckBox checkBox28 = this.chkLineItem;
		size = new System.Drawing.Size(122, 17);
		checkBox28.Size = size;
		this.chkLineItem.TabIndex = 15;
		this.chkLineItem.Tag = "Line Item";
		this.chkLineItem.Text = "Line Item";
		this.chkLineItem.UseVisualStyleBackColor = false;
		this.chkSupplier.AutoSize = true;
		this.chkSupplier.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox29 = this.chkSupplier;
		location = new System.Drawing.Point(330, 171);
		checkBox29.Location = location;
		this.chkSupplier.Name = "chkSupplier";
		System.Windows.Forms.CheckBox checkBox30 = this.chkSupplier;
		size = new System.Drawing.Size(64, 17);
		checkBox30.Size = size;
		this.chkSupplier.TabIndex = 16;
		this.chkSupplier.Tag = "Supplier";
		this.chkSupplier.Text = "Supplier";
		this.chkSupplier.UseVisualStyleBackColor = false;
		this.chkConversionFactor.AutoSize = true;
		this.chkConversionFactor.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox31 = this.chkConversionFactor;
		location = new System.Drawing.Point(29, 202);
		checkBox31.Location = location;
		this.chkConversionFactor.Name = "chkConversionFactor";
		System.Windows.Forms.CheckBox checkBox32 = this.chkConversionFactor;
		size = new System.Drawing.Size(112, 17);
		checkBox32.Size = size;
		this.chkConversionFactor.TabIndex = 17;
		this.chkConversionFactor.Tag = "Conversion Factor";
		this.chkConversionFactor.Text = "Conversion Factor";
		this.chkConversionFactor.UseVisualStyleBackColor = false;
		this.chkHSCode.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox33 = this.chkHSCode;
		location = new System.Drawing.Point(196, 202);
		checkBox33.Location = location;
		this.chkHSCode.Name = "chkHSCode";
		System.Windows.Forms.CheckBox checkBox34 = this.chkHSCode;
		size = new System.Drawing.Size(116, 17);
		checkBox34.Size = size;
		this.chkHSCode.TabIndex = 18;
		this.chkHSCode.Tag = "HS Code";
		this.chkHSCode.Text = "HS Code";
		this.chkHSCode.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(477, 267);
		this.ClientSize = size;
		this.Controls.Add(this.chkHSCode);
		this.Controls.Add(this.chkConversionFactor);
		this.Controls.Add(this.chkSupplier);
		this.Controls.Add(this.chkLineItem);
		this.Controls.Add(this.chkCostType);
		this.Controls.Add(this.chkPurchaseType);
		this.Controls.Add(this.chkManufactureType);
		this.Controls.Add(this.chkAcquireType);
		this.Controls.Add(this.chkProdGroup);
		this.Controls.Add(this.chkAgeGroup);
		this.Controls.Add(this.chkPackagingCode);
		this.Controls.Add(this.chkValueAddition);
		this.Controls.Add(this.chkSubCategory);
		this.Controls.Add(this.chkCategory);
		this.Controls.Add(this.chkCalSeason);
		this.Controls.Add(this.chkLifeType);
		this.Controls.Add(this.chkGender);
		this.Controls.Add(this.btnReset);
		this.Controls.Add(this.btnClose);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAttributeSelection";
		this.Text = "Attribute Selection";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ResetControl();
		ModUtlVariables.gstrSelectedAttribute = "";
	}

	private void ResetControl()
	{
		foreach (Control control in Controls)
		{
			if (control is CheckBox)
			{
				CheckBox checkBox = (CheckBox)control;
				checkBox.Checked = false;
			}
		}
	}

	public frmAttributeSelection()
	{
		base.Load += frmAttributeSelection_Load;
		base.FormClosing += frmAttributeSelection_FormClosing;
		__ENCAddToList(this);
		InitializeComponent();
		ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString()] == null)
		{
			MessageBox.Show("Attribute grouping collection is not filled. Please change setting at system configuration, check the 'Bypass Attribute Collection' and re-login");
			ModUtlVariables.gstrSelectedAttribute = "";
			Close();
			return;
		}
		ModUtlVariables.gstrSelectedAttribute = "";
		if (chkLineItem.Checked)
		{
			ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkLineItem.Tag);
		}
		if (chkCategory.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkCategory.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkCategory.Tag);
			}
		}
		if (chkSubCategory.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkSubCategory.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkSubCategory.Tag);
			}
		}
		if (chkProdGroup.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkProdGroup.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkProdGroup.Tag);
			}
		}
		if (chkAgeGroup.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkAgeGroup.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkAgeGroup.Tag);
			}
		}
		if (chkPackagingCode.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkPackagingCode.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkPackagingCode.Tag);
			}
		}
		if (chkCalSeason.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkCalSeason.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkCalSeason.Tag);
			}
		}
		if (chkGender.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkGender.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkGender.Tag);
			}
		}
		if (chkValueAddition.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkValueAddition.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkValueAddition.Tag);
			}
		}
		if (chkLifeType.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkLifeType.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkLifeType.Tag);
			}
		}
		if (chkAcquireType.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkAcquireType.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkAcquireType.Tag);
			}
		}
		if (chkPurchaseType.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkPurchaseType.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkPurchaseType.Tag);
			}
		}
		if (chkManufactureType.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkManufactureType.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkManufactureType.Tag);
			}
		}
		if (chkCostType.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkCostType.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkCostType.Tag);
			}
		}
		if (chkSupplier.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkSupplier.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkSupplier.Tag);
			}
		}
		if (chkConversionFactor.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkConversionFactor.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkConversionFactor.Tag);
			}
		}
		if (chkHSCode.Checked)
		{
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(Operators.ConcatenateObject(ModUtlVariables.gstrSelectedAttribute + ",", chkHSCode.Tag));
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = Conversions.ToString(chkHSCode.Tag);
			}
		}
		Close();
	}

	private void frmAttributeSelection_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	private void frmAttributeSelection_Load(object sender, EventArgs e)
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
		setAttributeConfiguration();
	}

	public string setAttributeConfiguration()
	{
		chkAgeGroup.Text = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
		chkGender.Text = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
		chkLifeType.Text = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
		chkPackagingCode.Text = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
		chkValueAddition.Text = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
		chkAgeGroup.Tag = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
		chkGender.Tag = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
		chkLifeType.Tag = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
		chkPackagingCode.Tag = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
		chkValueAddition.Tag = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
		string result = default(string);
		return result;
	}
}
