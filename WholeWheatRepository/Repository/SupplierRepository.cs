using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WholeWheatRepository.Helper;
using WholeWheatRepository.Models;

namespace WholeWheatRepository.Repository
{
    public class SupplierRepository
    {
        private static string _connString { get; set; }
        static SupplierRepository()
        {
            _connString = Connection.LiveConnectionString();
        }


        public static Common InsertUpdateSupplier(int PartyID, string PartyTypeID, string FirstName, string LastName, string CompanyName, string MobileNumber, string PhoneNumber, string Email, string Address, int StatusID, int PartyTypeStatus, string PartyCode)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("Sp_Party", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@pparty_id", PartyID);
                    cmd.Parameters.AddWithValue("@ppartytype_id", PartyTypeID);
                    cmd.Parameters.AddWithValue("@pparty_firstname", FirstName);
                    cmd.Parameters.AddWithValue("@pparty_lastname", LastName);
                    cmd.Parameters.AddWithValue("@pparty_companyname", CompanyName);
                    cmd.Parameters.AddWithValue("@pparty_mobilenumber", MobileNumber);
                    cmd.Parameters.AddWithValue("@pparty_email", Email);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    cmd.Parameters.AddWithValue("@pparty_address", Address);
                    cmd.Parameters.AddWithValue("@ppartytypestatus_id", PartyTypeStatus);


                    SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
                    SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pkid);
                    cmd.Parameters.Add(pDesc);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string id = pkid.Value.ToString();
                    string Desc = pDesc.Value.ToString();
                    obj = new Common();
                    obj.pFlag = id;
                    obj.pFlag_Desc = Desc;
                    return obj;
                }
            }
            catch (Exception e)
            {
                obj = new Common();
                obj.pFlag = "0";
                obj.pFlag_Desc = "An Internal Error Occurred";
                return obj;
            }
        }
        //public static Common InsertUpdateSupplier(int SupplierId, string Name, string Phone, string Email, string Cnic, string Description, string Address, int StatusID, int Suppliertype)
        //{
        //    Common obj = null;
        //    try
        //    {
        //        using (var conn = new SqlConnection(_connString))
        //        {
        //            SqlCommand cmd = new SqlCommand("sp_insertupdateSupplier", conn);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@pSupplierId", SupplierId);
        //            cmd.Parameters.AddWithValue("@pName", Name);
        //            cmd.Parameters.AddWithValue("@pPhone", Phone);
        //            cmd.Parameters.AddWithValue("@PEmail", Email);
        //            cmd.Parameters.AddWithValue("@pcnic", Cnic);
        //            cmd.Parameters.AddWithValue("@pDescription", Description);
        //            cmd.Parameters.AddWithValue("@pAddress", Address);
        //            cmd.Parameters.AddWithValue("@pStatusid", StatusID);
        //            cmd.Parameters.AddWithValue("@pSuppliertype", Suppliertype);
        //            SqlParameter pkid = new SqlParameter("@pFlag", SqlDbType.Int, 100) { Direction = ParameterDirection.Output };
        //            SqlParameter pDesc = new SqlParameter("@pFlag_Desc", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
        //            cmd.Parameters.Add(pkid);
        //            cmd.Parameters.Add(pDesc);
        //            conn.Open();
        //            cmd.ExecuteNonQuery();
        //            string id = pkid.Value.ToString();
        //            string Desc = pDesc.Value.ToString();
        //            obj = new Common();
        //            obj.pFlag = id;
        //            obj.pFlag_Desc = Desc;
        //            return obj;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        obj = new Common();
        //        obj.pFlag = "0";
        //        obj.pFlag_Desc = "An Internal Error Occurred";
        //        return obj;
        //    }
        //}
        public static List<ManageSupplier> GetSupplier(int StatusID)
        {
            ManageSupplier cus = null;
            List<ManageSupplier> mylist = new List<ManageSupplier>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("proc_supplier_Select", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", ActionType.Insert);
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            cus = new ManageSupplier();
                            cus.SupplierId = Convert.ToInt32(reader["SupplierId"]);
                            cus.Name = Convert.ToString(reader["Name"]);
                            if (reader["Phone"] == DBNull.Value)
                                cus.Phone = "";
                            else
                                cus.Phone = Convert.ToString(reader["Phone"]);
                            if (reader["Email"] == DBNull.Value)
                                cus.Email = "";
                            else
                                
                                cus.Email = Convert.ToString(reader["Email"]);
                            if (reader["Cnic"] == DBNull.Value)
                                cus.Cnic = "";
                            else
                                cus.Cnic = Convert.ToString(reader["Cnic"]);
                            if (reader["Address"] == DBNull.Value)
                                cus.Address = "";
                            else
                                cus.Address = Convert.ToString(reader["Address"]);
                            
                                cus.Email = Convert.ToString(reader["Suppliertypestatus"]);
                            if (reader["Suppliertypestatus"] == DBNull.Value)
                                cus.Suppliertypestatus = "";
                            //if (reader["Date"] == DBNull.Value)
                            //    cus.Date = Convert.ToDateTime(DateTime.Now);
                            //else
                            //    cus.Date = Convert.ToDateTime(reader["Date"]);
                            //if (reader["Description"] == DBNull.Value)
                            //    cus.Description = "";
                            //else
                            //    cus.Description = Convert.ToString(reader["Description"]);
                            //cus.Status = Convert.ToString(reader["Status"]);
                            //cus.StatusID = Convert.ToInt32(reader["StatusID"]);
                            mylist.Add(cus);
                        }
                    }
                }
                return mylist;
            }
            catch (Exception e)
            {
                cus = null;
                return mylist;
            }
        }
    }
}
