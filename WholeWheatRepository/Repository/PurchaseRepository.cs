using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WholeWheatRepository.Models;

namespace WholeWheatRepository.Repository
{
   public class PurchaseRepository
    {
        private static string _connString { get; set; }
        static PurchaseRepository()
        {
            _connString = Connection.LiveConnectionString();
        }
        public static Common InsertUpdatePurchaseproduct(int PurchaseId, DateTime PurchaseDate, int ProductId, int SubproductId, int SupplierId, int Quantity, decimal UnitCost, decimal Subtotal, string Attachmentimage,string Description,decimal Total, int CompanyId)
        {
            Common obj = null;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertupdateSupplier", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PurchaseId", PurchaseId);
                    cmd.Parameters.AddWithValue("@PurchaseDate", PurchaseDate);
                    cmd.Parameters.AddWithValue("@ProductId", ProductId);
                    cmd.Parameters.AddWithValue("@SubproductId", SubproductId);
                    cmd.Parameters.AddWithValue("@SupplierId", SupplierId);
                    cmd.Parameters.AddWithValue("@Quantity", Quantity);
                    cmd.Parameters.AddWithValue("@UnitCost", UnitCost);
                    cmd.Parameters.AddWithValue("@Subtotal", Subtotal);
                    cmd.Parameters.AddWithValue("@Attachmentimage", Attachmentimage);
                    cmd.Parameters.AddWithValue("@Description", Description); 
                    cmd.Parameters.AddWithValue("@Total", Total);
                    cmd.Parameters.AddWithValue("@CompanyId", CompanyId);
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
        public static List<ManageDeliveryBoy> GetDeliveryBoy(int StatusID)
        {
            ManageDeliveryBoy cus = null;
            List<ManageDeliveryBoy> mylist = new List<ManageDeliveryBoy>();
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand("proc_deliveryboy_Select", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@pstatus_id", StatusID);
                    SqlDataReader reader = null;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            cus = new ManageDeliveryBoy();
                            cus.DeliveryBoyID = Convert.ToInt32(reader["DeliveryBoyID"]);
                            cus.DeliveryBoyName = Convert.ToString(reader["DeliveryBoyName"]);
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
                            if (reader["Date"] == DBNull.Value)
                                cus.Date = Convert.ToDateTime(DateTime.Now);
                            else
                                cus.Date = Convert.ToDateTime(reader["Date"]);
                            if (reader["Description"] == DBNull.Value)
                                cus.Description = "";
                            else
                                cus.Description = Convert.ToString(reader["Description"]);
                            cus.Status = Convert.ToString(reader["Status"]);
                            cus.StatusID = Convert.ToInt32(reader["StatusID"]);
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
