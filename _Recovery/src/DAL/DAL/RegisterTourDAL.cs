using System;
using System.Data;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class RegisterTourDAL
{
	[DebuggerNonUserCode]
	public RegisterTourDAL()
	{
	}

	public DataTable PopulateTransports()
	{
		try
		{
			string strSql = "select CBOID, " + global::Utility.Utility.gstrSystemLanguage + " from  cbotablecollection where cbotableName = 'TransportMode' ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable PopulateVisitorTypes()
	{
		try
		{
			string strSql = "select CBOID, " + global::Utility.Utility.gstrSystemLanguage + " + '   -   ' +  Comments as Name  from  cbotablecollection where cbotableName = 'VisitorType' ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable PopulateTouristAgeGroup()
	{
		try
		{
			string strSql = "select CBOID, " + global::Utility.Utility.gstrSystemLanguage + " as Name  from  cbotablecollection where cbotableName = 'TouristAgeGroup' ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
