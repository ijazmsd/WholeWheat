using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WholeWheat.Helpers;
using WholeWheatRepository.Models;
using WholeWheatRepository.Repository;

namespace WholeWheat.Controllers
{
    public class ManageSupplierController : Controller
    {
        // GET: ManageSupplier
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AddSupplier(int SupplierId, string Name, string Phone, string Email, string Cnic, string Description, string Address, int StatusID, int Suppliertype)
        {
            bool success = true;
            string errorMessage = "";
            var s = DeliveryBoyRepository.InsertUpdateSupplier(SupplierId, Name, Phone, Email, Cnic, Description, Address, StatusID, Suppliertype).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult SupplierDetail(int StatusID)
        {
            List<ManageSupplier> MyList = SupplierRepository.GetSupplier(StatusID);
            return View("SupplierList", MyList);
        }
    }
}