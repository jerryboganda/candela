using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlAddSupplier : UserControl
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnAddSupplier")]
	private Button _btnAddSupplier;

	private ComboBox _SupplierCombo;

	internal virtual Button btnAddSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddSupplier_Click;
			if (_btnAddSupplier != null)
			{
				_btnAddSupplier.Click -= value2;
			}
			_btnAddSupplier = value;
			if (_btnAddSupplier != null)
			{
				_btnAddSupplier.Click += value2;
			}
		}
	}

	public ComboBox SupplierCombo
	{
		get
		{
			return _SupplierCombo;
		}
		set
		{
			_SupplierCombo = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event EventHandler SupplierAdded;

	[DebuggerNonUserCode]
	public uiCtrlAddSupplier()
	{
		__ENCAddToList(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlAddSupplier));
		this.btnAddSupplier = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.btnAddSupplier.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddSupplier.BackgroundImage");
		this.btnAddSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
		this.btnAddSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddSupplier.ImageKey = "Help.ico";
		System.Windows.Forms.Button button = this.btnAddSupplier;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		button.Location = location;
		this.btnAddSupplier.Name = "btnAddSupplier";
		System.Windows.Forms.Button button2 = this.btnAddSupplier;
		System.Drawing.Size size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnAddSupplier.TabIndex = 13;
		this.btnAddSupplier.TabStop = false;
		this.btnAddSupplier.Tag = "HideText";
		this.btnAddSupplier.Text = " F";
		this.btnAddSupplier.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.btnAddSupplier);
		this.Name = "uiCtrlAddSupplier";
		size = new System.Drawing.Size(20, 20);
		this.Size = size;
		this.ResumeLayout(false);
	}

	public void btnAddSupplier_Click(object sender, EventArgs e)
	{
		try
		{
			frmAddSupplier frmAddSupplier2 = new frmAddSupplier();
			frmAddSupplier2.StartPosition = FormStartPosition.CenterScreen;
			string name = MyProject.Forms.frmDefSupplier.Name;
			bool IsForm = true;
			if (!ModUtlGlobalFunctions.CanUserViewThisForm(name, ref IsForm))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
				return;
			}
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAddSupplier2, frmAddSupplier2.Name);
			if (frmAddSupplier2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			ModUtlGlobalFunctions.AddSupplierListToHashTable();
			if (_SupplierCombo != null)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
				_SupplierCombo.DisplayMember = "Supplier Name";
				_SupplierCombo.ValueMember = "Supplier ID";
				_SupplierCombo.DataSource = dataSource;
				if (_SupplierCombo.Items.Count > 0)
				{
					_SupplierCombo.SelectedIndex = 0;
				}
				SupplierAdded?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
