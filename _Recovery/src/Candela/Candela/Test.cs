using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class Test : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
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
			_Button1 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	[DebuggerNonUserCode]
	public Test()
	{
		base.Load += Test_Load;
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
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(12, 212);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(829, 243);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(12, 52);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(245, 35);
		button2.Size = size;
		this.Button1.TabIndex = 6;
		this.Button1.Text = "Create Category In Message Queue";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(12, 93);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(245, 35);
		button4.Size = size;
		this.Button2.TabIndex = 6;
		this.Button2.Text = "Get Category From Queue and Insert into DB";
		this.Button2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(952, 467);
		this.ClientSize = size;
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.grdAllRecords);
		this.Name = "Test";
		this.Text = "Test";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	private void Test_Load(object sender, EventArgs e)
	{
		UpdateVialandAmp();
		updateMlXAmp();
	}

	private void UpdateVialandAmp()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		try
		{
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable("Select age_group_id,field_name from tbldefagegroups");
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " field_name not like '%X%' ");
			foreach (DataRowView item in filterDataFromDataTable)
			{
				string text2 = item[1].ToString();
				if (text2.Contains("Vial"))
				{
					item[1] = Strings.Replace(text2, "Vial", "");
				}
				else if (text2.Contains("Amp"))
				{
					item[1] = Strings.Replace(text2, "Amp", "");
				}
				else if (text2.Contains("'s"))
				{
					item[1] = Strings.Replace(text2, "'s", "");
				}
				else if (text2.Contains("inj"))
				{
					item[1] = Strings.Replace(text2, "inj", "");
				}
				else if (text2.Contains("Pre filled Pen"))
				{
					item[1] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.Trim(Strings.Replace(text2, "Pre filled Pen", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(text2, "Pre filled Pen", "")))));
				}
				else if (text2.Contains("gm") | text2.Contains("mg") | text2.Contains("Doses") | text2.Contains("oz") | text2.Contains("Liter"))
				{
					item[1] = text2.Replace(text2, "1");
				}
			}
			foreach (DataRowView item2 in filterDataFromDataTable)
			{
				text = "UPDATE tbldefagegroups SET  comments = N'" + Strings.Trim(item2[1].ToString()) + "' Where age_group_id = " + item2[0].ToString() + " ";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			}
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void updateMlXAmp()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		try
		{
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable("Select age_group_id,field_name from tbldefagegroups where field_name like '%X%' or  field_name like '%ml%' ");
			int num = default(int);
			int num2 = default(int);
			foreach (DataRow row in dataTable.Rows)
			{
				string text2 = row[1].ToString();
				string[] array = text2.Split('x');
				if (array.Length > 1)
				{
					if (array[0].Contains("Jar") & array[1].Contains("'s"))
					{
						num = Convert.ToInt32(Strings.Trim(Strings.Replace(array[0], "Jar", Conversions.ToString(1))));
						num2 = Convert.ToInt32(Strings.Trim(Strings.Replace(array[1], "'s", "")));
					}
					else if (array[0].Contains("Jar") & array[1].Contains("gm"))
					{
						num = Convert.ToInt32(Strings.Trim(Strings.Replace(array[0], "Jar", Conversions.ToString(1))));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], "1")));
					}
					else if (array[0].Contains("Jar") & array[1].Contains("mg"))
					{
						num = Convert.ToInt32(Strings.Trim(Strings.Replace(array[0], "Jar", Conversions.ToString(1))));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], "1")));
					}
					else if (array[1].Contains("'s"))
					{
						num = Convert.ToInt32(Strings.Trim(array[0]));
						num2 = Convert.ToInt32(Strings.Trim(Strings.Replace(array[1], "'s", "")));
					}
					else if (array[0].Contains("ml"))
					{
						num = Convert.ToInt32(Strings.Trim(array[0].Replace(array[0], Conversions.ToString(1))));
						num2 = Convert.ToInt32(Strings.Trim(Strings.Replace(array[1], "Amp", "")));
					}
					else if (array[0].Contains("Amp"))
					{
						num = Convert.ToInt32(Strings.Trim(Strings.Replace(array[0], "Amp", "")));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[0].Contains("ml"))
					{
						num = Convert.ToInt32(Strings.Trim(array[0].Replace(array[0], Conversions.ToString(1))));
						num2 = Convert.ToInt32(Strings.Trim(Strings.Replace(array[1], "Vial", "")));
					}
					else if (array[0].Contains("Vial"))
					{
						num = Convert.ToInt32(Strings.Trim(Strings.Replace(array[0], "Vial", "")));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[0].Contains("Pre filled Pen"))
					{
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.Trim(Strings.Replace(array[0], "Pre filled Pen", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(array[0], "Pre filled Pen", "")))));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[0].Contains("Cartridges"))
					{
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(Strings.Trim(Strings.Replace(array[0], "Cartridges", "")), "", TextCompare: false) == 0, 1, Strings.Trim(Strings.Replace(array[0], "Cartridges", "")))));
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[1].Contains("cm"))
					{
						num = Convert.ToInt32(array[0].Trim());
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[1].Contains("gm"))
					{
						num = Convert.ToInt32(array[0].Trim());
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					else if (array[1].Contains("ml"))
					{
						num = Convert.ToInt32(array[0].Trim());
						num2 = Convert.ToInt32(Strings.Trim(array[1].Replace(array[1], Conversions.ToString(1))));
					}
					row[1] = checked(num * num2);
				}
				else
				{
					row[1] = Strings.Trim(text2.Replace(text2, Conversions.ToString(1)));
				}
			}
			foreach (DataRow row2 in dataTable.Rows)
			{
				text = "UPDATE tbldefagegroups SET  comments = N'" + Strings.Trim(row2[1].ToString()) + "' Where age_group_id = " + row2[0].ToString() + " ";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			}
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}
}
