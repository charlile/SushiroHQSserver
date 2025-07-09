using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
namespace PublicLibrary
{
    public class FlagToDataTable
    {
        public DataTable toTable(int OperatorFlag,string OperatorFlagDesc)
        {
            DataTable dtflag = new DataTable();
            
            dtflag.Columns.Add("OperatorFlag");

            dtflag.Columns.Add("OperatorFlagDesc");
            
            DataRow dr = dtflag.NewRow();
            
            dr["OperatorFlag"] = OperatorFlag;
            
            dr["OperatorFlagDesc"] = OperatorFlagDesc;

            dtflag.Rows.Add(dr);

            dtflag.AcceptChanges();
            
            return dtflag;
        }

        public DataTable toTable(int OperatorFlag, string OperatorFlagDesc, string SERIALCD, string GIFTYP, string GIFAMT)
        {
            DataTable dtflag = new DataTable();

            dtflag.Columns.Add("OperatorFlag");

            dtflag.Columns.Add("OperatorFlagDesc");

            dtflag.Columns.Add("SERIALCD");

            dtflag.Columns.Add("GIFTYP");

            dtflag.Columns.Add("GIFAMT");

            DataRow dr = dtflag.NewRow();

            dr["OperatorFlag"] = OperatorFlag;

            dr["OperatorFlagDesc"] = OperatorFlagDesc;

            dr["SERIALCD"] = SERIALCD;

            dr["GIFTYP"] = GIFTYP;

            dr["GIFAMT"] = GIFAMT;

            dtflag.Rows.Add(dr);

            dtflag.AcceptChanges();

            return dtflag;
        }
    }
}
