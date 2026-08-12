using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public sealed class frmImageViewer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("pbImage")]
	private PictureBox _pbImage;

	private Image _imageSource;

	internal PictureBox pbImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbImage = value;
		}
	}

	public Image ImageSource
	{
		get
		{
			return _imageSource;
		}
		set
		{
			_imageSource = value;
		}
	}

	[DebuggerNonUserCode]
	public frmImageViewer()
	{
		base.KeyDown += frmImageViewer_KeyDown;
		base.Load += frmImageViewer_Load;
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
		this.pbImage = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.pbImage).BeginInit();
		this.SuspendLayout();
		this.pbImage.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.PictureBox pictureBox = this.pbImage;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		pictureBox.Location = location;
		this.pbImage.Name = "pbImage";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbImage;
		System.Drawing.Size size = new System.Drawing.Size(294, 268);
		pictureBox2.Size = size;
		this.pbImage.TabIndex = 0;
		this.pbImage.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(294, 268);
		this.ClientSize = size;
		this.Controls.Add(this.pbImage);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmImageViewer";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.pbImage).EndInit();
		this.ResumeLayout(false);
	}

	private void frmImageViewer_KeyDown(object sender, KeyEventArgs e)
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

	private void frmImageViewer_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			if (_imageSource == null)
			{
				return;
			}
			pbImage.BackgroundImage = _imageSource;
			pbImage.BackgroundImageLayout = ImageLayout.Center;
			if ((pbImage.BackgroundImage.Height > 300) | (pbImage.BackgroundImage.Width > 300))
			{
				if (pbImage.BackgroundImage.Height > pbImage.BackgroundImage.Width)
				{
					Height = pbImage.BackgroundImage.Height;
					pbImage.Height = pbImage.BackgroundImage.Height;
					Width = pbImage.BackgroundImage.Height;
					pbImage.Width = pbImage.BackgroundImage.Height;
				}
				else if (pbImage.BackgroundImage.Width > pbImage.BackgroundImage.Height)
				{
					Height = pbImage.BackgroundImage.Width;
					pbImage.Height = pbImage.BackgroundImage.Width;
					Width = pbImage.BackgroundImage.Width;
					pbImage.Width = pbImage.BackgroundImage.Width;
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
}
